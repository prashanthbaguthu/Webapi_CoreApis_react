using Webapi_CoreApis.Entity_Models;

namespace Webapi_CoreApis.Interfaces
{
    public interface ILocationService
    {
        List<Country> GetCountries();
        List<State> GetStates(int countryId);
        List<District> GetDistricts(int stateId);
        List<Mandal> GetMandals(int districtId);
        List<Village> GetVillages(int mandalId);
    }
}
