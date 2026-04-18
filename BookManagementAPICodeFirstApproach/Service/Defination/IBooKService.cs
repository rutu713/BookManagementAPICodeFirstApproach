using BookManagementAPICodeFirstApproach.Entity.Model;
namespace BookManagementAPICodeFirstApproach.Service.Defination
{
    public interface IBookService
    {
        List<Book> GetAll();

        Book GetById(int id);

        Book Add(Book obj);

        Book Update(int id, Book book);

        bool Delete(int obj);
    }
}
