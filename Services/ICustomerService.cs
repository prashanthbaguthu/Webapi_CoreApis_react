using CustomerAPI.Models;

namespace Webapi_CoreApis.Interfaces
{
    public interface ICustomerService
    {
        List<Customer> GetAllCustomers();

        Customer GetCustomerById(int id);

        string InsertCustomer(Customer customer);

        string UpdateCustomer(Customer customer);

        string DeleteCustomer(int id);
    }
}
