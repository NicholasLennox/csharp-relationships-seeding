using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkingWithEF.Data.Entities
{
    public class Qualification
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }

        // M-M 
        public ICollection<Professor> Professors { get; set; } =  new List<Professor>();
    }
}
