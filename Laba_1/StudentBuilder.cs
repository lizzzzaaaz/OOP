using System;
using System.Collections.Generic;

namespace Lab2_OOP
{
    public class StudentBuilder
    {
        private string? _id;
        private string? _fullName;
        private int _course = 1;
        private int[] _grades = Array.Empty<int>();
        private ScholarshipRule? _scholarshipRule;
        private readonly List<Achievement> _achievements = new List<Achievement>();

        private string? _enterpriseName;
        private int _workingYearsRequired;

        public StudentBuilder WithId(string id)
        {
            _id = id;
            return this;
        }

        public StudentBuilder WithFullName(string fullName)
        {
            _fullName = fullName;
            return this;
        }

        public StudentBuilder WithCourse(int course)
        {
            _course = course;
            return this;
        }

        public StudentBuilder WithGrades(params int[] grades)
        {
            _grades = grades ?? Array.Empty<int>();
            return this;
        }

        public StudentBuilder WithScholarshipRule(ScholarshipRule rule)
        {
            _scholarshipRule = rule;
            return this;
        }

        public StudentBuilder WithAchievement(string title)
        {
            if (!string.IsNullOrWhiteSpace(title))
            {
                _achievements.Add(new Achievement(title));
            }
            return this;
        }

        public StudentBuilder WithAchievements(IEnumerable<Achievement> achievements)
        {
            if (achievements != null)
            {
                foreach (var achievement in achievements)
                {
                    if (achievement != null)
                    {
                        _achievements.Add(achievement);
                    }
                }
            }
            return this;
        }

        public StudentBuilder WithTarget(string enterpriseName, int workingYearsRequired)
        {
            _enterpriseName = enterpriseName;
            _workingYearsRequired = workingYearsRequired;
            return this;
        }

        private void ValidateRequiredFields()
        {
            if (string.IsNullOrWhiteSpace(_id))
            {
                throw new InvalidOperationException("Нельзя создать карточку студента без номера зачётной книжки!");
            }

            if (string.IsNullOrWhiteSpace(_fullName))
            {
                throw new InvalidOperationException("Нельзя создать карточку студента без ФИО!");
            }
        }

        private List<Achievement> CopyAchievements()
        {
            return new List<Achievement>(_achievements);
        }

        public BudgetStudent BuildBudgetStudent()
        {
            ValidateRequiredFields();
            ScholarshipRule rule = _scholarshipRule ?? new AcademicScholarship();
            return new BudgetStudent(_id!, _fullName!, _course, _grades, rule, CopyAchievements());
        }

        public ContractStudent BuildContractStudent()
        {
            ValidateRequiredFields();
            ScholarshipRule rule = _scholarshipRule ?? new NoScholarship();
            return new ContractStudent(_id!, _fullName!, _course, _grades, rule, CopyAchievements());
        }

        public ExchangeStudent BuildExchangeStudent()
        {
            ValidateRequiredFields();
            ScholarshipRule rule = _scholarshipRule ?? new EnhancedScholarship();
            return new ExchangeStudent(_id!, _fullName!, _course, _grades, rule, CopyAchievements());
        }

        public TargetStudent BuildTargetStudent()
        {
            ValidateRequiredFields();
            ScholarshipRule rule = _scholarshipRule ?? new AcademicScholarship();
            return new TargetStudent(
                _id!,
                _fullName!,
                _course,
                _grades,
                rule,
                _enterpriseName!,
                _workingYearsRequired,
                CopyAchievements());
        }
    }
}