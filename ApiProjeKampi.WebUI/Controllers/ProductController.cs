using ApiProjeKampi.WebUI.Dtos.CategoryDtos;
using ApiProjeKampi.WebUI.Dtos.ProductDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ApiProjeKampi.WebUI.Controllers
{
    public class ProductController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ProductController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync("https://localhost:7085/api/Products/GetProductsWithCategories");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions()
                    {
                        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                        PropertyNameCaseInsensitive = true
                    };
                    var productList = JsonSerializer.Deserialize<List<GetProductWithCategoryDto>>(jsonData, options);

                    return View(productList);

                }

            }
            catch (SocketException socketException)
            {
                return View("Error");

            }
            catch (HttpRequestException httpRequestException)
            {
                return View("Error");

            }
            return View("Error");
        }

        [HttpGet]
        public async Task<IActionResult> CreateProduct()
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync("https://localhost:7085/api/Categories");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions()
                    {
                        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                        PropertyNameCaseInsensitive = true
                    };
                    var categoriesList = JsonSerializer.Deserialize<List<ResultCategoryDto>>(jsonData, options);
                    var categorySelected = categoriesList.Select(x => new
                    {
                        Value = x.CategoryId,
                        Text = x.CategoryName
                    }).ToList();
                    ViewBag.Categories = new SelectList(categorySelected, "Value", "Text");
                    return View();
                }
            }
            catch (SocketException socketException)
            {
                return View("Error");

            }
            catch (HttpRequestException httpRequestException)
            {
                return View("Error");

            }
            return View("Error");


        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto createProductDto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var client = _httpClientFactory.CreateClient();
                    var jsonData = JsonSerializer.Serialize(createProductDto);
                    var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync("https://localhost:7085/api/Products/CreateProductWithCategoryId", content);
                    if (response.IsSuccessStatusCode)
                    {
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        return View(createProductDto);
                    }
                }
            }
            catch (SocketException socketException)
            {
                return View("Error");

            }
            catch (HttpRequestException httpRequestException)
            {
                return View("Error");

            }
            return View("Error");


        }


        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync($"https://localhost:7085/api/Products/GetProductWithCategory?id={id}");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions()
                    {
                        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                        PropertyNameCaseInsensitive = true,
                    };
                    var product = JsonSerializer.Deserialize<GetProductWithCategoryDto>(jsonData, options);

                    var clientImg = _httpClientFactory.CreateClient();
                    var name = product.ProductName;
                    name = name.Replace(" ", "").Trim().ToLower();
                    name = name.Replace('ı', 'i');
                    name = name.Replace('ö', 'o');
                    name = name.Replace('ü', 'u');
                    name = name.Replace('ç', 'c');
                    name = name.Replace('ğ', 'g');
                    name = name.Replace('ş', 's');
                    string baseAddress = "https://localhost:7085/api/ImagesApi";
                    var responseImage = await clientImg.GetAsync($"{baseAddress}/{name}/1.jpg");
                    if (responseImage.IsSuccessStatusCode)
                    {
                        product.ImageUrl = baseAddress + "/" + name + "/" + "1.jpg";
                    }
                    var responseImage2 = await clientImg.GetAsync($"{baseAddress}/{name}/1.jpeg");
                    if (responseImage2.IsSuccessStatusCode)
                    {
                        product.ImageUrl = baseAddress + "/" + name + "/" + "1.jpeg";
                    }
                    var responseImage3 = await clientImg.GetAsync($"{baseAddress}/{name}/1.webp");
                    if (responseImage3.IsSuccessStatusCode)
                    {
                        product.ImageUrl = baseAddress + "/" + name + "/" + "1.webp";
                    }
                    //Debug.WriteLine(product.ImageUrl);

                    return View(product);
                }

            }
            catch (SocketException socketException)
            {
                return View("Error");

            }
            catch (HttpRequestException httpRequestException)
            {
                return View("Error");

            }
            return View("Error");

        }

        [HttpGet]
        public async Task<IActionResult> UpdateProduct(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync($"https://localhost:7085/api/Products/GetProductWithCategory?id={id}");
                var client2 = _httpClientFactory.CreateClient();
                var response2 = await client.GetAsync("https://localhost:7085/api/Categories");
                if (response.IsSuccessStatusCode && response2.IsSuccessStatusCode)
                {
                    var jsonDataCategory = await response2.Content.ReadAsStringAsync();
                    var optionsCategory = new JsonSerializerOptions()
                    {
                        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                        PropertyNameCaseInsensitive = true
                    };
                    var categoriesList = JsonSerializer.Deserialize<List<ResultCategoryDto>>(jsonDataCategory, optionsCategory);
                    var categorySelected = categoriesList.Select(x => new
                    {
                        Value = x.CategoryId,
                        Text = x.CategoryName
                    }).ToList();
                    ViewBag.Categories = new SelectList(categorySelected, "Value", "Text");

                    var jsonData = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions()
                    {
                        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                        PropertyNameCaseInsensitive = true,
                    };
                    var product = JsonSerializer.Deserialize<UpdateProductDto>(jsonData, options);
                    return View(product);
                }
            }
            catch (SocketException socketException)
            {
                return View("Error");

            }
            catch (HttpRequestException httpRequestException)
            {
                return View("Error");

            }
            return View("Error");

        }

        [HttpPost]
        public async Task<IActionResult> UpdateProduct(UpdateProductDto updateProductDto)
        {
            Console.WriteLine("Şimdi Ürün güncelleme yapılma işlemi başladı");
            try
            {
                if (ModelState.IsValid)
                {
                    var client = _httpClientFactory.CreateClient();
                    var jsonData = JsonSerializer.Serialize(updateProductDto);
                    var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                    var response = await client.PutAsync("https://localhost:7085/api/Products/UpdateProductWithCategoryId", content);

                }

                else
                {
                    return View("Error");
                }
            }
            catch (SocketException socketException)
            {
                return View("Error");

            }
            catch (HttpRequestException httpRequestException)
            {
                return View("Error");

            }
            return RedirectToAction("Index");
        }



        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.DeleteAsync($"https://localhost:7085/api/Products?id={id}");
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View("Error");
                }
            }
            catch (SocketException socketException)
            {
                return View("Error");

            }
            catch (HttpRequestException httpRequestException)
            {
                return View("Error");

            }
        }

    }
}
