namespace Webapi_CoreApis.CommonSPS
{
    public static class CommonSps
    {
        public static string DeleteEmployee = "DeleteEmployee";
        public static string Get_Countries = "Get_Countries";
        public static string Get_States_ByCountryId = "Get_States_ByCountryId";
        public static string Get_Districts_ByStateId = "Get_Districts_ByStateId";
        public static string Get_Mandals_ByDistrictId = "Get_Mandals_ByDistrictId";
        public static string Get_Villages_ByMandalId = "Get_Villages_ByMandalId";
        public static string CreateCountry = "[dbo].[CreateCountry]";
        public static string Delete_Country = "Delete_Country";
        public static string Get_Software_Courses = "Get_Software_Courses";
    }
    public static class CommonParameters
    {
        public static string EmployeeID = "@EmployeeID";
        public static string CountryName = "@CountryName";
        public static string CountryCode = "@CountryCode";
        public static string CountryID = "@CountryID";
        public static string MandalId = "@MandalId";
        public static string DistrictId = "@DistrictId";
        public static string StateId = "@StateId";
        public static string CountryId = "@CountryId";
        public static string CourseID = "@CourseID";
    }
    
}
