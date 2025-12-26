using ApiProjeKampi.WebUI.Dtos.WhyChooseYummyDtos;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;
using System.Net.Sockets;
using System.Text.Json;

namespace ApiProjeKampi.WebUI.Controllers
{
    public class WhyChooseYummyController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly JsonSerializerOptions options;
        private readonly string mediaType;

        public WhyChooseYummyController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            options = new JsonSerializerOptions()
            {
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                PropertyNameCaseInsensitive = true,
            };
            //mediaType = "application/json";
            mediaType = MediaTypeNames.Application.Json;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync("https://localhost:7085/api/Services");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();                    
                    var whyChooseYummyList = JsonSerializer.Deserialize<List<ResultWhyChooseYummyDto>>(jsonData, options);
                    return View(whyChooseYummyList);
                }
                else
                {
                    return View("Error");
                }
            }
            catch (SocketException socketException) { return View("Error"); }
            catch (HttpRequestException httpRequestException) { return View("Error"); }
            
        }

        [HttpGet]
        public IActionResult CreateWhyChooseYummy() {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateWhyChooseYummy(CreateWhyChooseYummyDto createWhyChooseYummyDto) {
            try {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonSerializer.Serialize(createWhyChooseYummyDto);
                var content = new StringContent(jsonData,System.Text.Encoding.UTF8, "application/json");
                var response = await client.PostAsync("https://localhost:7085/api/Services", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View(createWhyChooseYummyDto);
                }
            }
            catch (SocketException socketException) { return View("Error"); }
            catch (HttpRequestException httpRequestException) { return View("Error"); }
        }

        [HttpGet]
        public async Task<IActionResult> UpdateWhyChooseYummy(int id)
        {
            try {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync($"https://localhost:7085/api/Services/GetService?id={id}");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var whyChooseYummy = JsonSerializer.Deserialize<UpdateWhyChooseYummyDto>(jsonData, options);
                    return View(whyChooseYummy);

                }
                else
                {
                    return RedirectToAction("Index");
                }
            }
            catch (SocketException socketException) { return View("Error"); }
            catch (HttpRequestException httpRequestException) { return View("Error"); }

        }

        [HttpPost]
        public async Task<IActionResult> UpdateWhyChooseYummy(UpdateWhyChooseYummyDto updateWhyChooseYummyDto)
        {
            try {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonSerializer.Serialize(updateWhyChooseYummyDto);
                var content = new StringContent(jsonData, System.Text.Encoding.UTF8, mediaType);
                var response = await client.PutAsync("https://localhost:7085/api/Services", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View(updateWhyChooseYummyDto);
                }
            }
            catch (SocketException socketException) { return View("Error"); }
            catch (HttpRequestException httpRequestException) { return View("Error"); }


        }

        public async Task<IActionResult> DeleteWhyChooseYummy(int id)
        {
            try {

                var client = _httpClientFactory.CreateClient();
                var response = await client.DeleteAsync($"https://localhost:7085/api/Services?id={id}");
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return RedirectToAction("Error");
                }
            }
            catch (SocketException socketException) { return View("Error"); }
            catch (HttpRequestException httpRequestException) { return View("Error"); }
        }


    }
}
