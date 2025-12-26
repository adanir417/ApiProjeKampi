using ApiProjeKampi.WebUI.Dtos.ImageDtos;
using ApiProjeKampi.WebUI.Dtos.ImagesApiDtos;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text.Json;
using System.IO;
using System.Threading.Tasks;
using System.Net.Sockets;

namespace ApiProjeKampi.WebUI.Controllers
{
    public class GalleryController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly JsonSerializerOptions options;
        private readonly string mediaType;

        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private const long _maxFileSize = 5 * 1024 * 1024; // 5 MB Sınırı - 5 yerine 20 yazarsak 20 MB olur.

        public GalleryController(IHttpClientFactory httpClientFactory, IWebHostEnvironment webHostEnvironment)
        {
            _httpClientFactory = httpClientFactory;
            options = new JsonSerializerOptions()
            {
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                PropertyNameCaseInsensitive = true,
            };
            //mediaType = "application/json";
            mediaType = MediaTypeNames.Application.Json;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {

            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:7085/api/ImagesApi/get-all-gallery-with-title");
            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var values = JsonSerializer.Deserialize<List<ResultImageDto>>(jsonData, options);
                return View(values);

            }
            else
            {
                return View();
            }

        }

        [HttpGet]
        public async Task<IActionResult> CreateImage()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> CreateImage(ImagesApiDto imagesApiDto)
        {
            // 1. Temel Model Doğrulaması
            if (!ModelState.IsValid) return View("Index", imagesApiDto);

            // 2. Güvenlik Kontrolü: Uzantı ve Boyut
            var extension = Path.GetExtension(imagesApiDto.ImageFile.FileName).ToLowerInvariant();

            if (!_allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("ImageFile", "Sadece .jpg, .png, .gif ve .webp dosyaları kabul edilir.");
                return View("Index", imagesApiDto);
            }

            if (imagesApiDto.ImageFile.Length > _maxFileSize)
            {
                ModelState.AddModelError("ImageFile", "Dosya boyutu 5 MB'dan büyük olamaz.");
                return View("Index", imagesApiDto);
            }

            // --- 3. KISIM: YEREL YEDEKLEME ---
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "gallerytemp");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            // Güvenlik için dosya adını sanitize ediyoruz
            string uniqueFileName = $"{Guid.NewGuid()}{extension}";
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imagesApiDto.ImageFile.CopyToAsync(fileStream);
            }

            // --- 4. KISIM: API'YE GÖNDERİM ---
            var client = _httpClientFactory.CreateClient();
            using var content = new MultipartFormDataContent();

            // Dosyayı stream olarak ekle
            var fileContent = new StreamContent(imagesApiDto.ImageFile.OpenReadStream());
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(imagesApiDto.ImageFile.ContentType);
            content.Add(fileContent, "file", imagesApiDto.ImageFile.FileName);

            // Title alanı
            // Content dosyasına new StringContent ile eklenir
            // bu api tarafında [FromForm] ile alınır
            if (!string.IsNullOrEmpty(imagesApiDto.ImageName))
            {
                content.Add(new StringContent(imagesApiDto.ImageName), "title");
            }
            bool responseCheck = false;
            try
            {
                var response = await client.PostAsync("https://localhost:7085/api/ImagesApi", content);
                responseCheck = response.IsSuccessStatusCode;
                if (responseCheck)
                {
                    TempData["Status"] = "Başarılı: Dosya yedeklendi ve API'ye gönderildi.";

                }
                else
                {
                    TempData["Status"] = "Kısmi Başarı: Dosya yedeklendi ancak API sunucusu kabul etmedi.";
                }

            }

            catch (Exception)
            {
                TempData["Status"] = "Uyarı: Dosya yerel yedeğe alındı fakat API bağlantı hatası oluştu.";
            }

            if (responseCheck)
            {
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            //return RedirectToAction("Index");
            return View();

        }

        [HttpGet("/gallery/deleteimage/{id}")]
        public async Task<IActionResult> DeleteImage(int id) {
            try { 
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"https://localhost:7085/api/Images?id={id}");
              

            }
            catch{ }
         return RedirectToAction("Index");
        }


        

    }
}
