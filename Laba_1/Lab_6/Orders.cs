namespace Lab2_OOP
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }

    public abstract class StudentOrder : ICommand
    {
        protected readonly Student _student;
        private StudentState? _previous;
        private readonly Group? _from;
        private readonly Group? _to;
        private int _index;

        protected StudentOrder(Student student, Group? from = null, Group? to = null)
        {
            _student = student;
            _from = from;
            _to = to;
        }

        protected abstract StudentState NextState();

        public void Execute()
        {
            if (_previous != null)
                throw new InvalidOperationException("Приказ уже выполнен.");

            StudentState next = NextState();
            if (_from != null)
            {
                _index = Array.IndexOf(_from.GetStudentsSafe(), _student);
                if (_index < 0)
                    throw new InvalidOperationException("Студента нет в исходной группе.");
            }

            // Сначала проверяем зачисление, чтобы при дубликате не потерять старую группу.
            _to?.AddStudent(_student);
            _from?.RemoveStudent(_student.GetId());
            _previous = _student.State;
            _student.State = next;
        }

        public void Undo()
        {
            if (_previous == null)
                throw new InvalidOperationException("Приказ ещё не выполнен.");

            _from?.RestoreStudent(_student, _index);
            _to?.RemoveStudent(_student.GetId());
            _student.State = _previous;
            _previous = null;
        }
    }

    public class EnrollOrder : StudentOrder
    {
        public EnrollOrder(Student student, Group group) : base(student, to: group) { }
        protected override StudentState NextState() => _student.State.Enroll();
    }

    public class TransferOrder : StudentOrder
    {
        public TransferOrder(Student student, Group from, Group to) : base(student, from, to) { }
        protected override StudentState NextState() => _student.State.Transfer();
    }

    public class LeaveOrder : StudentOrder
    {
        public LeaveOrder(Student student) : base(student) { }
        protected override StudentState NextState() => _student.State.TakeLeave();
    }

    public class ExpelOrder : StudentOrder
    {
        public ExpelOrder(Student student, Group group) : base(student, group) { }
        protected override StudentState NextState() => _student.State.Expel();
    }

    public class CompositeOrder : ICommand
    {
        private readonly ICommand[] _orders;
        private int _done;

        public CompositeOrder(params ICommand[] orders)
        {
            _orders = orders;
        }

        public void Execute()
        {
            if (_done > 0)
                throw new InvalidOperationException("Приказ уже выполнен.");

            try
            {
                foreach (ICommand order in _orders)
                {
                    order.Execute();
                    _done++;
                }
            }
            catch
            {
                Undo();
                throw;
            }
        }

        public void Undo()
        {
            while (_done > 0)
            {
                _orders[_done - 1].Undo();
                _done--;
            }
        }
    }

    public class OrderHistory
    {
        private readonly Stack<ICommand> _orders = new Stack<ICommand>();

        public void Execute(ICommand order)
        {
            order.Execute();
            _orders.Push(order);
        }

        public void Undo()
        {
            if (_orders.Count == 0)
                throw new InvalidOperationException("Журнал пуст.");

            _orders.Peek().Undo();
            _orders.Pop();
        }

        public void Clear() => _orders.Clear();
    }
}
