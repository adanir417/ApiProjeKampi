using ApiProjeKampi.WebUI.Dtos.YummyEventDtos;
using Microsoft.AspNetCore.Mvc;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading.Tasks;

namespace ApiProjeKampi.WebUI.Controllers
{
    public class YummyEventController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private JsonSerializerOptions _serializerOptions;

        public YummyEventController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            _serializerOptions = new JsonSerializerOptions() { 
             DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
             PropertyNameCaseInsensitive = true,
            };
        }

        public async Task<IActionResult> Index()
        {
            try {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync("https://localhost:7085/api/YummyEvents");
                if (response.IsSuccessStatusCode)
                { 
                   var jsonData = await response.Content.ReadAsStringAsync();
                   var yummyEventList = JsonSerializer.Deserialize<List<ResultYummyEventDto>>(jsonData, _serializerOptions);
                    return View(yummyEventList);
                }
            }
            catch (SocketException socketException) { return View("Error"); }
            catch (HttpRequestException httpRequestException) { return View("Error"); }

            return View();
        }
        [HttpGet]
        public IActionResult CreateYummyEvent()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateYummyEvent(CreateYummyEventDto createYummyEventDto)
        {
            try {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonSerializer.Serialize(createYummyEventDto);
                var content = new StringContent(jsonData,System.Text.Encoding.UTF8,"application/json");
                var response = await client.PostAsync("https://localhost:7085/api/YummyEvents",content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {                 
                    return View(createYummyEventDto);
                }
            }
            catch (SocketException socketException) { return View("Error"); }
            catch (HttpRequestException httpRequestException) { return View("Error"); }

        }

        [HttpGet]
        public async Task<IActionResult> UpdateYummyEvent(int id)
        {
            try {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync($"https://localhost:7085/api/YummyEvents/GetYummyEvent?id={id}");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var updateYummyEvent = JsonSerializer.Deserialize<UpdateYummyEventDto> (jsonData, _serializerOptions);
                    return View(updateYummyEvent);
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
        public async Task<IActionResult> UpdateYummyEvent(UpdateYummyEventDto updateYummyEventDto)
        {
            try {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonSerializer.Serialize(updateYummyEventDto);
                var content = new StringContent(jsonData,System.Text.Encoding.UTF8,"application/json");
                var response = await client.PutAsync("https://localhost:7085/api/YummyEvents/",content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View(updateYummyEventDto);
                }

            }
            catch (SocketException socketException) { return View("Error"); }
            catch (HttpRequestException httpRequestException) { return View("Error"); }
        }

        public async Task<IActionResult> DeleteYummyEvent(int id)
        {
            try {
                var client = _httpClientFactory.CreateClient();
                var response = await client.DeleteAsync($"https://localhost:7085/api/YummyEvents?id={id}");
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
