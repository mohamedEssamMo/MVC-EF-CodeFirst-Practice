using Microsoft.EntityFrameworkCore;
using System.Data;
using WebApplication1.Models;

namespace WebApplication1.DataContext
{
    public class ITIContext:DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<student_course> std_course { get; set; }
        public DbSet<department_course> dept_course { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Composite key for department_course
            modelBuilder.Entity<department_course>()
                .HasKey(dc => new { dc.deptNum, dc.courseID });

            // Composite key for student_course
            modelBuilder.Entity<student_course>()
                .HasKey(sc => new { sc.studentID, sc.courseID });
        }

        public ITIContext(DbContextOptions Options) : base(Options) { }
        public ITIContext() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=FARESWINDOW;Database=ITIDemoDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
            base.OnConfiguring(optionsBuilder);
        }
    }
}
