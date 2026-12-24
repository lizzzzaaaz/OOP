namespace Lab2_OOP
{
    // Общий класс для всех состояний студента
    public abstract class StudentState
    {
        // По умолчанию стипендию получать нельзя
        public virtual bool CanReceiveScholarship
        {
            get
            {
                return false;
            }
        }

        // По умолчанию все действия запрещены
        public virtual StudentState Enroll()
        {
            throw new InvalidOperationException("Нельзя зачислить студента!");
        }

        public virtual StudentState Transfer()
        {
            throw new InvalidOperationException("Нельзя перевести студента!");
        }

        public virtual StudentState TakeLeave()
        {
            throw new InvalidOperationException("Нельзя уйти в академический отпуск!");
        }

        public virtual StudentState Resume()
        {
            throw new InvalidOperationException("Нельзя вернуться из академического отпуска!");
        }

        public virtual StudentState Expel()
        {
            throw new InvalidOperationException("Нельзя отчислить студента!");
        }

        public virtual StudentState Graduate()
        {
            throw new InvalidOperationException("Нельзя выпустить студента!");
        }
    }

    // Абитуриент
    public class Applicant : StudentState
    {
        // Абитуриента можно зачислить
        public override StudentState Enroll()
        {
            return new Studying();
        }
    }

    // Студент, который учится
    public class Studying : StudentState
    {
        // Разрешено получать стипендию
        public override bool CanReceiveScholarship
        {
            get
            {
                return true;
            }
        }

        // При переводе в другую группу состояние не меняется
        public override StudentState Transfer()
        {
            return this;
        }

        // Уход в академический отпуск
        public override StudentState TakeLeave()
        {
            return new AcademicLeave();
        }

        // Отчисление
        public override StudentState Expel()
        {
            return new Expelled();
        }

        // Окончание обучения
        public override StudentState Graduate()
        {
            return new GraduateState();
        }
    }

    // Академический отпуск
    public class AcademicLeave : StudentState
    {
        // Возвращение к обучению
        public override StudentState Resume()
        {
            return new Studying();
        }

        // Отчисление во время академического отпуска
        public override StudentState Expel()
        {
            return new Expelled();
        }
    }

    // Отчисленный студент
    public class Expelled : StudentState
    {
        // Все действия запрещены
    }

    // Выпускник
    public class GraduateState : StudentState
    {
        // Все действия запрещены
    }
}