using Webapi_CoreApis.Entity_Models;

namespace Webapi_CoreApis.Interfaces
{
    public interface ICountryServices
    {
        List<Country> GetAllCountries();
        Country GetCountryById(int id);

        int AddCountry(Country country);
        int UpdateCountry(Country country);
        int DeleteCountry(int id);
    }
}
