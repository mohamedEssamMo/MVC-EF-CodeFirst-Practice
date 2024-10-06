using Microsoft.EntityFrameworkCore;
using WebApplication1.DataContext;
using WebApplication1.Models;

namespace WebApplication1.Repos
{
    public class StudentRepo : IRepo<Student>
    {
        private ITIContext db;
        public StudentRepo(ITIContext db)
        {
            this.db = db;
        }    

        public void Add(Student item)
        {
            db.Add(item);
            db.SaveChanges();
        }

        public void DeleteById(int id)
        {
            var std = db.Students.SingleOrDefault(s => s.Id == id);
            std.status = false;
            db.SaveChanges();
        }

        public List<Student> GetAll()
        {
            return db.Students.Where(s => s.status == true).Include(s => s.Department).ToList();
        }

        public Student GetById(int id)
        {
            return db.Students.Include(s=>s.Department).SingleOrDefault(s => s.Id == id);
        }

        public void Update(Student item)
        {
            db.Update(item);
            db.SaveChanges();
        }
    }



}
