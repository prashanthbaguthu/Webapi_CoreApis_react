using Microsoft.AspNetCore.Mvc;
using EmployeeAPI.Business;
using Webapi_CoreApis.Entity_Models;

namespace Webapi_CoreApis.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CountryController : ControllerBase
    {
        private readonly CommonBusiness _business;

        public CountryController(CommonBusiness business)
        {
            _business = business;
        }

        // ✅ 1. Get All Countries (Dropdown)
        [HttpGet("countries")]
        public IActionResult GetCountries()
        {
            return Ok(_business.GetAllCountries());
        }

        // ✅ 2. Get States by CountryId
        [HttpGet("states/{countryId}")]
        public IActionResult GetStates(int countryId)
        {
            return Ok(_business.GetStates(countryId));
        }

        // ✅ 3. Get Districts by StateId
        [HttpGet("districts/{stateId}")]
        public IActionResult GetDistricts(int stateId)
        {
            return Ok(_business.GetDistricts(stateId));
        }

        // ✅ 4. Get Mandals by DistrictId
        [HttpGet("mandals/{districtId}")]
        public IActionResult GetMandals(int districtId)
        {
            return Ok(_business.GetMandals(districtId));
        }

        // ✅ 5. Get Villages by MandalId
        [HttpGet("villages/{mandalId}")]
        public IActionResult GetVillages(int mandalId)
        {
            return Ok(_business.GetVillages(mandalId));
        }
        // 6. Add Country
        [HttpPost("addcountries")]
        public IActionResult Create_Countries([FromBody] Country country)
        {
            if (country == null || string.IsNullOrEmpty(country.CountryName) || string.IsNullOrEmpty(country.CountryCode))
                return BadRequest("CountryName and CountryCode are required.");

            // Call business layer
            var success = _business.Create_Countries(country);

            return Ok(success);
        }
        [HttpDelete("Country/{id}")]
        public IActionResult Delete_Country(int id)
        {

            // Call business layer
            var success = _business.Delete_Country(id);

            return Ok(success);
        }


    }
}
