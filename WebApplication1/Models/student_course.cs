using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class student_course
    {

        [ForeignKey("Student")]
        public int studentID { get; set; }
        public virtual Student Student { get; set; }


        [ForeignKey("Course")]
        public int courseID { get; set; }
        public virtual Course Course { get; set; }
    }
}
