using System;
using System.Collections.Generic;

namespace Lab2_OOP
{
    public interface IStudentComponent
    {
        string Name { get; }
        int GetStudentCount();
        double GetAverageGrade();
        internal (double GradeSum, int StudentCount) CollectGradeStats();
    }

    public sealed class StudentLeaf : IStudentComponent
    {
        private readonly Student _student;

        public StudentLeaf(Student student)
        {
            _student = student ?? throw new ArgumentNullException(nameof(student));
        }

        public string Name => _student.GetFullName();

        public int GetStudentCount()
        {
            return 1;
        }

        public double GetAverageGrade()
        {
            return _student.GetAverageGrade();
        }

        (double GradeSum, int StudentCount) IStudentComponent.CollectGradeStats()
        {
            return (_student.GetAverageGrade(), 1);
        }
    }

    public sealed class StudentCompositeNode : IStudentComponent
    {
        private readonly List<IStudentComponent> _children = new();

        public StudentCompositeNode(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Название не может быть пустым!", nameof(name));
            }

            Name = name;
        }

        public string Name { get; }

        public void Add(IStudentComponent component)
        {
            if (component == null)
            {
                throw new ArgumentNullException(nameof(component));
            }

            _children.Add(component);
        }

        public void Remove(IStudentComponent component)
        {
            if (component != null)
            {
                _children.Remove(component);
            }
        }

        public IReadOnlyList<IStudentComponent> Children => _children;

        public int GetStudentCount()
        {
            int total = 0;
            foreach (var child in _children)
            {
                total += child.GetStudentCount();
            }
            return total;
        }

        public double GetAverageGrade()
        {
            var (gradeSum, studentCount) = ((IStudentComponent)this).CollectGradeStats();
            return studentCount == 0 ? 0.0 : gradeSum / studentCount;
        }

        (double GradeSum, int StudentCount) IStudentComponent.CollectGradeStats()
        {
            double totalGradeSum = 0.0;
            int totalStudents = 0;

            foreach (var child in _children)
            {
                var (childSum, childCount) = child.CollectGradeStats();
                totalGradeSum += childSum;
                totalStudents += childCount;
            }

            return (totalGradeSum, totalStudents);
        }
    }
}