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
        public virtual string Header(string subject) => $"Экзамен: {subject}";
        public string Row(Student student, int grade) => $"{student.GetFullName()} — {grade}";
        public string Total(Dictionary<Student, int> grades) => $"Всего студентов: {grades.Count}";
    }

    public class CreditFormat : ISheetFormat
    {
        public string Header(string subject) => $"Зачёт: {subject}";

        public string Row(Student student, int grade)
        {
            string result = grade >= 3 ? "зачтено" : "не зачтено";
            return $"{student.GetFullName()} — {result}";
        }

        public string Total(Dictionary<Student, int> grades)
        {
            return $"Сдали: {grades.Values.Count(g => g >= 3)} из {grades.Count}";
        }
    }

    public class RetakeFormat : ExamFormat
    {
        public override string Header(string subject) => $"Пересдача: {subject}";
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
            foreach (var pair in grades)
                lines.Add(_format.Row(pair.Key, pair.Value));

            lines.Add(_format.Total(grades));
            return string.Join(Environment.NewLine, lines);
        }
    }
}
