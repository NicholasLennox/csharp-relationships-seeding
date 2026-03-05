using Microsoft.EntityFrameworkCore;
using WorkingWithEF.Data;
using WorkingWithEF.Data.Entities;

internal class Program
{
    private static void Main(string[] args)
    {
        using PostgradDbContext context = new PostgradDbContext();

        // Read: show many-to-many (Professor <-> Qualification) with Include
        PrintProfessorQualifications(context);

        /*
            You will work with both IDs and entities:

            - IDs are common at the boundaries (API requests, route params, UI selection).
              You typically fetch entities inside the method using those IDs.

            - Entities are common inside the application (already loaded / tracked).
              You can update relationships directly by setting navigation properties.
        */

        // Relationship update using IDs (boundary-style)
        AssignProfessorToStudentById(context, profId: 1, studentId: 1);
        AssignProfessorToStudentById(context, profId: 1, studentId: 2);
        AssignProfessorToStudentById(context, profId: 1, studentId: 3);

        // Read: show one-to-many (Professor -> Students) with Include
        PrintStudentsForProfessor(context, profId: 1);

        // Create: show one-to-one (Student -> ResearchProject)
        CreateProjectForStudent(context, studentId: 1, title: "Capstone Project", startDate: new DateTime(2025, 01, 15));

        // Relationship update using entities (in-app style)
        var prof2 = context.Professors.First(p => p.Id == 2);
        var stud4 = context.Students.First(s => s.Id == 4);
        var stud5 = context.Students.First(s => s.Id == 5);

        AssignProfessorToStudent(context, professor: prof2, student: stud4);
        AssignProfessorToStudent(context, professor: prof2, student: stud5);
    }

    private static void PrintProfessorQualifications(PostgradDbContext context)
    {
        /*
            Loading related data in EF Core

            By default, EF Core does NOT automatically load related entities. If we want a
            Professor's Qualifications, Students, etc., we must explicitly ask for them
            using Include(...). This is called eager loading.

            Example:
                context.Professors.Include(p => p.Qualifications)

            However, there is an important exception that can be confusing.

            EF Core tracks entities inside the DbContext. If related entities were already
            loaded earlier in the same context, EF may automatically connect them through
            navigation properties. This can make it look like related data was loaded
            without Include(...), even though it actually came from the change tracker.

            For example:
                - We load students earlier in the program
                - We then query professors
                - EF already knows about the students in memory
                - EF can connect them to their professors automatically

            Because of this, navigation properties may appear populated even when we did
            not explicitly Include them.

            To keep behavior predictable (especially when teaching), it's best to explicitly
            use Include(...) whenever we intend to load related data from the database.
        */
        var professors = context.Professors
            //.AsNoTracking() // turns off EF tracking changes, uses less memory, good for reads only (no intention to alter)
            .Include(p => p.Qualifications)
            .OrderBy(p => p.Id)
            .ToList();

        Console.WriteLine("\n--- Professors + Qualifications ---");

        foreach (var prof in professors)
        {
            Console.WriteLine($"{prof.Id}. {prof.FirstName} {prof.LastName} ({prof.Subject})");

            if (prof.Qualifications == null || !prof.Qualifications.Any())
            {
                Console.WriteLine("   - No qualifications linked");
                continue;
            }

            foreach (var q in prof.Qualifications.OrderBy(q => q.Category).ThenBy(q => q.Name))
            {
                Console.WriteLine($"   - {q.Category}: {q.Name}");
            }
        }

        Console.WriteLine();
    }

    private static void AssignProfessorToStudentById(PostgradDbContext context, int profId, int studentId)
    {
        var student = context.Students.FirstOrDefault(s => s.Id == studentId);
        if (student == null)
        {
            Console.WriteLine($"Student {studentId} not found.");
            return;
        }

        // Direct FK assignment
        student.ProfessorId = profId;

        context.SaveChanges();

        Console.WriteLine($"Assigned Student {studentId} -> Professor {profId}");
    }

    private static void AssignProfessorToStudent(PostgradDbContext context, Professor professor, Student student)
    {
        // Navigation assignment (EF will update ProfessorId automatically)
        student.Professor = professor;

        context.SaveChanges();

        Console.WriteLine($"Assigned {student.FirstName} {student.LastName} -> {professor.FirstName} {professor.LastName}");
    }

    private static void PrintStudentsForProfessor(PostgradDbContext context, int profId)
    {
        var professor = context.Professors
            .Include(p => p.Students)
            .FirstOrDefault(p => p.Id == profId);

        if (professor == null)
        {
            Console.WriteLine($"Professor {profId} not found.");
            return;
        }

        Console.WriteLine($"\n--- Students supervised by {professor.FirstName} {professor.LastName} ---");

        if (professor.Students == null || professor.Students.Count == 0)
        {
            Console.WriteLine("No students assigned.");
            return;
        }

        foreach (var s in professor.Students)
        {
            Console.WriteLine($"- {s.Id}: {s.FirstName} {s.LastName}");
        }
    }

    private static void CreateProjectForStudent(PostgradDbContext context, int studentId, string title, DateTime startDate)
    {
        var student = context.Students
            .Include(s => s.ResearchProject) // Load the existing project so we can check if one already exists
            .FirstOrDefault(s => s.Id == studentId);

        if (student == null)
        {
            Console.WriteLine($"Student {studentId} not found.");
            return;
        }

        if (student.ResearchProject != null)
        {
            Console.WriteLine($"Student {student.Id} already has a project.");
            return;
        }

        var project = new ResearchProject
        {
            Title = title,
            StartDate = startDate,
            Student = student
        };

        student.ResearchProject = project;

        context.SaveChanges();

        Console.WriteLine($"Created project '{title}' for {student.FirstName} {student.LastName}");
    }
}