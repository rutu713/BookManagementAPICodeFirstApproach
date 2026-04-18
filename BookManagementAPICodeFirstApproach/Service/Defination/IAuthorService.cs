using BookManagementAPICodeFirstApproach.Entity.Model;
using BookManagementAPICodeFirstApproach.Service.Implementation;                                                                                    

namespace BookManagementAPICodeFirstApproach.Service.Defination
{
    public interface IAuthorService
    {
        List<Author> GetAll();

        Author GetById(int id);

        Author Add(Author obj);

       Author Update(int id,Author author);

       bool Delete(int obj);
    }
}
