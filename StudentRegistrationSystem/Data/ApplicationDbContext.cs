using Microsoft.EntityFrameworkCore;
using StudentRegistrationSystem.Models;

namespace StudentRegistrationSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<StudentSubject> StudentSubjects { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Student entity
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.StudentId);
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Configure Subject entity
            modelBuilder.Entity<Subject>(entity =>
            {
                entity.HasKey(e => e.SubjectId);
                entity.HasIndex(e => e.SubjectCode).IsUnique();
            });

            // Configure StudentSubject (junction table) entity
            modelBuilder.Entity<StudentSubject>(entity =>
            {
                entity.HasKey(e => e.StudentSubjectId);

                entity.HasOne(ss => ss.Student)
                    .WithMany(s => s.StudentSubjects)
                    .HasForeignKey(ss => ss.StudentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ss => ss.Subject)
                    .WithMany(s => s.StudentSubjects)
                    .HasForeignKey(ss => ss.SubjectId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => new { e.StudentId, e.SubjectId }).IsUnique();
            });

            // Seed initial data
            modelBuilder.Entity<Subject>().HasData(
                new Subject
                {
                    SubjectId = 1,
                    SubjectCode = "CS101",
                    SubjectName = "Introduction to Computer Science",
                    Description = "Fundamentals of computer science and programming",
                    Credits = 3,
                    Department = "Computer Science",
                    Instructor = "Dr. Smith",
                    IsActive = true
                },
                new Subject
                {
                    SubjectId = 2,
                    SubjectCode = "MATH201",
                    SubjectName = "Calculus I",
                    Description = "Differential and integral calculus",
                    Credits = 4,
                    Department = "Mathematics",
                    Instructor = "Prof. Johnson",
                    IsActive = true
                },
                new Subject
                {
                    SubjectId = 3,
                    SubjectCode = "ENG101",
                    SubjectName = "English Composition",
                    Description = "Academic writing and composition",
                    Credits = 3,
                    Department = "English",
                    Instructor = "Dr. Williams",
                    IsActive = true
                },
                new Subject
                {
                    SubjectId = 4,
                    SubjectCode = "PHY101",
                    SubjectName = "Physics I",
                    Description = "Mechanics and thermodynamics",
                    Credits = 4,
                    Department = "Physics",
                    Instructor = "Dr. Brown",
                    IsActive = true
                },
                new Subject
                {
                    SubjectId = 5,
                    SubjectCode = "CHEM101",
                    SubjectName = "General Chemistry",
                    Description = "Introduction to chemical principles",
                    Credits = 4,
                    Department = "Chemistry",
                    Instructor = "Prof. Davis",
                    IsActive = true
                }
            );
        }
    }
}

