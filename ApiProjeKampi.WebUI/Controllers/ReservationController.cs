using ApiProjeKampi.WebUI.Dtos.ReservationDtos;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;
using System.Net.Sockets;
using System.Text.Json;

namespace ApiProjeKampi.WebUI.Controllers
{
    public class ReservationController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly JsonSerializerOptions options;
        private readonly string mediaType;

        public ReservationController(IHttpClientFactory httpClientFactory)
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
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync("https://localhost:7085/api/Reservations");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var reservationList = JsonSerializer.Deserialize<List<ResultReservationDto>>(jsonData, options);
                    return View(reservationList);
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
        public IActionResult CreateReservation()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateReservation(CreateReservationDto createReservationDto)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonSerializer.Serialize(createReservationDto);
                var content = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
                var response = await client.PostAsync("https://localhost:7085/api/Reservations", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View(createReservationDto);
                }
            }
            catch (SocketException socketException) { return View("Error"); }
            catch (HttpRequestException httpRequestException) { return View("Error"); }
        }

        [HttpGet]
        public async Task<IActionResult> UpdateReservation(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync($"https://localhost:7085/api/Reservations/GetReservation?id={id}");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var testimoanial = JsonSerializer.Deserialize<UpdateReservationDto>(jsonData, options);
                    return View(testimoanial);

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
        public async Task<IActionResult> UpdateReservation([FromBody] UpdateReservationDto updateReservationDto)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonSerializer.Serialize(updateReservationDto);
                var content = new StringContent(jsonData, System.Text.Encoding.UTF8, mediaType);
                var response = await client.PutAsync("https://localhost:7085/api/Reservations", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View(updateReservationDto);
                }
            }
            catch (SocketException socketException) { return View("Error"); }
            catch (HttpRequestException httpRequestException) { return View("Error"); }


        }

        public async Task<IActionResult> DeleteReservation(int id)
        {
            try
            {

                var client = _httpClientFactory.CreateClient();
                var response = await client.DeleteAsync($"https://localhost:7085/api/Reservations?id={id}");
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
