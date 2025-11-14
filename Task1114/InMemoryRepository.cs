using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1114
{
    internal class InMemoryRepository<T> : IRepository<T>
    {
        private List<T> students = new List<T>();
        public void Add(T entity)
        {
            students.Add(entity);
        }

        public void Delete(T entity)
        {
            students.Remove(entity);
        }

        public List<T> GetAll()
        {
            return students;
        }
    }
}
