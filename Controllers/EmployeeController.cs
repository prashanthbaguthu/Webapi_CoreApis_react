using Microsoft.AspNetCore.Mvc;
using NLog;
using Webapi_CoreApis.Entity_Models;
using Webapi_CoreApis.Interfaces;
using Webapi_CoreApis.Models;
using EmployeeAPI.Business;

namespace EmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;
        private readonly CommonBusiness _commonBusiness;

        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        // ✅ Only ONE constructor with DI
        public EmployeeController(IEmployeeService service, CommonBusiness commonBusiness)
        {
            _service = service;
            _commonBusiness = commonBusiness;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpPost]
        public IActionResult Create(Employee emp)
        {
            _service.Insert(emp);
            return Ok(emp);
        }

        [HttpPut]
        public IActionResult Update(Employee emp)
        {
            _service.Update(emp);
            return Ok(emp);
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                SuceessMessage result = _commonBusiness.Delete(id);

                if (result.Status)
                    return Ok(result);

                return NotFound(result);
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Delete API Failed");
                return StatusCode(500, ex.Message);
            }
        }

    }
}
