using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkingWithEF.Data.Entities
{
    public class Professor
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Subject { get; set; }

        // 1-M student (professor supervises many students)
        public ICollection<Student> Students { get; set; } = new List<Student>();

        // M-M 
        public ICollection<Qualification> Qualifications { get; set; } = new List<Qualification>();
    }
}
