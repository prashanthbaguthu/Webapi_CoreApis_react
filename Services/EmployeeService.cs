using Webapi_CoreApis.Data;
using Webapi_CoreApis.Entity_Models;
using Webapi_CoreApis.Interfaces;
using ClosedXML.Excel;



namespace Webapi_CoreApis.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _context; 

        public EmployeeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Employee> GetAll()
        {
            return _context.Employee.ToList();
        }

        public Employee GetById(int id)
        {
            return _context.Employee.FirstOrDefault(e => e.EmployeeId == id);
        }

        public void Insert(Employee emp)
        {
            _context.Employee.Add(emp);
            _context.SaveChanges(); 
        }

        public void Update(Employee emp)
        {
            var existing_value = _context.Employee.FirstOrDefault(e => e.EmployeeId == emp.EmployeeId);
            if (existing_value != null)
            {
                existing_value.Name  = emp.Name;
                existing_value.Email = emp.Email;
                existing_value.Department = emp.Department;
                _context.SaveChanges(); 
            }
        }
        public void Delete(int id)
        {
            var emp = _context.Employee.FirstOrDefault(e => e.EmployeeId == id);
            if (emp != null)
            {
                _context.Employee.Remove(emp);
                _context.SaveChanges(); 
            }
        }
        // 🔹 EXCEL IMPORT LOGIC
        public async Task<int> ImportEmployeesFromExcel(IFormFile file)
        {
            var employees = new List<Employee>();

            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);

                using (var workbook = new XLWorkbook(stream))
                {
                    var worksheet = workbook.Worksheet(1);
                    var rows = worksheet.RangeUsed().RowsUsed().Skip(1);

                    foreach (var row in rows)
                    {
                        employees.Add(new Employee
                        {
                            Name = row.Cell(1).GetString(),
                            Email = row.Cell(2).GetString(),
                            Department = row.Cell(3).GetString()
                        });
                    }
                }
            }

            await _context.Employee.AddRangeAsync(employees);
            await _context.SaveChangesAsync();
            return employees.Count;
        }
    }
}
