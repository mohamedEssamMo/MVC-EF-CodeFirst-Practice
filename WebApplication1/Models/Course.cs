using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Course
    {

        public int Id { get; set; }

        [Required, StringLength(15), MinLength(3)]
        public string name { get; set; }

        public string description { get; set; }

        [Range(0, 100)]
        public int capacity { get; set; }

        [Required]
        public int Hours { get; set; }

        [Required]
        public bool status { get; set; } = true;


        public virtual ICollection<student_course> StudentCourses { get; set; } = new List<student_course>();
        public virtual ICollection<department_course> departmentCourse { get; set; } = new List<department_course>();

    }
}
