using Webapi_CoreApis.Entity_Models;

namespace Webapi_CoreApis.Interfaces
{
    public interface IEmployeeService
    {
        IEnumerable<Employee> GetAll();
        Employee GetById(int id);
        void Insert(Employee emp);
        void Update(Employee emp);
        void Delete(int id);
        Task<int> ImportEmployeesFromExcel(IFormFile file);
    }
}
