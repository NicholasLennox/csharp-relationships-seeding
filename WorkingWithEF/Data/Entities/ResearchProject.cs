using System;

namespace WorkingWithEF.Data.Entities
{
    public class ResearchProject
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime StartDate { get; set; }

        // 1-1 place FK in dependent class (a students project)
        public int StudentId { get; set; }
        public Student Student { get; set; }
    }
}
