namespace Lab2_OOP
{
    public class ExamData
    {
        public int Attendance;
        public bool AllWorksSubmitted;
        public bool HasDebts;
        public bool TuitionPaid;
    }

    public interface IExamCheck
    {
        // Пустая строка означает, что проверка пройдена.
        string Check(ExamData data);
    }

    public class AttendanceCheck : IExamCheck
    {
        public string Check(ExamData data)
        {
            if (data.Attendance < 75 || data.Attendance > 100)
            {
                return "Посещаемость должна быть от 75 до 100 процентов.";
            }
            return "";
        }
    }

    public class WorksCheck : IExamCheck
    {
        public string Check(ExamData data)
        {
            if (!data.AllWorksSubmitted)
            {
                return "Сданы не все работы.";
            }
            return "";
        }
    }

    public class DebtsCheck : IExamCheck
    {
        public string Check(ExamData data)
        {
            if (data.HasDebts)
            {
                return "Есть задолженности.";
            }
            return "";
        }
    }

    public class TuitionCheck : IExamCheck
    {
        public string Check(ExamData data)
        {
            if (!data.TuitionPaid)
            {
                return "Обучение не оплачено.";
            }
            return "";
        }
    }

    public class ExamAdmission
    {
        private readonly IExamCheck[] _checks;

        public ExamAdmission(params IExamCheck[] checks)
        {
            _checks = checks;
        }

        public string Check(ExamData data)
        {
            foreach (IExamCheck check in _checks)
            {
                string reason = check.Check(data);
                if (reason != "")
                {
                    return reason;
                }
            }
            return "Допущен к экзамену.";
        }
    }
}
