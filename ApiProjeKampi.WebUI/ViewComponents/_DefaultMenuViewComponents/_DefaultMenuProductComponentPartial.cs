using ApiProjeKampi.WebUI.Dtos.ProductDtos;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ApiProjeKampi.WebUI.ViewComponents._DefaultMenuViewComponents
{
    public class _DefaultMenuProductComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _DefaultMenuProductComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7085/api/Products");
            if (responseMessage.IsSuccessStatusCode)
            {
                var responseData = await responseMessage.Content.ReadAsStringAsync();
                JsonSerializerOptions option = new JsonSerializerOptions()
                {
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                    PropertyNameCaseInsensitive = true
                };
                var values = JsonSerializer.Deserialize<List<ResultProductDto>>(responseData, option);
                foreach (var item in values) {
                    var clientImg = _httpClientFactory.CreateClient();
                    var name = item.ProductName;
                    name = name.Replace(" ", "").Trim().ToLower();
                    name = name.Replace('ı','i');
                    name = name.Replace('ö','o');
                    name = name.Replace('ü','u');
                    name = name.Replace('ç','c');
                    name = name.Replace('ğ','g');
                    name = name.Replace('ş','s');
                    string baseAddress = "https://localhost:7085/api/ImagesApi";
                    var response = await clientImg.GetAsync($"{baseAddress}/{name}/1.jpg");
                    if (response.IsSuccessStatusCode) {
                        item.ImageUrl = baseAddress + "/" + name + "/" + "1.jpg";
                    }
                    var response2 = await clientImg.GetAsync($"{baseAddress}/{name}/1.jpeg");
                    if (response2.IsSuccessStatusCode)
                    {
                        item.ImageUrl = baseAddress + "/" + name + "/" + "1.jpeg";
                    }
                    var response3 = await clientImg.GetAsync($"{baseAddress}/{name}/1.webp");
                    if (response3.IsSuccessStatusCode)
                    {
                        item.ImageUrl = baseAddress + "/" + name + "/" + "1.webp";
                    }
                    Debug.WriteLine(item.ImageUrl);
                }
                return View(values);
            }

            return View();

        }
    }
}
