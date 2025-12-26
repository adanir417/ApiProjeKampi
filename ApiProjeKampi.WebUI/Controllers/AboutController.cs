using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
using ApiProjeKampi.WebUI.Dtos.AboutDtos;
using System.Net.Sockets;
using System.Text;

namespace ApiProjeKampi.WebUI.Controllers
{
    public class AboutController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AboutController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync("https://localhost:7085/api/Abouts");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions()
                    {
                        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                        PropertyNameCaseInsensitive = true,
                    };
                    var aboutList = JsonSerializer.Deserialize<List<ResultAboutDto>>(jsonData, options);
                    return View(aboutList);
                }

            }
            catch (SocketException socketException) { return View("Error"); }
            catch (HttpRequestException httpRequestException) { return View("Error"); }
            return View();
        }

        [HttpGet]
        public IActionResult CreateAbout()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAbout(CreateAboutDto createAboutDto)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonSerializer.Serialize(createAboutDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("https://localhost:7085/api/Abouts", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");

                }
                else
                {
                    return View(createAboutDto);
                }
            }
            catch (SocketException socketException) { return View("Error"); }
            catch (HttpRequestException httpRequestException) { return View("Error"); }

        }

        [HttpGet]
        public async Task<IActionResult> UpdateAbout(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync($"https://localhost:7085/api/Abouts/GetAboutByID?id={id}");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions()
                    {
                        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                        PropertyNameCaseInsensitive = true,
                    };
                    var about = JsonSerializer.Deserialize<UpdateAboutDto>(jsonData, options);
                    return View(about);
                }
                else
                {

                }
            }
            catch (SocketException socketException) { return View("Error"); }
            catch (HttpRequestException httpRequestException) { return View("Error"); }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAbout(UpdateAboutDto updateAboutDto)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonSerializer.Serialize(updateAboutDto);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PutAsync("https://localhost:7085/api/Abouts", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");

                }
                else
                {
                    return View(updateAboutDto);
                }
            }
            catch (SocketException socketException) { return View("Error"); }
            catch (HttpRequestException httpRequestException) { return View("Error"); }

        }

        public async Task<IActionResult> DeleteAbout(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.DeleteAsync($"https://localhost:7085/api/Abouts?id={id}");
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
            }
            catch (SocketException socketException) { return View("Error"); }
            catch (HttpRequestException httpRequestException) { return View("Error"); }
            return View("Error");
        }

        public async Task<IActionResult> Details(int id) {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync($"https://localhost:7085/api/Abouts/GetAboutByID?id={id}");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions()
                    {
                        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                        PropertyNameCaseInsensitive = true,
                    };
                    var about = JsonSerializer.Deserialize<GetAboutByIdDto>(jsonData, options);
                    return View(about);
                }
                else
                {
                    return RedirectToAction("Index");
                }

            }
            catch (SocketException socketException) { return View("Error"); }
            catch (HttpRequestException httpRequestException) { return View("Error"); }
            return RedirectToAction("Index");
        }


    }
}
