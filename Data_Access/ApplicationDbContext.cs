using CustomerAPI.Models;
using Microsoft.EntityFrameworkCore;
using Webapi_CoreApis.Entity_Models;
using Webapi_CoreApis.Models;

namespace Webapi_CoreApis.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<UserLogin> UserLogin { get; set; }
        public DbSet<Employee> Employee { get; set; }
        public DbSet<EmployeeImage> EmployeeImages { get; set; }
        public DbSet<Customer> Customers { get; set; }

    }
}
