using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class department_course
    {

        [ForeignKey("Department")]
        public int deptNum { get; set; }
        public virtual Department Department { get; set; }


        [ForeignKey("Course")]
        public int courseID { get; set; }
        public virtual Course Course { get; set; }
    }
}
