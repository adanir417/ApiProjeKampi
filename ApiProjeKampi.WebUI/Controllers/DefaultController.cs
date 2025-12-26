using ApiProjeKampi.WebUI.Dtos.ReservationDtos;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ApiProjeKampi.WebUI.Controllers
{
    public class DefaultController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Reservation(CreateReservationDto createReservationDto)
        {
            // API endpoint adresinizi girin
            var apiUrl = "https://localhost:7085/api/Reservations"; 

            using (var httpClient = new HttpClient())
            {
                createReservationDto.ReservationStatus = "Onay Bekliyor";
                var json = JsonSerializer.Serialize(createReservationDto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync(apiUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    ViewBag.ReservationError = null;
                    // Başarılı ise PartialView döndür
                    //AJAX Jquery ile çalışıyor. Burada ayrıca dikkat edilmesi gereken dto ile form verilerinin uyuşması önemli.
                    //return PartialView("~/Views/Shared/Components/_ReservationDefaultComponentPartial/Default.cshtml", createReservationDto);
                    //Burada doğru yolu bulamazsa ajax'a sunucu hatası olarak 500 dönüyor. O sebeple ViewComponent yolunu tam belirtmek gerekiyor.
                    return PartialView("Components/_ReservationDefaultComponentPartial/Default", createReservationDto);
                }
                else
                {
                    // Hata mesajı döndür
                    ViewBag.ReservationError = "Rezervasyon sırasında bir hata oluştu.";
                    return PartialView("Components/_ReservationDefaultComponentPartial/Default", createReservationDto);
                }
            }
        }
    }
}
