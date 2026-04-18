using BookManagementAPICodeFirstApproach.Entity.Model;
namespace BookManagementAPICodeFirstApproach.Service.Defination
{
    public interface ICustomerService
    {
        List<Customer> GetAll();
        Customer GetById(int id);
        Customer Add(Customer obj);
        Customer Update(int id, Customer customer);
        bool Delete(int obj);
    }
}
