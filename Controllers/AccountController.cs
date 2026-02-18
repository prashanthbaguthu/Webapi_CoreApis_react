using Microsoft.AspNetCore.Mvc;
using Webapi_CoreApis.Interfaces;
using Webapi_CoreApis.Models;

namespace Webapi_CoreApis.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("login")]
        public IActionResult Login(AccountLoginRequest request)
        {
            var result = _userService.UserLogin(request);
            return Ok(result);
        }
        [HttpPost("Insert_UserAccounts")]
        public IActionResult Insert_UserAccounts( UserLogin request)
        {
            var result = _userService.Insert_UserAccounts(request);
            return Ok(result);
        }

    }
}
