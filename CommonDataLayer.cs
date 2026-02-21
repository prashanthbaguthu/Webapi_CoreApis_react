using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.Data.SqlClient;
using System.Data;
using Webapi_CoreApis.CommonSPS;
using Webapi_CoreApis.Entity_Models;
using Webapi_CoreApis.Models;

namespace EmployeeAPI.Data
{
    public class CommonDataLayer
    {
        private readonly string _connectionString;
        public CommonDataLayer(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public SuceessMessage Delete(int id)
        {
            SuceessMessage _SuceessMessage = new SuceessMessage();
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(CommonSps.DeleteEmployee, con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(CommonParameters.EmployeeID, SqlDbType.Int).Value = id;
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                _SuceessMessage.Message = reader["Message"].ToString();
                            }
                        }
                    }
                }
                return _SuceessMessage;
            }
            catch (Exception ex)
            {
                return new SuceessMessage
                {
                    Status = false,
                    Message = "Error occurred: " + ex.Message
                };
            }
            finally
            {
                _SuceessMessage = null;
            }
        }

        public List<Country> GetAllCountries()
        {
            List<Country> countryList = new List<Country>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand(CommonSps.Get_Countries, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            countryList.Add(new Country()
                            {
                                CountryId = Convert.ToInt32(reader["CountryId"]),
                                CountryName = reader["CountryName"].ToString(),
                                CountryCode = reader["CountryCode"].ToString()
                            });
                        }
                    }
                }
            }

            return countryList;
        }
        // ✅ Get States by CountryId
        public List<State> GetStates(int countryId)
        {
            List<State> list = new();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(CommonSps.Get_States_ByCountryId, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(CommonParameters.CountryId, SqlDbType.Int).Value = countryId;
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new State
                    {
                        StateId = Convert.ToInt32(reader["StateId"]),
                        StateName = reader["StateName"].ToString(),
                        CountryId = Convert.ToInt32(reader["CountryId"])
                    });
                }
            }

            return list;
        }
        public List<District> GetDistricts(int stateId)
        {
            List<District> list = new();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(CommonSps.Get_Districts_ByStateId, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(CommonParameters.StateId, SqlDbType.Int).Value = stateId;

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new District
                    {
                        DistrictId = Convert.ToInt32(reader["DistrictId"]),
                        DistrictName = reader["DistrictName"].ToString(),
                        StateId = Convert.ToInt32(reader["StateId"])
                    });
                }
            }

            return list;
        }
        public List<Mandal> GetMandals(int districtId)
        {
            List<Mandal> list = new();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(CommonSps.Get_Mandals_ByDistrictId, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(CommonParameters.DistrictId, SqlDbType.Int).Value = districtId;
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Mandal
                    {
                        MandalId = Convert.ToInt32(reader["MandalId"]),
                        MandalName = reader["MandalName"].ToString(),
                        DistrictId = Convert.ToInt32(reader["DistrictId"])
                    });
                }
            }

            return list;
        }

        public List<Village> GetVillages(int mandalId)
        {
            List<Village> list = new();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(CommonSps.Get_Villages_ByMandalId, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(CommonParameters.MandalId, SqlDbType.Int).Value = mandalId;

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Village
                    {
                        VillageId = Convert.ToInt32(reader["VillageId"]),
                        VillageName = reader["VillageName"].ToString(),
                        MandalId = Convert.ToInt32(reader["MandalId"])
                    });
                }
            }

            return list;
        }
        public SuceessMessage Create_Countries(Country country)
        {
            SuceessMessage _SuceessMessage=new SuceessMessage();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(CommonSps.CreateCountry, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(CommonParameters.CountryName, SqlDbType.NVarChar).Value = country.CountryName;
                cmd.Parameters.Add(CommonParameters.CountryCode, SqlDbType.NVarChar).Value = country.CountryCode;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        _SuceessMessage.Message = reader["Message"].ToString();
                    }
                }
            }
            return (_SuceessMessage);
        }
        public SuceessMessage Delete_Country(int id)
        {
            SuceessMessage _SuceessMessage = new SuceessMessage();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(CommonSps.Delete_Country, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(CommonParameters.CountryID, SqlDbType.Int).Value = id;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        _SuceessMessage.Message = reader["Message"].ToString();
                    }
                }
            }
            return (_SuceessMessage);
        }
        public DataTable GetAllCourses()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(CommonSps.Get_Software_Courses, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(CommonParameters.CourseID, SqlDbType.Int).Value = 0;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt); // Fill DataTable with SP result
                    }
                }
            }
            return dt;
        }

    }

}
