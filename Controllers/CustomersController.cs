using CustomerAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Webapi_CoreApis.Interfaces;

namespace Webapi_CoreApis.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        // ✅ Constructor Injection (Fix for NullReferenceException)
        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        // ✅ Get All Customers
        [HttpGet("GetAllCustomers")]
        public IActionResult GetAllCustomers()
        {
            var customers = _customerService.GetAllCustomers()
                            ?? Enumerable.Empty<Customer>();

            return Ok(customers);
        }

        // ✅ Get Customer By Id
        [HttpGet("GetCustomerById/{id}")]
        public IActionResult GetCustomerById(int id)
        {
            var customer = _customerService.GetCustomerById(id);

            if (customer == null)
                return NotFound("Customer not found");

            return Ok(customer);
        }

        // ✅ Insert Customer
        [HttpPost("InsertCustomer")]
        public IActionResult InsertCustomer(Customer request)
        {
            var inserted = _customerService.InsertCustomer(request);
            return Ok(inserted);
        }

        // ✅ Update Customer
        [HttpPut("UpdateCustomer")]
        public IActionResult UpdateCustomer(Customer request)
        {
            var updated = _customerService.UpdateCustomer(request);
            return Ok(updated);
        }

        // ✅ Delete Customer
        [HttpDelete("DeleteCustomer/{id}")]
        public IActionResult DeleteCustomer(int id)
        {
            var deleted = _customerService.DeleteCustomer(id);

            if (deleted==null)
                return NotFound("Customer not found");

            return Ok(new { message = "Customer deleted successfully" });
        }

        // ✅ Pagination + Search
        [HttpGet("Paged")]
        public IActionResult GetPagedCustomers(int skip = 0, int take = 5, string search = "")
        {
            // Step 1: Get customers safely
            var customers = _customerService.GetAllCustomers()
                            ?.Where(c => c != null)
                            ?? Enumerable.Empty<Customer>();

            // Step 2: Apply search filter
            if (!string.IsNullOrWhiteSpace(search))
            {
                customers = customers.Where(c =>
                    (!string.IsNullOrEmpty(c.FullName) &&
                     c.FullName.Contains(search, StringComparison.OrdinalIgnoreCase))
                    ||
                    (!string.IsNullOrEmpty(c.Email) &&
                     c.Email.Contains(search, StringComparison.OrdinalIgnoreCase))
                );
            }

            // Step 3: Total count
            var totalCount = customers.Count();

            // Step 4: Pagination
            var items = customers
                        .Skip(skip)
                        .Take(take)
                        .ToList();

            // Step 5: Return response
            return Ok(new
            {
                items,
                totalCount
            });
        }
    }
}
