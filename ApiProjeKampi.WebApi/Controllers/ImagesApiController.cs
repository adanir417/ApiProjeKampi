using ApiProjeKampi.WebApi.Context;
using ApiProjeKampi.WebApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.IO;

namespace ApiProjeKampi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesApiController : ControllerBase
    {
        private readonly string _imageRoot = Path.Combine(Directory.GetCurrentDirectory(), "Images");
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly string[] _permittedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private readonly long _fileSizeLimit = 10 * 1024 * 1024; // 10 MB
        private readonly Dictionary<string, string> _fileSignature = new Dictionary<string, string>
        {
            { ".jpg", "FFD8FF" },
            { ".jpeg", "FFD8FF" },
            { ".png", "89504E47" },
            { ".webp", "52494646" } // RIFF
        };
        private readonly ApiContext _context;


        public ImagesApiController(IWebHostEnvironment webHostEnvironment, ApiContext context)
        {
            _webHostEnvironment = webHostEnvironment;
            _context = context;
        }

        // GET api/images/{folder}/{fileName}
        [HttpGet("{folder}/{fileName}")]
        public IActionResult GetImage(string folder, string fileName)
        {
            //Debug.WriteLine(_imageRoot);
            //Console.WriteLine(_imageRoot);

            var filePath = Path.Combine(_imageRoot, "menu" ,folder, fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var contentType = GetContentType(filePath);
            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);

            return new FileStreamResult(stream, contentType);
        }

        // GET api/images/get-chef-image/{fileName}
        [HttpGet("get-chef-image/{fileName}")]
        public IActionResult GetChefImage(string fileName)
        {
            //Debug.WriteLine(_imageRoot);
            //Console.WriteLine(_imageRoot);

            var filePath = Path.Combine(_imageRoot, "chefs", fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var contentType = GetContentType(filePath);
            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);

            return new FileStreamResult(stream, contentType);
        }

        // GET api/images/get-all-gallery
        [HttpGet("get-all-gallery")]
        public IActionResult GetAllGalleryImage()
        {
            var galleryPath = Path.Combine(_imageRoot, "gallery");
            if (!Directory.Exists(galleryPath))
                return NotFound("Gallery folder not found.");

            var filePaths = Directory.GetFiles(galleryPath)
                .Where(f => _permittedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
                .ToList();

            var images = filePaths.Select(path => new
            {
                FileName = Path.GetFileName(path),                
                Url = Url.Action(nameof(GetGalleryImage), "ImagesApi", new { fileName = Path.GetFileName(path) }, Request.Scheme)
            }).ToList();

            return Ok(images);
        }

        // GET api/images/get-all-gallery-with-title
        [HttpGet("get-all-gallery-with-title")]
        public IActionResult GetAllGalleryImageWithTitle()
        {
            var images = _context.Images
                .Select(img => new
                {
                    ImageId = img.ImageId,
                    ImageTitle = img.ImageTitle,
                    ImageUrl = Url.Action(nameof(GetGalleryImage), "ImagesApi", new { fileName = Path.GetFileName(img.ImageUrl) }, Request.Scheme)
                })
                .ToList();

            return Ok(images);
        }

        // Optionally, add this helper endpoint to serve individual gallery images
        [HttpGet("gallery/{fileName}")]
        public IActionResult GetGalleryImage(string fileName)
        {
            var filePath = Path.Combine(_imageRoot, "gallery", fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var contentType = GetContentType(filePath);
            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);

            return new FileStreamResult(stream, contentType);
        }


        // GET api/images/get-chef-image/{fileName}
        [HttpGet("get-testimonial-image/{fileName}")]
        public IActionResult GetTestimonialImages(string fileName)
        {
            //Debug.WriteLine(_imageRoot);
            //Console.WriteLine(_imageRoot);

            var filePath = Path.Combine(_imageRoot, "testimonialimages", fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var contentType = GetContentType(filePath);
            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);

            return new FileStreamResult(stream, contentType);
        }

        [HttpPost]
        [Consumes("multipart/form-data")] // Sadece form-data kabul eder
        public async Task<IActionResult> PostImage(IFormFile file, [FromForm] string? title)
        {
            //Burası bir örnek olup, gerçek projelerde daha kapsamlı validasyonlar yapılmalıdır.
            // Örneğin, dosya boyutu, içerik tipi, dosya imzası kontrolü vb.


            // Api Path - https://localhost:7085/api/ImagesApi       


            // 1. Dosya var mı kontrolü
            if (file == null || file.Length == 0)
                return BadRequest("Dosya gönderilmedi.");

            // 2. Uzantı kontrolü (Güvenlik katmanı)
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(ext) || !_permittedExtensions.Contains(ext))
                return BadRequest("Geçersiz dosya formatı.");

            try
            {
                // 3. Kayıt dizini hazırlığı
                //string uploadPath = Path.Combine(_webHostEnvironment.ContentRootPath, "UploadedFiles");
                string uploadPath = Path.Combine(_imageRoot, "gallery");
                if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

                // 4. Benzersiz dosya ismi oluşturma
                string trustedFileName = $"{Guid.NewGuid()}{ext}";
                string fullPath = Path.Combine(uploadPath, trustedFileName);

                // 5. Dosyayı diske kaydetme
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                //Post işlemleri (veritabanı kaydı vb.) burada yapılabilir
                //_context.Images.Add(new Image
                //{
                //    ImageName = trustedFileName,
                //    Title = title,
                //    ImagePath = Path.Combine("gallery", trustedFileName)
                //});

                var path = Path.Combine("Images", "gallery", trustedFileName);
                path = path.Replace("\\", "/"); // URL uyumluluğu için ters eğik çizgileri düz eğik çizgilere çevir

                _context.Images.Add(new Image { 
                ImageTitle = title ?? trustedFileName,
                ImageUrl = path
                });
                _context.SaveChanges();

                // 6. Başarılı yanıt (Dosya yolu veya ID dönebilirsiniz)
                return Ok(new
                {
                    Message = "Dosya API tarafına başarıyla kaydedildi.",
                    FileName = trustedFileName,
                    StoragePath = fullPath
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Sunucu hatası: {ex.Message}");
            }
        }





        //GET IMAGE CONTENT TYPES
        private string GetContentType(string path)
        {
            var ext = Path.GetExtension(path).ToLowerInvariant();
            return ext switch
            {
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                ".gif" => "image/gif",
                _ => "application/octet-stream",
            };
        }



    }
}
