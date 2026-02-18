using System.ComponentModel.DataAnnotations;

namespace Webapi_CoreApis.Entity_Models
{
        public class EmployeeImage
        {
            [Key]
            public int ImageId { get; set; }
            public string? FileName { get; set; }
            public string? FilePath { get; set; }
            public DateTime UploadedAt { get; set; } = DateTime.Now;
        }
}
