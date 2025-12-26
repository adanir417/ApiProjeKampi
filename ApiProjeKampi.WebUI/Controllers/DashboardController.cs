using ApiProjeKampi.WebUI.Dtos.GroupReservationDtos;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebUI.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DashboardController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public IActionResult Index()
        {
            try {
                var client = _httpClientFactory.CreateClient();
                var response = client.GetFromJsonAsync<List<ResultGroupReservationDto>>("https://localhost:7085/api/GroupReservations").Result;
                return View(response);
            }
            catch (Exception ex)
            {
                
            }
            return View();
        }

       
    }
}
