using EmployeeAPI.Business;
using Webapi_CoreApis.Entity_Models;
using Webapi_CoreApis.Interfaces;

namespace Webapi_CoreApis.Services
{
    public class CountryService : ICountryServices
    {
        private readonly CommonBusiness _business;

        public CountryService(CommonBusiness business)
        {
            _business = business;
        }

        // ✅ Get All Countries
        public List<Country> GetAllCountries()
        {
            return _business.GetAllCountries();
        }

        // Other methods (later)
        public Country GetCountryById(int id)
        {
            throw new NotImplementedException();
        }

        public int AddCountry(Country country)
        {
            throw new NotImplementedException();
        }

        public int UpdateCountry(Country country)
        {
            throw new NotImplementedException();
        }

        public int DeleteCountry(int id)
        {
            throw new NotImplementedException();
        }
    }
}
