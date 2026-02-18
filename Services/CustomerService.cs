using CustomerAPI.Models;
using Webapi_CoreApis.Data;
using Webapi_CoreApis.Interfaces;

namespace Webapi_CoreApis.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ApplicationDbContext _context;

        public CustomerService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Customer> GetAllCustomers()
        {
            return _context.Customers.ToList();
        }

        public Customer GetCustomerById(int id)
        {
            return _context.Customers.FirstOrDefault(x => x.CustomerId == id);
        }

        public string InsertCustomer(Customer customer)
        {
            customer.CreatedAt = DateTime.Now;
            _context.Customers.Add(customer);
            _context.SaveChanges();
            return "Customer Inserted Successfully";
        }

        public string UpdateCustomer(Customer customer)
        {
            var existingCustomer =_context.Customers.FirstOrDefault(x => x.CustomerId == customer.CustomerId);

            if (existingCustomer == null)
            {
                return "Customer Not Found";
            }
            existingCustomer.FullName = customer.FullName;
            existingCustomer.Email = customer.Email;
            existingCustomer.Phone = customer.Phone;
            existingCustomer.City = customer.City;
            _context.SaveChanges();
            return "Customer Updated Successfully";
        }

        public string DeleteCustomer(int id)
        {
            var customer = _context.Customers.FirstOrDefault(x => x.CustomerId == id);

            if (customer == null)
            {
                return "Customer Not Found";
            }
            _context.Customers.Remove(customer);
            _context.SaveChanges();
            return "Customer Deleted Successfully";
        }
    }
}
