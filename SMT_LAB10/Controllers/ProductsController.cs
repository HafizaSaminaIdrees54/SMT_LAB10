using SMT_LAB10.Models;
using Microsoft.AspNetCore.Mvc;

namespace SMT_LAB10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ProductStore _store;
        private readonly IWebHostEnvironment _environment;

        public ProductsController(ProductStore store, IWebHostEnvironment environment)
        {
            _store = store;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult GetProducts() => Ok(_store.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            var product = _store.Get(id);
            return product is null ? NotFound("Product not found") : Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromForm] Product product, IFormFile? photo)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (photo is null || photo.Length == 0) return BadRequest("Product image is required");
            var imageError = ValidateImage(photo);
            if (imageError is not null) return BadRequest(imageError);

            product.Image = await SaveImage(photo);
            var created = _store.Add(product);
            return CreatedAtAction(nameof(GetProduct), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromForm] Product updatedProduct, IFormFile? photo)
        {
            var product = _store.Get(id);
            if (product is null) return NotFound("Product not found");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (photo is not null)
            {
                var imageError = ValidateImage(photo);
                if (imageError is not null) return BadRequest(imageError);
                var oldImage = product.Image;
                product.Image = await SaveImage(photo);
                DeleteImage(oldImage);
            }

            product.Title = updatedProduct.Title;
            product.Description = updatedProduct.Description;
            product.Price = updatedProduct.Price;
            product.Quantity = updatedProduct.Quantity;
            product.Status = updatedProduct.Status;
            _store.Update(product);
            return Ok(product);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = _store.Get(id);
            if (product is null) return NotFound("Product not found");
            DeleteImage(product.Image);
            _store.Delete(id);
            return Ok("Product deleted successfully");
        }

        private static string? ValidateImage(IFormFile photo)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension)) return "Only JPG, JPEG, PNG and WEBP images are allowed.";
            if (photo.Length > 5 * 1024 * 1024) return "Maximum image size is 5 MB.";
            if (photo.Length == 0) return "Empty image is not allowed.";
            return null;
        }

        private async Task<string> SaveImage(IFormFile photo)
        {
            var webRoot = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
            var folder = Path.Combine(webRoot, "uploads");
            Directory.CreateDirectory(folder);
            var fileName = Guid.NewGuid() + Path.GetExtension(photo.FileName).ToLowerInvariant();
            await using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
            await photo.CopyToAsync(stream);
            return "/uploads/" + fileName;
        }

        private void DeleteImage(string image)
        {
            if (string.IsNullOrWhiteSpace(image)) return;
            var fileName = Path.GetFileName(image);
            var webRoot = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
            var filePath = Path.Combine(webRoot, "uploads", fileName);
            if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
        }
    }
}
