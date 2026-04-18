using BookManagementAPICodeFirstApproach.Entity;

namespace BookManagementAPICodeFirstApproach.Repository
{
    public interface IRepository<T> where T : BaseEntity
    {
        List<T> GetAll();

        T GetById(int id);

        T Add(T obj);

        void Update(T obj);

        void Delete(int id);
    }
}
