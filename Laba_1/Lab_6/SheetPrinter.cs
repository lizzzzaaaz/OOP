namespace Lab2_OOP
{
    public interface ISheetFormat
    {
        string Header(string subject);
        string Row(Student student, int grade);
        string Total(Dictionary<Student, int> grades);
    }

    public class ExamFormat : ISheetFormat
    {
        public virtual string Header(string subject)
        {
            return $"Экзамен: {subject}";
        }
        public string Row(Student student, int grade)
        {
            return $"{student.GetFullName()} — {grade}";
        }
        public string Total(Dictionary<Student, int> grades)
        {
            int passed = 0;
            foreach (int grade in grades.Values)
            {
                if (grade >= 3)
                {
                    passed++;
                }
            }

            string result = $"Сдали: {passed} из {grades.Count}";
            if (grades.Count == 0)
            {
                return result;
            }

            double average = grades.Values.Average();
            return $"{result}, средний балл: {average:F2}";
        }
    }

    public class CreditFormat : ISheetFormat
    {
        public string Header(string subject)
        {
            return $"Зачёт: {subject}";
        }

        public string Row(Student student, int grade)
        {
            string result;
            if (grade >= 3)
            {
                result = "зачтено";
            }
            else
            {
                result = "не зачтено";
            }

            return $"{student.GetFullName()} — {result}";
        }

        public string Total(Dictionary<Student, int> grades)
        {
            int passed = 0;
            foreach (int grade in grades.Values)
            {
                if (grade >= 3)
                {
                    passed++;
                }
            }

            return $"Сдали: {passed} из {grades.Count}";
        }
    }

    public class RetakeFormat : ExamFormat
    {
        public override string Header(string subject)
        {
            return $"Пересдача: {subject}";
        }
    }

    public class SheetPrinter
    {
        private ISheetFormat _format;

        public SheetPrinter(ISheetFormat format)
        {
            _format = format;
        }

        public void SetFormat(ISheetFormat format)
        {
            _format = format;
        }

        public string Build(string subject, Dictionary<Student, int> grades)
        {
            List<string> lines = new List<string>();
            lines.Add(_format.Header(subject));
            foreach (KeyValuePair<Student, int> pair in grades)
            {
                lines.Add(_format.Row(pair.Key, pair.Value));
            }

            lines.Add(_format.Total(grades));
            return string.Join(Environment.NewLine, lines);
        }
    }
}
