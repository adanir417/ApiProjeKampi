using ApiProjeKampi.WebUI.Dtos.ChefDtos;
using Microsoft.AspNetCore.Mvc;
using System.Net.Sockets;
using System.Text.Json;

namespace ApiProjeKampi.WebUI.Controllers
{
    public class ChefController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private JsonSerializerOptions _serializerOptions;

        public ChefController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            _serializerOptions = new JsonSerializerOptions()
            {
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                PropertyNameCaseInsensitive = true,
            };
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync("https://localhost:7085/api/Chefs");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var yummyEventList = JsonSerializer.Deserialize<List<ResultChefDto>>(jsonData, _serializerOptions);
                    return View(yummyEventList);
                }
            }
            catch (SocketException socketException) { return View("Error"); }
            catch (HttpRequestException httpRequestException) { return View("Error"); }

            return View();
        }
        [HttpGet]
        public IActionResult CreateChef()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateChef(CreateChefDto createChefDto)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonSerializer.Serialize(createChefDto);
                var content = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
                var response = await client.PostAsync("https://localhost:7085/api/Chefs", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View(createChefDto);
                }
            }
            catch (SocketException socketException) { return View("Error"); }
            catch (HttpRequestException httpRequestException) { return View("Error"); }

        }

        [HttpGet]
        public async Task<IActionResult> UpdateChef(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync($"https://localhost:7085/api/Chefs/GetChef?id={id}");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var updateChef = JsonSerializer.Deserialize<UpdateChefDto>(jsonData, _serializerOptions);
                    return View(updateChef);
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
        public async Task<IActionResult> UpdateChef(UpdateChefDto updateChefDto)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonSerializer.Serialize(updateChefDto);
                var content = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
                var response = await client.PutAsync("https://localhost:7085/api/Chefs/", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View(updateChefDto);
                }

            }
            catch (SocketException socketException) { return View("Error"); }
            catch (HttpRequestException httpRequestException) { return View("Error"); }
        }

        public async Task<IActionResult> DeleteChef(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.DeleteAsync($"https://localhost:7085/api/Chefs?id={id}");
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return RedirectToAction("Index");
                }
            }
            catch (SocketException socketException) { return View("Error"); }
            catch (HttpRequestException httpRequestException) { return View("Error"); }

        }
    }
}
