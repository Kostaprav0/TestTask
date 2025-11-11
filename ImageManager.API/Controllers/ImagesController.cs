using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ImageManager.API.Data;
using ImageManager.API.Models;

namespace ImageManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImagesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ImagesController> _logger;

        public ImagesController(AppDbContext context, ILogger<ImagesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/images/all
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<Image>>> GetAllImages()
        {
            try
            {
                var images = await _context.Images
                    .OrderByDescending(i => i.CreatedDate)
                    .ToListAsync();

                return Ok(images);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all images");
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/images/add
        [HttpPost("add")]
        public async Task<ActionResult<Image>> AddImage(IFormFile file)
        {
            try
            {
                Console.WriteLine($"Received file: {file?.FileName}, Size: {file?.Length}, ContentType: {file?.ContentType}");

                if (file == null || file.Length == 0)
                {
                    Console.WriteLine("File is null or empty");
                    return BadRequest("No file uploaded");
                }

                if (!file.ContentType.StartsWith("image/"))
                {
                    Console.WriteLine($"File is not an image: {file.ContentType}");
                    return BadRequest("File is not an image");
                }

                using var memoryStream = new MemoryStream();
                await file.CopyToAsync(memoryStream);

                var image = new Image
                {
                    FileName = file.FileName,
                    Data = memoryStream.ToArray(),
                    ContentType = file.ContentType,
                    FileSize = file.Length
                };

                _context.Images.Add(image);
                await _context.SaveChangesAsync();

                Console.WriteLine($"Image saved successfully: {image.Id}");
                return Ok(image);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AddImage: {ex}");
                _logger.LogError(ex, "Error adding image");
                return StatusCode(500, "Internal server error");
            }
        }

        // PUT: api/images/update/{id}
        [HttpPut("update/{id}")]
        public async Task<ActionResult<Image>> UpdateImage(Guid id, IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest("No file uploaded");

                var existingImage = await _context.Images.FindAsync(id);
                if (existingImage == null)
                    return NotFound($"Image with ID {id} not found");

                using var memoryStream = new MemoryStream();
                await file.CopyToAsync(memoryStream);

                existingImage.FileName = file.FileName;
                existingImage.Data = memoryStream.ToArray();
                existingImage.ContentType = file.ContentType;
                existingImage.FileSize = file.Length;
                existingImage.UpdatedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Ok(existingImage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating image");
                return StatusCode(500, "Internal server error");
            }
        }

        // DELETE: api/images/delete/{id}
        [HttpDelete("delete/{id}")]
        public async Task<ActionResult> DeleteImage(Guid id)
        {
            try
            {
                var image = await _context.Images.FindAsync(id);
                if (image == null)
                    return NotFound($"Image with ID {id} not found");

                _context.Images.Remove(image);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Image deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting image");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}