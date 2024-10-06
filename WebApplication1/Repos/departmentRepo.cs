using WebApplication1.DataContext;
using WebApplication1.Models;

namespace WebApplication1.Repos
{
    public class departmentRepo : IRepo<Department>
    {
        private ITIContext db;

        public departmentRepo(ITIContext db)
        {
            this.db = db;
        }

        public void Add(Department item)
        {
            db.Add(item);
            db.SaveChanges();
        }

        public void DeleteById(int id)
        {
            var dept = db.Departments.SingleOrDefault(s => s.deptId == id);
            dept.status = false;
            db.SaveChanges();
        }

        public List<Department> GetAll()
        {
            return db.Departments.Where(s => s.status == true).ToList();
        }

        public Department GetById(int id)
        {
            return db.Departments.SingleOrDefault(s => s.deptId == id);
        }

        public void Update(Department item)
        {
            db.Update(item);
            db.SaveChanges();
        }
    }


}
