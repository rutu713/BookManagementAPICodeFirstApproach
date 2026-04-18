using BookManagementAPICodeFirstApproach.Entity;
using BookManagementAPICodeFirstApproach.Entity.Model;
using BookManagementAPICodeFirstApproach.Service.Implementation;

namespace BookManagementAPICodeFirstApproach.Repository
{
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        private static List<T> _data = new List<T>();
        public T Add(T obj)
        {
            _data.Add(obj);
            return obj;
        }

        public void Delete(int id)
        {
            var existing = _data.FirstOrDefault(x => x.Id == id);

            if (existing != null)
            {
                _data.Remove(existing);
            }
        }

        public List<T> GetAll()
        {
            return _data.ToList();
        }

        public T GetById(int id)
        {
            return _data.FirstOrDefault(x => x.Id == id);
        }

        public void Update(T obj)
        {
            var existing = _data.FirstOrDefault(x => x.Id == obj.Id);

            if(existing != null)
            {
                _data.Remove(existing);
                _data.Add(obj);
            }
        }
    }


}
