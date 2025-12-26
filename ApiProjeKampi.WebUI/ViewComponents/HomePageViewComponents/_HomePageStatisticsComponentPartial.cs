using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ApiProjeKampi.WebUI.ViewComponents.HomePageViewComponents
{
    public class _HomePageStatisticsComponentPartial:ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _HomePageStatisticsComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync() {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetFromJsonAsync<int>("https://localhost:7085/api/Statistics/ProductCount",new JsonSerializerOptions { 
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            });
            ViewBag.StatisticsV1 = response;

            var client2 = _httpClientFactory.CreateClient();
            var response2 = await client2.GetFromJsonAsync<int>("https://localhost:7085/api/Statistics/ReservationCount", new JsonSerializerOptions { 
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            });
            ViewBag.StatisticsV2 = response2;

            var client3 = _httpClientFactory.CreateClient();
            var response3 = await client3.GetFromJsonAsync<int>("https://localhost:7085/api/Statistics/ChefCount", new JsonSerializerOptions { 
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            });
            ViewBag.StatisticsV3 = response3;

            var client4 = _httpClientFactory.CreateClient();
            var response4 = await client4.GetFromJsonAsync<int>("https://localhost:7085/api/Statistics/TotalGuestCount", new JsonSerializerOptions { 
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            });
            ViewBag.StatisticsV4 = response4;



            return View();
        }
    }
}
