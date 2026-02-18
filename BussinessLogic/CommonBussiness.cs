using DocumentFormat.OpenXml.Office2010.Excel;
using EmployeeAPI.Data;
using System.Data;
using Webapi_CoreApis.Entity_Models;
using Webapi_CoreApis.Models;

namespace EmployeeAPI.Business
{
    public class CommonBusiness
    {
        private readonly CommonDataLayer _CommonLayer;

        // ✅ Inject DataLayer
        public CommonBusiness(CommonDataLayer commonLayer)
        {
            _CommonLayer = commonLayer;
        }

        public SuceessMessage Delete(int id)
        {
            SuceessMessage _SuceessMessage = new SuceessMessage();

            try
            {
                _SuceessMessage = _CommonLayer.Delete(id);
                return _SuceessMessage;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<Country> GetAllCountries()
        {
            return _CommonLayer.GetAllCountries();
        }
        public List<State> GetStates(int countryId)
        {
            return _CommonLayer.GetStates(countryId);
        }

        public List<District> GetDistricts(int stateId)
        {
            return _CommonLayer.GetDistricts(stateId);
        }

        public List<Mandal> GetMandals(int districtId)
        {
            return _CommonLayer.GetMandals(districtId);
        }

        public List<Village> GetVillages(int mandalId)
        {
            return _CommonLayer.GetVillages(mandalId);
        }

        public SuceessMessage Create_Countries(Country country)
        {
            return _CommonLayer.Create_Countries(country);
        }
        public SuceessMessage Delete_Country(int id)
        {
            return _CommonLayer.Delete_Country(id);
        }
        // SOftware COurse Related 
        public DataTable GetAllCourses()
        {
            return _CommonLayer.GetAllCourses();
        }
    }
}
