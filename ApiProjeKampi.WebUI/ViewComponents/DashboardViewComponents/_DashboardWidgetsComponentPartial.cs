using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Text.Json;

namespace ApiProjeKampi.WebUI.ViewComponents.DashboardViewComponents
{
    public class _DashboardWidgetsComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClient;

        public _DashboardWidgetsComponentPartial(IHttpClientFactory httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            Random rnd = new Random();
            var r1 = rnd.Next(1,35);
            var r2 = rnd.Next(1,35);
            var r3 = rnd.Next(1,35);
            var r4 = rnd.Next(1,35);

            var client = _httpClient.CreateClient();
            var response = await client.GetAsync("https://localhost:7085/api/Reservations/count");
            ViewBag.v1 = await response.Content.ReadAsStringAsync();
            ViewBag.r1 = r1;

            var client2 = _httpClient.CreateClient();
            var response2 = await client2.GetAsync("https://localhost:7085/api/Reservations/customer");
            ViewBag.v2 = await response2.Content.ReadAsStringAsync();
            ViewBag.r2 = r2;

            var client3 = _httpClient.CreateClient();
            var response3 = await client3.GetAsync("https://localhost:7085/api/Reservations/pending");
            ViewBag.v3 = await response3.Content.ReadAsStringAsync();
            ViewBag.r3 = r3;

            var client4 = _httpClient.CreateClient();
            var response4 = await client4.GetAsync("https://localhost:7085/api/Reservations/approved");
            ViewBag.v4 = await response4.Content.ReadAsStringAsync();
            ViewBag.r4 = r4;


            return View();
        }
    }
}
