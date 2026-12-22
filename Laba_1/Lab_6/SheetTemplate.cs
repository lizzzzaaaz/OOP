namespace Lab2_OOP
{
    public abstract class SheetTemplate
    {
        public string Build(string subject, Dictionary<Student, int> grades)
        {
            List<string> lines = new List<string>();
            lines.Add(Header(subject));
            foreach (var pair in grades)
                lines.Add(Row(pair.Key, pair.Value));

            lines.Add(Total(grades));
            return string.Join(Environment.NewLine, lines);
        }

        protected abstract string Header(string subject);
        protected abstract string Row(Student student, int grade);

        protected virtual string Total(Dictionary<Student, int> grades)
        {
            return $"Всего студентов: {grades.Count}";
        }
    }

    public class ExamSheet : SheetTemplate
    {
        protected override string Header(string subject) => $"Экзамен: {subject}";
        protected override string Row(Student student, int grade) => $"{student.GetFullName()} — {grade}";
    }

    public class CreditSheet : SheetTemplate
    {
        protected override string Header(string subject) => $"Зачёт: {subject}";

        protected override string Row(Student student, int grade)
        {
            string result = grade >= 3 ? "зачтено" : "не зачтено";
            return $"{student.GetFullName()} — {result}";
        }

        protected override string Total(Dictionary<Student, int> grades)
        {
            return $"Сдали: {grades.Values.Count(g => g >= 3)} из {grades.Count}";
        }
    }
}
