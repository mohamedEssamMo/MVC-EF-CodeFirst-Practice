using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required,StringLength(15),MinLength(3)]
        public string Name { get; set; }

        [Required]
        [Range(15,45)]
        public int Age { get; set; }

        [Required]
        [RegularExpression(@"[a-zA-Z0-9]+@[a-zA-Z]+.[a-zA-Z]{2,4}", ErrorMessage = "The Email Expression must be like example@hostName.extension")]
        public string Email { get; set; }

        [Required]
        public bool status { get; set; } = true;

        [ForeignKey("Department")]
        public int deptNum { get; set; }

        public virtual Department Department { get; set; }


        public virtual ICollection<student_course> StudentCourses { get; set; } = new List<student_course>();

    }
}
