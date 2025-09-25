using System;

namespace Lab3
{
    public class Student
    {
        private static int _studentCount = 0;
        private static int _nextId = 1;

        public int StudentID { get; private set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;

        public static int TotalStudents => _studentCount;

        // Default constructor
        public Student()
        {
            StudentID = _nextId++;
            FirstName = "DefaultFirstName";
            LastName = "DefaultLastName";
            DateOfBirth = null;
            EnrollmentDate = DateTime.Now;
            _studentCount++;
        }

        // Parameterized constructor
        public Student(string firstName, string lastName, DateTime? dateOfBirth)
        {
            StudentID = _nextId++;
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            EnrollmentDate = DateTime.Now;
            _studentCount++;
        }
    }
}