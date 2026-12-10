using System;
using System.Collections.Generic;

namespace Lab2_OOP
{
    public interface IStudentFactory
    {
        Student CreateBudgetStudent(string id, string fullName, int course, int[] grades, List<Achievement> achievements = null);
        Student CreateContractStudent(string id, string fullName, int course, int[] grades, List<Achievement> achievements = null);
        Student CreateExchangeStudent(string id, string fullName, int course, int[] grades, List<Achievement> achievements = null);
        TargetStudent CreateTargetStudent(string id, string fullName, int course, int[] grades, string enterpriseName, int workingYearsRequired, List<Achievement> achievements = null);
    }

    public class StudentFactory : IStudentFactory
    {
        private readonly ScholarshipRule _noScholarshipRule;
        private readonly ScholarshipRule _academicScholarshipRule;
        private readonly ScholarshipRule _enhancedScholarshipRule;

        public StudentFactory(
            ScholarshipRule noScholarshipRule = null,
            ScholarshipRule academicScholarshipRule = null,
            ScholarshipRule enhancedScholarshipRule = null)
        {
            _noScholarshipRule = noScholarshipRule ?? new NoScholarship();
            _academicScholarshipRule = academicScholarshipRule ?? new AcademicScholarship();
            _enhancedScholarshipRule = enhancedScholarshipRule ?? new EnhancedScholarship();
        }

        public Student CreateBudgetStudent(
            string id,
            string fullName,
            int course,
            int[] grades,
            List<Achievement> achievements = null)
        {
            return new BudgetStudent(id, fullName, course, grades, _academicScholarshipRule, achievements);
        }

        public Student CreateContractStudent(
            string id,
            string fullName,
            int course,
            int[] grades,
            List<Achievement> achievements = null)
        {
            return new ContractStudent(id, fullName, course, grades, _noScholarshipRule, achievements);
        }

        public Student CreateExchangeStudent(
            string id,
            string fullName,
            int course,
            int[] grades,
            List<Achievement> achievements = null)
        {
            return new ExchangeStudent(id, fullName, course, grades, _enhancedScholarshipRule, achievements);
        }

        public TargetStudent CreateTargetStudent(
            string id,
            string fullName,
            int course,
            int[] grades,
            string enterpriseName,
            int workingYearsRequired,
            List<Achievement> achievements = null)
        {
            return new TargetStudent(
                id,
                fullName,
                course,
                grades,
                _academicScholarshipRule,
                enterpriseName,
                workingYearsRequired,
                achievements);
        }
    }
}