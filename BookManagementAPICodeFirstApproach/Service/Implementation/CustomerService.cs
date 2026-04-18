using BookManagementAPICodeFirstApproach.Entity.Model;
using BookManagementAPICodeFirstApproach.Repository;
using BookManagementAPICodeFirstApproach.Service.Defination;

namespace BookManagementAPICodeFirstApproach.Service.Implementation
{
    public class CustomerService : ICustomerService
    {
        private readonly IRepository<Customer> _repository;

        public CustomerService(IRepository<Customer> repository)
        {
            _repository = repository;
        }

        public Customer Add(Customer obj)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj));
            }

            if (string.IsNullOrEmpty(obj.Name)) // assuming Name property exists
            {
                throw new ArgumentException("Customer name cannot be null or empty.");
            }

            return _repository.Add(obj);
        }

        public bool Delete(int id)
        {
            var existing = _repository.GetById(id);

            if (existing == null)
                throw new Exception("Customer not found");

            _repository.Delete(id);
            return true;
        }

        public Customer GetById(int id)
        {
            return _repository.GetById(id);
        }

        public List<Customer> GetAll()
        {
            return _repository.GetAll();
        }

        public Customer Update(int id, Customer customer)
        {
            var existing = _repository.GetById(id);

            if (existing == null)
                throw new Exception("Customer not found");

            customer.Id = id;
           _repository.Update(customer);
            return customer;


        }
    }
}