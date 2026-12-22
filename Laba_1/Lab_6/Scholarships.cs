namespace Lab2_OOP
{
    public interface IStreamScholarship
    {
        double Calculate(Student student);
    }

    public class AcademicPayment : IStreamScholarship
    {
        private readonly AcademicScholarship _rule = new AcademicScholarship();

        public double Calculate(Student student)
        {
            return _rule.CalculateScholarship(student.GetAverageGrade());
        }
    }

    public class AchievementPayment : IStreamScholarship
    {
        public double Calculate(Student student)
        {
            return student.GetAchievements().Count > 0 ? 6000 : 0;
        }
    }

    public class SocialPayment : IStreamScholarship
    {
        public double Calculate(Student student) => 3000;
    }

    public class StudentStream
    {
        private IStreamScholarship _rule;

        public StudentStream(IStreamScholarship rule)
        {
            _rule = rule ?? throw new ArgumentNullException(nameof(rule));
        }

        public void SetRule(IStreamScholarship rule)
        {
            _rule = rule ?? throw new ArgumentNullException(nameof(rule));
        }

        public double GetScholarship(Student student)
        {
            return student.State.CanReceiveScholarship ? _rule.Calculate(student) : 0;
        }

        public double GetTotal(IEnumerable<Student> students)
        {
            return students.Sum(GetScholarship);
        }
    }
}
