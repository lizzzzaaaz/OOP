namespace Lab2_OOP
{
    public class ExamGradeSheet : GradeSheet
    {
        public interface ISnapshot
        {
        }

        // Только сама ведомость видит содержимое снимка.
        private class Snapshot : ISnapshot
        {
            public readonly string Subject;
            public readonly string Group;
            public readonly int[] Marks;

            public Snapshot(ExamGradeSheet sheet)
            {
                Subject = sheet.SubjectName;
                Group = sheet.GroupName;
                Marks = sheet.Grades.ToArray();
            }
        }

        public ISnapshot Save()
        {
            return new Snapshot(this);
        }

        public void Restore(ISnapshot saved)
        {
            Snapshot snapshot = (Snapshot)saved;
            SubjectName = snapshot.Subject;
            GroupName = snapshot.Group;
            Grades.Clear();
            Grades.AddRange(snapshot.Marks);
        }

        public void Recalculate(int change)
        {
            ISnapshot before = Save();
            for (int i = 0; i < Grades.Count; i++)
            {
                int grade = Grades[i] + change;
                if (grade < 2 || grade > 5)
                {
                    Restore(before);
                    throw new InvalidOperationException("Оценка вне диапазона 2–5. Пересчёт отменён.");
                }
                Grades[i] = grade;
            }
        }
    }
}
