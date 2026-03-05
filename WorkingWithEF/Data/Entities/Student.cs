using System;

namespace WorkingWithEF.Data.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime Dob { get; set; }

        // 1-1 
        // ? makes this nullable (a student can exist without a project)
        public ResearchProject? ResearchProject { get; set; } 

        // 1-M Professors
        public int? ProfessorId { get; set; } // Explicitly defining it to make assigning by id easier
        public Professor? Professor { get; set; }

    }
}
