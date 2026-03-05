using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WorkingWithEF.Data.Entities;

namespace WorkingWithEF.Data
{
    public class PostgradDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<ResearchProject> ResearchProjects { get; set; }
        public DbSet<Professor> Professors { get; set; }
        public DbSet<Qualification> Qualifications { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = "Server=localhost,1433;Database=PostgradDb;User Id=sa;Password=@Admin123;TrustServerCertificate=True;";

            optionsBuilder // builder
                .UseSqlServer(connectionString)
                .LogTo(Console.WriteLine, LogLevel.Information)
                .EnableSensitiveDataLogging(); // chain of command 
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            /* 
                NOTE ON IDs WHEN SEEDING
                When using HasData(...) we must explicitly provide the primary key (Id).
                This is because EF Core generates INSERT statements for migrations at design time,
                and it needs fixed values so it can track and update the seeded rows later.
            
                During normal application use we *do not* set the Id manually.
                The database generates it automatically (e.g., IDENTITY / auto-increment).
            
                So the rule of thumb:
                - Seeding (HasData): we must specify Id values.
                - Normal runtime inserts: the database generates Id automatically.
            */   

            // Seed Qualifications
            modelBuilder.Entity<Qualification>().HasData(
                new Qualification { Id = 1, Name = "Bachelor's Degree", Category = "Degree"},
                new Qualification { Id = 2, Name = "Master's Degree", Category = "Degree"},
                new Qualification { Id = 3, Name = "PhD", Category = "Degree"},
                new Qualification { Id = 4, Name = "Diploma in Software Development", Category = "Diploma"},
                new Qualification { Id = 5, Name = "Certificate in Data Engineering", Category = "Certificate"}
            );

            // Seed professors
            modelBuilder.Entity<Professor>().HasData(
                new Professor { Id = 1, FirstName = "Nicholas", LastName = "Lennox", Subject = "Software Development" },
                new Professor { Id = 2, FirstName = "Sarah", LastName = "Anderson", Subject = "Data Engineering" },
                new Professor { Id = 3, FirstName = "David", LastName = "Nguyen", Subject = "Algorithms" },
                new Professor { Id = 4, FirstName = "Maria", LastName = "Rodriguez", Subject = "Databases" }
            );

            /*
            Seeding a many-to-many (Professor <-> Qualification)

            EF Core can auto-create the join table for a many-to-many relationship even if you do nothing.
            However, if you want to seed the links with HasData, you need to explicitly define/configure that join table
            via UsingEntity(...). This gives us a place to:
            - name the join table (optional but good for clarity)
            - define the FK column names
            - seed rows into the join table (each row links one ProfessorId to one QualificationId)

            Without this block, the join table would still exist, but you wouldn't have a clean way to seed it.
            */
            modelBuilder.Entity<Professor>()
                .HasMany(p => p.Qualifications)                 // Professor side navigation
                .WithMany(q => q.Professors)                    // Qualification side navigation
                .UsingEntity<Dictionary<string, object>>(
                    "ProfessorQualification",                   // explicit join table name (instead of EF picking one)
                    r => r.HasOne<Qualification>()              // join -> Qualification
                        .WithMany()
                        .HasForeignKey("QualificationId"),      // FK column in join table
                    l => l.HasOne<Professor>()                  // join -> Professor
                        .WithMany()
                        .HasForeignKey("ProfessorId"),          // FK column in join table
                    je =>
                    {
                        je.HasKey("ProfessorId", "QualificationId"); // composite PK prevents duplicate links

                        je.HasData(
                            // Professor 1 (Nicholas Lennox): Bachelor's + Diploma
                            new { ProfessorId = 1, QualificationId = 1 },
                            new { ProfessorId = 1, QualificationId = 4 },

                            // Professor 2 (Sarah Anderson): Master's + Certificate
                            new { ProfessorId = 2, QualificationId = 2 },
                            new { ProfessorId = 2, QualificationId = 5 },

                            // Professor 3 (David Nguyen): Master's
                            new { ProfessorId = 3, QualificationId = 2 },

                            // Professor 4 (Maria Rodriguez): PhD
                            new { ProfessorId = 4, QualificationId = 3 }
                        );
                    }
                );

            // Seed students
            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, FirstName = "Emma", LastName = "Hansen", Dob = new DateTime(2001, 4, 12) },
                new Student { Id = 2, FirstName = "Liam", LastName = "Olsen", Dob = new DateTime(2000, 8, 3) },
                new Student { Id = 3, FirstName = "Sofia", LastName = "Berg", Dob = new DateTime(2002, 1, 22) },
                new Student { Id = 4, FirstName = "Noah", LastName = "Johansen", Dob = new DateTime(2001, 6, 9) },
                new Student { Id = 5, FirstName = "Olivia", LastName = "Larsen", Dob = new DateTime(2003, 2, 17) }
            );
        }
        }
    }
