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

        // Check whether the email address already exists in the database.
        public bool EmailExists(string email)
        {
            return _context.customers.Any(c => c.Email == email);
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
            var customer = _context.customers.Find(existingCustomer.Id);

            if (customer != null)
            {
                customer.Name = existingCustomer.Name;
                customer.Email = existingCustomer.Email;
                customer.City = existingCustomer.City;

                _context.SaveChanges();
            }
        }
        public void Delete(Customer delCustomer)
        {
            _context.customers.Remove(delCustomer);
            _context.SaveChanges();
        }
    }
}

