namespace Lab2_OOP
{
    public abstract class StudentState
    {
        public virtual bool CanReceiveScholarship => false;

        private InvalidOperationException Forbidden()
        {
            return new InvalidOperationException($"Действие недоступно в состоянии {GetType().Name}");
        }

        public virtual StudentState Enroll() => throw Forbidden();
        public virtual StudentState Transfer() => throw Forbidden();
        public virtual StudentState TakeLeave() => throw Forbidden();
        public virtual StudentState Resume() => throw Forbidden();
        public virtual StudentState Expel() => throw Forbidden();
        public virtual StudentState Graduate() => throw Forbidden();
    }

    public class Applicant : StudentState
    {
        public override StudentState Enroll() => new Studying();
    }

    public class Studying : StudentState
    {
        public override bool CanReceiveScholarship => true;
        public override StudentState Transfer() => this;
        public override StudentState TakeLeave() => new AcademicLeave();
        public override StudentState Expel() => new Expelled();
        public override StudentState Graduate() => new GraduateState();
    }

    public class AcademicLeave : StudentState
    {
        public override StudentState Resume() => new Studying();
        public override StudentState Expel() => new Expelled();
    }

    public class Expelled : StudentState { }
    public class GraduateState : StudentState { }
}
