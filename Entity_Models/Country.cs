namespace Webapi_CoreApis.Entity_Models
{
    public class Country
    {
        public int CountryId { get; set; }
        public string? CountryName { get; set; }
        public string? CountryCode { get; set; }
    }
    public class State
    {
        public int StateId { get; set; }
        public string StateName { get; set; }
        public int CountryId { get; set; }
    }
    public class District
    {
        public int DistrictId { get; set; }
        public string DistrictName { get; set; }
        public int StateId { get; set; }
    }
    public class Mandal
    {
        public int MandalId { get; set; }
        public string MandalName { get; set; }
        public int DistrictId { get; set; }
    }
    public class Village
    {
        public int VillageId { get; set; }
        public string VillageName { get; set; }
        public int MandalId { get; set; }
    }

}
