using ApiProjeKampi.WebUI.Dtos.NotificationDtos;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ApiProjeKampi.WebUI.ViewComponents.AdminLayoutViewComponents._NavbarLayoutComponents._NotificationNavbarAdminLayoutComponents
{
    public class _NotificationNavbarAdminLayoutComponentPartial:ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _NotificationNavbarAdminLayoutComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // You can use _httpClientFactory to make HTTP requests if needed
            // For example, fetching notifications from an API
            // Simulating a delay for demonstration purposes
            //await Task.Delay(1000);

            try {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:7085/api/Notifications");
            var jsonData = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                // Handle error response
                return View("Error");
            }
            var jsonSerializerptions = new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                PropertyNameCaseInsensitive = true
            };
            var notificationList = JsonSerializer.Deserialize<List<ResultNotificationDto>>(jsonData, jsonSerializerptions);
            var newList = notificationList.OrderByDescending(x => x.NotificationDateTime).ToList();

            // Return the view component result
            return View(newList);
            
            }
            catch (Exception ex)
            {
                // Handle exceptions if needed
                // Log the exception or return an error view
                //return View("../../Error.cshtml");
                return View(new List<ResultNotificationDto>());
            }

        }
        
    }
}
