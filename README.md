# EF Core Relationships Demo

This project demonstrates common relationship patterns in **Entity Framework Core** and how they are used in real applications.

The demo includes examples of:

* **1–M**: Professor → Students
* **1–1**: Student → ResearchProject
* **M–M**: Professor ↔ Qualifications

It also shows two common ways of updating relationships:

* **Using IDs** (typical when working with API requests or UI inputs)
* **Using entities** (typical when working inside application logic)

The code in `Program.cs` walks through several small examples that read and modify these relationships.

# Running the project

The database is created and seeded using **EF Core migrations**.

Before running the program, apply the migrations to create the database.

From the project directory run:

```bash
dotnet ef database update
```

This command will:

* Create the database
* Create all tables
* Insert the seed data used by the demo

Once the database is created, run the program:

```bash
dotnet run
```

# Seeded data

The database is pre-populated with:

* Several **Professors**
* Several **Students**
* Several **Qualifications**

Professors are also linked to Qualifications through a **many-to-many join table**.

Students initially have **no assigned professors or projects**, which allows the demo code to create those relationships during execution.

# Key EF concepts demonstrated

The examples show several important EF Core concepts:

**Explicit loading of related data**

```csharp
context.Professors
    .Include(p => p.Students)
```

Related data is not automatically loaded. `Include()` tells EF to fetch it.

**Updating relationships using foreign keys**

```csharp
student.ProfessorId = profId;
```

Useful when working with IDs coming from APIs or UI input.

**Updating relationships using navigation properties**

```csharp
student.Professor = professor;
```

Useful when entities are already loaded and tracked by EF.

**Creating related entities**

```csharp
student.ResearchProject = new ResearchProject { ... };
```

EF tracks the relationship and inserts the correct foreign keys automatically.

# Resetting the database (optional)

If you want to start from a clean database again:

```bash
dotnet ef database drop
dotnet ef database update
```

This will recreate the database and reseed the demo data.
