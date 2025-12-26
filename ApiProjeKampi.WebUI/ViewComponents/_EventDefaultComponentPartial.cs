using ApiProjeKampi.WebUI.Dtos.EventDtos;
using ApiProjeKampi.WebUI.Dtos.ServiceDtos;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ApiProjeKampi.WebUI.ViewComponents
{
    public class _EventDefaultComponentPartial:ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _EventDefaultComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7085/api/YummyEvents");
            if (responseMessage.IsSuccessStatusCode)
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                //Debug.WriteLine(jsonData);
                //Console.WriteLine(jsonData);                
                var values = JsonSerializer.Deserialize<List<ResultEventDto>>(jsonData, options);
                //Console.WriteLine("-----------");
                //foreach (var item in values) {
                //    Console.WriteLine(item.Title);
                //}
                return View(values);
            }

            return View();
        }
    }
}
