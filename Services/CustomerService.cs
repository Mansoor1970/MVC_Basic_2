using MVC_Basic_2.Models;
using MVC_Basic_2.Data;

namespace MVC_Basic_2.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly MVCBasic2_DbContext _context;

        public CustomerService(MVCBasic2_DbContext context)
        {
            _context = context;
        }

        public List<Customer> GetAll()
        {
            return _context.customers
                .OrderBy(c => c.Name)
                .ToList();
        }

        public Customer? GetById(int id)
        {
            return _context.customers.Find(id);
        }

        public void Create(Customer newCustomer)
        {
            _context.customers.Add(newCustomer);
            _context.SaveChanges();
        }

        public void Update(Customer existingCustomer)
        {
            _context.customers.Update(existingCustomer);
            _context.SaveChanges();
        }

        public void Delete(Customer delCustomer)
        {
            _context.customers.Remove(delCustomer);
            _context.SaveChanges();
        }
    }
}

