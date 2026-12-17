using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab2_OOP
{
    public sealed class EnrollmentResult
    {
        public EnrollmentResult(Student student, string groupName, string recordBookNumber)
        {
            Student = student ?? throw new ArgumentNullException(nameof(student));
            GroupName = groupName ?? throw new ArgumentNullException(nameof(groupName));
            RecordBookNumber = recordBookNumber ?? throw new ArgumentNullException(nameof(recordBookNumber));
        }

        public Student Student { get; }
        public string GroupName { get; }
        public string RecordBookNumber { get; }
    }

    public sealed class DocumentVerificationService
    {
        public void Verify(string studentId, string fullName, IEnumerable<string> documents)
        {
            if (string.IsNullOrWhiteSpace(studentId))
                throw new ArgumentException("Не указан ID студента.", nameof(studentId));

            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Не указано ФИО студента.", nameof(fullName));

            var docSet = new HashSet<string>(
                documents ?? Array.Empty<string>(),
                StringComparer.OrdinalIgnoreCase);

            if (!docSet.Contains("Passport") || !docSet.Contains("HighSchoolDiploma"))
                throw new InvalidOperationException(
                    $"Не хватает обязательных документов для зачисления студента {fullName} (нужны Passport и HighSchoolDiploma).");
        }
    }

    public sealed class StudentRecordService
    {
        private readonly IStudentFactory _factory;

        public StudentRecordService(IStudentFactory factory)
        {
            _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        }

        public Student CreateRecord(
            string studentId,
            string fullName,
            int course,
            bool isBudget,
            IEnumerable<int> grades,
            List<Achievement>? achievements = null)
        {
            int[] gradeArray = grades?.ToArray() ?? Array.Empty<int>();
            return isBudget
                ? _factory.CreateBudgetStudent(studentId, fullName, course, gradeArray, achievements!)
                : _factory.CreateContractStudent(studentId, fullName, course, gradeArray, achievements!);
        }
    }

    public sealed class GroupAssignmentService
    {
        public string AssignToGroup(Student student, int course, bool isBudget, string? preferredGroup = null)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            if (!string.IsNullOrWhiteSpace(preferredGroup))
                return preferredGroup;

            string track = isBudget ? "Б" : "К";
            return $"Курс{course}-{track}";
        }
    }

    public sealed class RecordBookService
    {
        public string IssueRecordBook(Student student, string groupName)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            if (string.IsNullOrWhiteSpace(groupName))
                throw new ArgumentException("Не указана группа.", nameof(groupName));

            return $"ЗК-{student.GetId()}-{groupName}";
        }
    }

    public sealed class StudentEnrollmentFacade
    {
        private readonly DocumentVerificationService _documentService;
        private readonly StudentRecordService _recordService;
        private readonly GroupAssignmentService _groupService;
        private readonly RecordBookService _recordBookService;

        public StudentEnrollmentFacade(
            DocumentVerificationService documentService,
            StudentRecordService recordService,
            GroupAssignmentService groupService,
            RecordBookService recordBookService)
        {
            _documentService = documentService ?? throw new ArgumentNullException(nameof(documentService));
            _recordService = recordService ?? throw new ArgumentNullException(nameof(recordService));
            _groupService = groupService ?? throw new ArgumentNullException(nameof(groupService));
            _recordBookService = recordBookService ?? throw new ArgumentNullException(nameof(recordBookService));
        }

        public EnrollmentResult Enroll(
            string studentId,
            string fullName,
            int course,
            bool isBudget,
            IEnumerable<int> grades,
            IEnumerable<string> documents,
            string? preferredGroup = null,
            List<Achievement>? achievements = null)
        {
            _documentService.Verify(studentId, fullName, documents);

            var student = _recordService.CreateRecord(studentId, fullName, course, isBudget, grades, achievements);

            var groupName = _groupService.AssignToGroup(student, course, isBudget, preferredGroup);

            var recordBookNumber = _recordBookService.IssueRecordBook(student, groupName);

            return new EnrollmentResult(student, groupName, recordBookNumber);
        }
    }
}