using System.ComponentModel.DataAnnotations.Schema;

namespace Webapi_CoreApis.Entity_Models
{
    [Table("Employee")]
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Department { get; set; }
    }
   
}
