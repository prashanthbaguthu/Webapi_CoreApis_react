using Webapi_CoreApis.Models;

namespace Webapi_CoreApis.Interfaces
{
    public interface IUserService
    {
        // ✅ LOGIN should return Token also
        LoginResponse UserLogin(AccountLoginRequest request);

        // ✅ Insert user account
        SuceessMessage Insert_UserAccounts(UserLogin request);
    }
}
