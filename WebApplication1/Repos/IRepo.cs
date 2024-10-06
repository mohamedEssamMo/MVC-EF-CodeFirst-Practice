using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using WebApplication1.DataContext;
using WebApplication1.Models;

namespace WebApplication1.Repos
{
    public interface IRepo<T> where T : class
    {
        public List<T> GetAll();
        public T GetById(int id);
        public void Add(T item);
        public void Update(T item);
        public void DeleteById(int id);

    }
}
