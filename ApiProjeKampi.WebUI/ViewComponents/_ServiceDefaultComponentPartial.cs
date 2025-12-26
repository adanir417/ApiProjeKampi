using ApiProjeKampi.WebUI.Dtos.ServiceDtos;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;

namespace ApiProjeKampi.WebUI.ViewComponents
{
    public class _ServiceDefaultComponentPartial:ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _ServiceDefaultComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7085/api/Services");
            if (responseMessage.IsSuccessStatusCode)
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                //Debug.WriteLine(jsonData);
                //Console.WriteLine(jsonData);                
                var values = JsonSerializer.Deserialize<List<ResultServiceDto>>(jsonData, options);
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
