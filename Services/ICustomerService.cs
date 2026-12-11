using MVC_Basic_2.Models;

namespace MVC_Basic_2.Services
{
    public interface ICustomerService
    {
        List<Customer> GetAll();

        Customer? GetById(int id);

        void Create(Customer newCustomer);

        void Update(Customer existingCustomer);

        void Delete(Customer delCustomer);
    }
}
