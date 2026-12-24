namespace Lab2_OOP
{
    public class RatingObserver
    {
        private readonly Dictionary<string, double> _ratings = new Dictionary<string, double>();

        public void Update(GradeAdded message)
        {
            Student student = message.Student;
            _ratings[student.GetId()] = student.GetRating();
        }

        public double GetRating(string id)
        {
            return _ratings[id];
        }
    }

    public class AdmissionObserver
    {
        private readonly Dictionary<string, bool> _admissions = new Dictionary<string, bool>();

        public void Update(GradeAdded message)
        {
            Student student = message.Student;
            _admissions[student.GetId()] = student.CanBeAdmitted();
        }

        public bool IsAdmitted(string id)
        {
            return _admissions[id];
        }
    }

    public class Curator
    {
        private readonly List<string> _messages = new List<string>();

        public void Notify(GradeAdded message)
        {
            _messages.Add(message.Student.GetFullName() + " получает оценку " + message.Grade);
        }

        public string[] GetMessages()
        {
            return _messages.ToArray();
        }
    }
}
