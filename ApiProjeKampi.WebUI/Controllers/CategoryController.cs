using ApiProjeKampi.WebUI.Dtos.CategoryDtos;
using ApiProjeKampi.WebUI.Dtos.ProductDtos;
using Microsoft.AspNetCore.Mvc;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ApiProjeKampi.WebUI.Controllers
{
    public class CategoryController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CategoryController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> CategoryList()
        {

            try
            {
                var client = _httpClientFactory.CreateClient();
                var responseMessage = await client.GetAsync("https://localhost:7085/api/Categories");
                if (responseMessage.IsSuccessStatusCode)
                {
                    JsonSerializerOptions options = new JsonSerializerOptions()
                    {
                        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                        PropertyNameCaseInsensitive = true
                    };
                    var jsonData = await responseMessage.Content.ReadAsStringAsync();
                    // Deserialize the JSON data into a suitable model class
                    // Assuming you have a model class named Category
                    var categories = JsonSerializer.Deserialize<List<ResultCategoryDto>>(jsonData, options);

                    var clientProduct = _httpClientFactory.CreateClient();
                    var responseMessageProduct = await clientProduct.GetAsync("https://localhost:7085/api/Products/GetProductsWithCategories");
                    if (responseMessageProduct.IsSuccessStatusCode)
                    {
                        var jsonDataProduct = await responseMessageProduct.Content.ReadAsStringAsync();
                        var products = JsonSerializer.Deserialize<List<ResultProductDto>>(jsonDataProduct, options);
                        //var productsByCategory = products
                        //    .GroupBy(p => p.CategoryId)
                        //    .ToDictionary(g => g.Key, g => g.ToList());
                        var result = products
     .GroupBy(p => new { p.CategoryId, p.CategoryName }) // Kategoriye göre grupla
     .Select(g => new
     {
         categoryId = g.Key.CategoryId,
         categoryName = g.Key.CategoryName, // İsterseniz ismi de ekleyebilirsiniz
         productsCount = g.Count()          // O gruptaki eleman sayısını al
     })
     .ToList();
                        ViewBag.ProductsCountByCategory = result;
                        //ViewBag.Products = products;
                    }


                    return View(categories);
                }

                return View("CategoryListErrorView");
            }
            catch (SocketException socketException)
            {
                return View("CategoryListErrorView");
            }
            catch (HttpRequestException httpRequestException)
            {
                return View("CategoryListErrorView");
            }


        }

        [HttpGet]
        public IActionResult CreateCategory()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto createCategoryDto)
        {

            if (!ModelState.IsValid)
            {
                return View(createCategoryDto);
            }
            try
            {
                var client = _httpClientFactory.CreateClient();
                var jsonContent = JsonSerializer.Serialize(createCategoryDto);
                var content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");
                var responseMessage = await client.PostAsync("https://localhost:7085/api/Categories", content);
                if (responseMessage.IsSuccessStatusCode)
                {
                    return RedirectToAction("CategoryList");
                }
                return View("CategoryListErrorView");
            }
            catch (SocketException socketException)
            {
                return View("CategoryListErrorView");
            }
            catch (HttpRequestException httpRequestException)
            {
                return View("CategoryListErrorView");
            }

        }


        public async Task<IActionResult> DeleteCategory(int id)
        {

            Console.WriteLine($"--------------------------------------------------------------Deleting category with ID: {id}");
            try
            {
                var client = _httpClientFactory.CreateClient();
                //await client.DeleteAsync("https://localhost:7085/api/Categories?id=" + id);
                var responseMessage = await client.DeleteAsync($"https://localhost:7085/api/Categories?id={id}");
                if (responseMessage.IsSuccessStatusCode)
                {
                    return RedirectToAction("CategoryList");
                }
                return View("CategoryListErrorView");
            }
            catch (SocketException socketException)
            {
                return View("CategoryListErrorView");
            }
            catch (HttpRequestException httpRequestException)
            {
                return View("CategoryListErrorView");
            }


        }

        [HttpGet]
        public async Task<IActionResult> UpdateCategory(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var responseMessage = await client.GetAsync($"https://localhost:7085/api/Categories/GetCategoryByID?id={id}");
                if (responseMessage.IsSuccessStatusCode)
                {
                    var jsonData = await responseMessage.Content.ReadAsStringAsync();
                    JsonSerializerOptions options = new JsonSerializerOptions()
                    {
                        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                        PropertyNameCaseInsensitive = true
                    };
                    var category = JsonSerializer.Deserialize<GetCategoryByIDDto>(jsonData, options);
                    return View(category);
                }
                return View("CategoryListErrorView");
            }
            catch (SocketException socketException)
            {
                return View("CategoryListErrorView");
            }
            catch (HttpRequestException httpRequestException)
            {
                return View("CategoryListErrorView");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryDto updateCategoryDto)
        {
            if (!ModelState.IsValid)
            {
                var getCategoryByIdDto = new GetCategoryByIDDto
                {
                    CategoryId = updateCategoryDto.CategoryId,
                    CategoryName = updateCategoryDto.CategoryName
                    // Map other properties if needed
                };
                return View(getCategoryByIdDto);
                //return View(updateCategoryDto);
            }
            try
            {
                var client = _httpClientFactory.CreateClient();
                var jsonContent = JsonSerializer.Serialize(updateCategoryDto);
                var content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");
                var responseMessage = await client.PutAsync("https://localhost:7085/api/Categories", content);
                if (responseMessage.IsSuccessStatusCode)
                {
                    return RedirectToAction("CategoryList");
                }
                return View("CategoryListErrorView");
            }
            catch (SocketException socketException)
            {
                return View("CategoryListErrorView");
            }
            catch (HttpRequestException httpRequestException)
            {
                return View("CategoryListErrorView");
            }


        }
    }
}
