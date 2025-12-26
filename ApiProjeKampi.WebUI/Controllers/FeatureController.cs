using ApiProjeKampi.WebUI.Dtos.FeatureDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ApiProjeKampi.WebUI.Controllers
{
    public class FeatureController : Controller
    {

        private readonly IHttpClientFactory _httpClientFactory;

        public FeatureController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync("https://localhost:7085/api/Features");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions()
                    {
                        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                        PropertyNameCaseInsensitive = true
                    };
                    var productList = JsonSerializer.Deserialize<List<ResultFeatureDto>>(jsonData, options);

                    return View(productList);

                }

            }
            catch (SocketException socketException)
            {
                return View("Error");

            }
            catch (HttpRequestException httpRequestException)
            {
                return View("Error");

            }
            return View("Error");
        }

        [HttpGet]
        public async Task<IActionResult> CreateFeature()
        {                                        
             return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateFeature(CreateFeatureDto createFeatureDto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var client = _httpClientFactory.CreateClient();
                    var jsonData = JsonSerializer.Serialize(createFeatureDto);
                    var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync("https://localhost:7085/api/Features", content);
                    if (response.IsSuccessStatusCode)
                    {
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        return View(createFeatureDto);
                    }
                }
            }
            catch (SocketException socketException)
            {
                return View("Error");

            }
            catch (HttpRequestException httpRequestException)
            {
                return View("Error");

            }
            return View("Error");


        }


        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync($"https://localhost:7085/api/Features/GetFeature?id={id}");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions()
                    {
                        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                        PropertyNameCaseInsensitive = true,
                    };
                    var product = JsonSerializer.Deserialize<GetByIdFeatureDto>(jsonData, options);
                    return View(product);
                }

            }
            catch (SocketException socketException)
            {
                return View("Error");

            }
            catch (HttpRequestException httpRequestException)
            {
                return View("Error");

            }
            return View("Error");

        }

        [HttpGet]
        public async Task<IActionResult> UpdateFeature(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync($"https://localhost:7085/api/Features/GetFeature?id={id}");
               
                if (response.IsSuccessStatusCode)
                {                   

                    var jsonData = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions()
                    {
                        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                        PropertyNameCaseInsensitive = true,
                    };
                    var feature = JsonSerializer.Deserialize<UpdateFeatureDto>(jsonData, options);
                    return View(feature);
                }
            }
            catch (SocketException socketException)
            {
                return View("Error");

            }
            catch (HttpRequestException httpRequestException)
            {
                return View("Error");

            }
            return View("Error");

        }

        [HttpPost]
        public async Task<IActionResult> UpdateFeature(UpdateFeatureDto updateFeatureDto)
        {           
            try
            {
                Console.WriteLine(updateFeatureDto.IsActive);
                if (ModelState.IsValid)
                {
                    var client = _httpClientFactory.CreateClient();
                    var jsonData = JsonSerializer.Serialize(updateFeatureDto);
                    var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                    var response = await client.PutAsync("https://localhost:7085/api/Features", content);

                }

                else
                {
                    return View("Error");
                }
            }
            catch (SocketException socketException)
            {
                return View("Error");

            }
            catch (HttpRequestException httpRequestException)
            {
                return View("Error");

            }
            return RedirectToAction("Index");
        }



        public async Task<IActionResult> DeleteFeature(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.DeleteAsync($"https://localhost:7085/api/Features?id={id}");
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View("Error");
                }
            }
            catch (SocketException socketException)
            {
                return View("Error");

            }
            catch (HttpRequestException httpRequestException)
            {
                return View("Error");

            }
        }
    }
}
