using Microsoft.EntityFrameworkCore;
using WebApplication1.DataContext;
using WebApplication1.Models;

namespace WebApplication1.Repos
{
    public class CourseRepo : IRepo<Course>
    {
        private ITIContext db;
        public CourseRepo(ITIContext db)
        {
            this.db = db;
        }

        public void Add(Course item)
        {
            db.Add(item);
            db.SaveChanges();
        }

        public void DeleteById(int id)
        {
            var course = db.Courses.SingleOrDefault(s => s.Id == id);
            course.status = false;
            db.SaveChanges();
        }

        public List<Course> GetAll()
        {
            return db.Courses
            .Where(s => s.status == true)
            .Include(s => s.departmentCourse)
                .ThenInclude(dc => dc.Department)
            .Include(s => s.StudentCourses)
                .ThenInclude(sc => sc.Student) 
            .ToList();
        }

        public Course GetById(int id)
        {
            return db.Courses.SingleOrDefault(s => s.Id == id);
        }

        public void Update(Course item)
        {
            db.Update(item);
            db.SaveChanges();
        }
    }
}
