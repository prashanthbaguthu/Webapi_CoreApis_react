using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Webapi_CoreApis.Models
{
    [Table("UserLogin")]  
    public class UserLogin
    {
        [Key]            
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
    }
}
