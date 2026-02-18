using Webapi_CoreApis.Data;
using Webapi_CoreApis.Interfaces;
using Webapi_CoreApis.Models;
using Microsoft.EntityFrameworkCore;

namespace Webapi_CoreApis.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;

        // ✅ Add JwtService variable
        private readonly JwtService _jwtService;

        // ✅ Inject JwtService also in constructor
        public UserService(ApplicationDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        //  LOGIN METHOD UPDATED WITH JWT TOKEN
        public LoginResponse UserLogin(AccountLoginRequest request)
        {
            // ✅ Check user from database
            var user = _context.UserLogin.AsNoTracking().FirstOrDefault(x =>  x.UserName == request.Username && x.Password == (request.Password ?? ""));

            if (user == null)
            {
                return new LoginResponse
                {
                    Status = false,
                    Message = "Invalid username or password",
                    Token = null
                };
            }

            //  Generate JWT Token
            var token = _jwtService.GenerateToken(user.UserName);

            //  Return token in response
            return new LoginResponse
            {
                Status = true,
                Message = "Login successful",
                Token = token
            };
        }

        // ======================================================
        // ✅ INSERT USER ACCOUNT (Same as your code)
        // ======================================================
        public SuceessMessage Insert_UserAccounts(UserLogin request)
        {
            SuceessMessage successMessage = new SuceessMessage();

            // ✅ Check if user already exists
            var existingUser = _context.UserLogin
                .AsNoTracking()
                .FirstOrDefault(x => x.UserName == request.UserName);

            if (existingUser != null)
            {
                successMessage.Message = "User already exists";
                successMessage.Status = false;
                return successMessage;
            }

            // ✅ Insert new user
            var newUser = new UserLogin
            {
                UserName = request.UserName,
                Password = request.Password
            };

            _context.UserLogin.Add(newUser);
            _context.SaveChanges();

            successMessage.Message = "User registration inserted successfully";
            successMessage.Status = true;

            return successMessage;
        }
    }
}
