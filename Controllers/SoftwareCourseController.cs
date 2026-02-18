using EmployeeAPI.Business;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;

namespace Webapi_CoreApis.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SoftwareCourseController : ControllerBase
    {
        private readonly CommonBusiness _business;

        public SoftwareCourseController(CommonBusiness business)
        {
            _business = business;
        }
        [HttpGet]
        public IActionResult GetAllCourses()
        {
            DataTable dt = _business.GetAllCourses();
            string json = JsonConvert.SerializeObject(dt);
            return Content(json, "application/json");
        }
    }
}
