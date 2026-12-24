namespace Lab2_OOP
{
    // Поле сообщает об изменении только посреднику.
    public class FormField<T>
    {
        private readonly EnrollmentForm _form;
        private T _value;

        public FormField(EnrollmentForm form, T value)
        {
            _form = form;
            _value = value;
        }

        public void SetValue(T value)
        {
            _value = value;
            _form.Update();
        }

        public T GetValue()
        {
            return _value;
        }
    }

    public class EnrollButton
    {
        private readonly EnrollmentForm _form;
        private bool _enabled;

        public EnrollButton(EnrollmentForm form)
        {
            _form = form;
        }

        internal void SetEnabled(bool enabled)
        {
            _enabled = enabled;
        }

        public bool IsEnabled()
        {
            return _enabled;
        }

        public void Click()
        {
            _form.Enroll();
        }
    }

    public class EnrollmentForm
    {
        public readonly FormField<Group?> SelectedGroup;
        public readonly FormField<string> Education;
        public readonly FormField<bool> Documents;
        public readonly EnrollButton Button;

        private readonly Student _applicant;
        private readonly int _limit;

        public EnrollmentForm(Student applicant, int limit)
        {
            _applicant = applicant;
            _limit = limit;
            SelectedGroup = new FormField<Group?>(this, null);
            Education = new FormField<string>(this, "");
            Documents = new FormField<bool>(this, false);
            Button = new EnrollButton(this);
        }

        public void Update()
        {
            Group? group = SelectedGroup.GetValue();
            bool hasRoom = group != null && group.GetStudentsSafe().Length < _limit;
            bool correctForm = Education.GetValue() == _applicant.GetEducationForm().GetName();
            bool canEnroll = _applicant.State is Applicant && hasRoom && correctForm && Documents.GetValue();
            Button.SetEnabled(canEnroll);
        }

        internal void Enroll()
        {
            // За время заполнения формы последнее место могли занять.
            Update();
            Group? group = SelectedGroup.GetValue();
            if (!Button.IsEnabled() || group == null)
            {
                throw new InvalidOperationException("Проверьте группу, свободные места, форму обучения и документы.");
            }

            EnrollOrder order = new EnrollOrder(_applicant, group);
            order.Execute();
            Update();
        }
    }
}
