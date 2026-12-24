namespace Lab2_OOP
{
    public class GradeAdded
    {
        public readonly Student Student;
        public readonly int Grade;

        public GradeAdded(Student student, int grade)
        {
            Student = student;
            Grade = grade;
        }
    }

    // Наблюдатель. Каждый источник хранит свой список обработчиков.
    public class Publisher<T>
    {
        private readonly List<Action<T>> _handlers = new List<Action<T>>();

        public void Subscribe(Action<T> handler)
        {
            if (!_handlers.Contains(handler))
            {
                _handlers.Add(handler);
            }
        }

        public void Unsubscribe(Action<T> handler)
        {
            _handlers.Remove(handler);
        }

        public void Publish(T message)
        {
            // Обработчик может отписаться прямо во время рассылки.
            foreach (Action<T> handler in _handlers.ToArray())
            {
                try
                {
                    handler(message);
                }
                catch (Exception error)
                {
                    System.Diagnostics.Trace.TraceError(error.ToString());
                }
            }
        }
    }

    // Шина выбирает список подписчиков по типу сообщения.
    public class EventBus
    {
        private readonly Dictionary<Type, object> _channels = new Dictionary<Type, object>();

        private Publisher<T> GetChannel<T>()
        {
            Type type = typeof(T);
            if (!_channels.ContainsKey(type))
            {
                _channels.Add(type, new Publisher<T>());
            }
            return (Publisher<T>)_channels[type];
        }

        public void Subscribe<T>(Action<T> handler)
        {
            GetChannel<T>().Subscribe(handler);
        }

        public void Unsubscribe<T>(Action<T> handler)
        {
            GetChannel<T>().Unsubscribe(handler);
        }

        public void Publish<T>(T message)
        {
            GetChannel<T>().Publish(message);
        }
    }

    public class GradeBook
    {
        private readonly Publisher<GradeAdded> _events = new Publisher<GradeAdded>();

        public void Subscribe(Action<GradeAdded> handler)
        {
            _events.Subscribe(handler);
        }

        public void Unsubscribe(Action<GradeAdded> handler)
        {
            _events.Unsubscribe(handler);
        }

        public void AddGrade(Student student, int grade)
        {
            student.AddMark(grade);
            _events.Publish(new GradeAdded(student, grade));
        }
    }
}
