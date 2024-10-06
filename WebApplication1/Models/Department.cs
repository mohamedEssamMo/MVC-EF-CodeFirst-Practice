using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Department
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int deptId { get; set; }

        [StringLength(30)]
        public string deptName { get; set; }
        [Required]
        [Range(0, 60)]
        public int Capacity { get; set; }
        [Required]
        public bool status { get; set; } = true;

        public virtual List<Student> Students { get; set; }

        public virtual ICollection<department_course> departmentCourse { get; set; } = new List<department_course>();


    }
}
