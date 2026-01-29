using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Context
{
    public class SchoolProjectDbContext : DbContext
    {
        public SchoolProjectDbContext(DbContextOptions<SchoolProjectDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Parent> Parents { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<StudentTuition> StudentTuitions { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }
        public DbSet<Events> Events { get; set; }
        public DbSet<Category> Categories { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var relationships = modelBuilder.Model.GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys());

            foreach (var relationship in relationships)
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            CategorySeedData.Seed(modelBuilder);
            modelBuilder.Entity<User>()
                .Property(u => u.Gender)
                .HasConversion<string>();

            modelBuilder.Entity<Role>()
                .Property(r => r.Code)
                .HasConversion<string>();

            modelBuilder.Entity<Course>()
                .Property(c => c.Program)
                .HasConversion<string>();

            modelBuilder.Entity<Course>()
                .Property(c => c.AcademicStage)
                .HasConversion<string>();

            modelBuilder.Entity<Events>()
                .Property(e => e.EventTitle)
                .HasConversion<string>();

            modelBuilder.Entity<Events>()
                .Property(e => e.EventLocation)
                .HasConversion<string>();

            modelBuilder.Entity<Student>()
                .Property(s => s.GradeLevel)
                .HasConversion<int>();

            modelBuilder.Entity<Student>()
                .Property(s => s.Stage)
                .HasConversion<string>();

            modelBuilder.Entity<StudentTuition>()
                .Property(st => st.Discount)
                .HasConversion<int>();

            modelBuilder.Entity<StudentTuition>()
                .Property(st => st.NationalFee)
                .HasConversion<int>();

            modelBuilder.Entity<StudentTuition>()
                .Property(st => st.InternationalFee)
                .HasConversion<int>();

            modelBuilder.Entity<Payment>()
                .Property(p => p.PaymentMethod)
                .HasConversion<string>();

        }

    }
}
