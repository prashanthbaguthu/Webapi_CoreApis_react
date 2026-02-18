using Microsoft.AspNetCore.Mvc;
using Webapi_CoreApis.Data;
using Webapi_CoreApis.Entity_Models;
using Webapi_CoreApis.Models;

namespace Webapi_CoreApis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImageUploadController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        // ✅ Inject DbContext
        public ImageUploadController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("upload-multiple")]
        public async Task<IActionResult> UploadMultipleImages(List<IFormFile> files)
        {
            if (files == null || files.Count == 0)
                return BadRequest("No files selected");

            // Folder path: wwwroot/uploads
            var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot","uploads");

            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);

            List<EmployeeImage> savedImages = new List<EmployeeImage>();

            foreach (var file in files)
            {
                // ✅ Generate unique file name
                var uniqueFileName =  Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

                var filePath = Path.Combine(uploadFolder, uniqueFileName);

                // ✅ Save file to folder
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // ✅ Save record in Database
                var image = new Entity_Models.EmployeeImage
                {
                    FileName = file.FileName,
                    FilePath = "/uploads/" + uniqueFileName,
                    UploadedAt = DateTime.Now
                };

                _context.EmployeeImages.Add(image);
                savedImages.Add(image);
            }

            // ✅ Save all records
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Images uploaded & saved in DB successfully",
                images = savedImages
            });
        }

        // ✅ Get All Images from Database
        [HttpGet]
        public IActionResult GetAllImages()
        {
            return Ok(_context.EmployeeImages.ToList());
        }

        // ✅ Delete Image (DB + Folder)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteImage(int id)
        {
            var image = await _context.EmployeeImages.FindAsync(id);

            if (image == null)
                return NotFound("Image not found");

            // Delete physical file
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot",image.FilePath.TrimStart('/'));

            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }

            // Delete from DB
            _context.EmployeeImages.Remove(image);
            await _context.SaveChangesAsync();

            return Ok("Image deleted successfully");
        }
    }
}
