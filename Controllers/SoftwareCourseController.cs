using EmployeeAPI.Business;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace Webapi_CoreApis.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SoftwareCourseController : ControllerBase
    {
        private readonly CommonBusiness _business;
        public SoftwareCourseController(CommonBusiness business)  //  Automaticaly Object Will Created Constructor Dependency Injection
        {
            _business = business;
        }
        [HttpGet]
        public IActionResult Get()
        {
            DataTable dt = _business.GetAllCourses();

            var result = new
            {
                columns = dt.Columns.Cast<DataColumn>().Select(c => new { columnName = c.ColumnName }).ToList(),
                rows = dt.AsEnumerable().Select(r => r.ItemArray.Select(x => x?.ToString()).ToList()).ToList()
            };
            return Ok(result);
        }
    }
}
