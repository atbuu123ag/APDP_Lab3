using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class Student
    {
        public int StudentID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? DateofBirth { get; set; }
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
        public static int TotalStudents { get; set; } = 0;


       
        public Student()
        {
            StudentID = 0;
            FirstName = "John";
            LastName = "Doe";
            DateofBirth = null;
            TotalStudents++;
        }
        public Student(int studentID, string firstName, string lastName, DateTime? dateofBirth)
        {
            StudentID = studentID;
            FirstName = firstName;
            LastName = lastName;
            DateofBirth = dateofBirth;
            TotalStudents++;
        }
    }
}
