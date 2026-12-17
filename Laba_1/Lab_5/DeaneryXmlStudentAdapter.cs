using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;

namespace Lab2_OOP
{
    /// <summary>
    /// Адаптер выгрузки из деканата к интерфейсу проекта IStudentSource.
    /// Хранит ссылку на чужой источник (композиция), выполняет только перевод форматов,
    /// кодов и ошибок — без правил предметной области.
    /// </summary>
    public sealed class DeaneryXmlStudentAdapter : IStudentSource
    {
        private readonly IDeaneryXmlSource _deanerySource;
        private readonly IStudentFactory _studentFactory;

        private static readonly Dictionary<string, int> RomanToCourse = new(StringComparer.OrdinalIgnoreCase)
        {
            ["I"] = 1,
            ["II"] = 2,
            ["III"] = 3,
            ["IV"] = 4,
            ["V"] = 5,
            ["VI"] = 6
        };

        public DeaneryXmlStudentAdapter(IDeaneryXmlSource deanerySource, IStudentFactory? studentFactory = null)
        {
            _deanerySource = deanerySource ?? throw new ArgumentNullException(nameof(deanerySource));
            _studentFactory = studentFactory ?? new StudentFactory();
        }

        public IReadOnlyList<Student> GetStudents()
        {
            string xml = _deanerySource.ExportStudentsXml();
            if (string.IsNullOrWhiteSpace(xml))
            {
                throw new FormatException("Выгрузка из деканата пуста.");
            }

            XDocument doc;
            try
            {
                doc = XDocument.Parse(xml);
            }
            catch (Exception ex)
            {
                throw new FormatException("Некорректный XML в выгрузке деканата.", ex);
            }

            var root = doc.Root;
            if (root == null)
            {
                throw new FormatException("В XML выгрузки деканата отсутствует корневой элемент.");
            }

            var result = new List<Student>();

            foreach (var studentElement in root.Elements("student"))
            {
                // Поиск по имени тега не зависит от порядка элементов в XML
                string id = GetRequiredElementValue(studentElement, "id");
                string fullName = GetRequiredElementValue(studentElement, "fullName");
                string romanCourse = GetRequiredElementValue(studentElement, "courseRoman");
                string formCodeRaw = GetRequiredElementValue(studentElement, "educationFormCode");
                string gradesRaw = GetRequiredElementValue(studentElement, "grades");

                int course = ParseRomanCourse(romanCourse);
                int formCode = ParseFormCode(formCodeRaw);
                int[] grades = ParseGrades(gradesRaw);

                Student student = CreateStudentByFormCode(
                    studentElement,
                    formCode,
                    id,
                    fullName,
                    course,
                    grades);

                result.Add(student);
            }

            return result;
        }

        private static string GetRequiredElementValue(XElement parent, string elementName)
        {
            var element = parent.Element(elementName);
            if (element == null || string.IsNullOrWhiteSpace(element.Value))
            {
                throw new FormatException($"В записи студента отсутствует или пуст обязательный тег <{elementName}>.");
            }

            return element.Value.Trim();
        }

        private static int ParseRomanCourse(string roman)
        {
            if (!RomanToCourse.TryGetValue(roman.Trim(), out int course))
            {
                throw new FormatException($"Неизвестное римское обозначение курса: '{roman}'.");
            }

            return course;
        }

        private static int ParseFormCode(string rawCode)
        {
            if (!int.TryParse(rawCode.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int code))
            {
                throw new FormatException($"Некорректный код формы обучения: '{rawCode}'.");
            }

            return code;
        }

        private static int[] ParseGrades(string rawGrades)
        {
            var parts = rawGrades.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (parts.Length == 0)
            {
                throw new FormatException("Список оценок в выгрузке пуст.");
            }

            var grades = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                if (!int.TryParse(parts[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out int grade))
                {
                    throw new FormatException($"Некорректная оценка '{parts[i]}' в выгрузке.");
                }

                grades[i] = grade;
            }

            return grades;
        }

        private Student CreateStudentByFormCode(
            XElement studentElement,
            int formCode,
            string id,
            string fullName,
            int course,
            int[] grades)
        {
            // Коды формы обучения:
            // 1 - Бюджет, 2 - Контракт, 3 - Обмен, 4 - Целевое
            return formCode switch
            {
                1 => _studentFactory.CreateBudgetStudent(id, fullName, course, grades),
                2 => _studentFactory.CreateContractStudent(id, fullName, course, grades),
                3 => _studentFactory.CreateExchangeStudent(id, fullName, course, grades),
                4 => CreateTargetStudentFromXml(studentElement, id, fullName, course, grades),
                _ => throw new FormatException($"Неподдерживаемый код формы обучения: {formCode}.")
            };
        }

        private TargetStudent CreateTargetStudentFromXml(
            XElement studentElement,
            string id,
            string fullName,
            int course,
            int[] grades)
        {
            string enterprise = GetRequiredElementValue(studentElement, "enterpriseName");
            string yearsRaw = GetRequiredElementValue(studentElement, "workingYearsRequired");

            if (!int.TryParse(yearsRaw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int years))
            {
                throw new FormatException($"Некорректный срок отработки целевика: '{yearsRaw}'.");
            }

            return _studentFactory.CreateTargetStudent(id, fullName, course, grades, enterprise, years);
        }
    }
}