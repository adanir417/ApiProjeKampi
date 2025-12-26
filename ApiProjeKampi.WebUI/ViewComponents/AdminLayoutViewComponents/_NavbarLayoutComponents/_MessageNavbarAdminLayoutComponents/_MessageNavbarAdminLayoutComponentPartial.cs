using ApiProjeKampi.WebUI.Dtos.MessageDtos;
using ApiProjeKampi.WebUI.Dtos.NotificationDtos;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ApiProjeKampi.WebUI.ViewComponents.AdminLayoutViewComponents._NavbarLayoutComponents._MessageNavbarAdminLayoutComponents
{
    public class _MessageNavbarAdminLayoutComponentPartial: ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _MessageNavbarAdminLayoutComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync() {

            try { 
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7085/api/Messages/MessageListByIsReadFalse");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                //Debug.WriteLine(jsonData);
                //Console.WriteLine(jsonData);
                JsonSerializerOptions options = new()
                {
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                    PropertyNameCaseInsensitive = true
                };
                var values = JsonSerializer.Deserialize<List<ResultMessageDto>>(jsonData, options);
                //Console.WriteLine("-----------");
                //foreach (var item in values)
                //{
                //    Console.WriteLine(item.CategoryName);
                //}
                var anotherValues = values.OrderByDescending(x => x.SendDate).ToList();
                //foreach (var item in anotherValues)
                //{
                //    Debug.WriteLine(item.SendDate);
                //    Console.WriteLine(item.SendDate);
                //}
                return View(anotherValues);
            }
            return View();
            
            }
            catch (Exception e)
            {
                //return View("../../Error.cshtml");
                return View(new List<ResultMessageDto>());
            }

        }

       
    }    
    
}
