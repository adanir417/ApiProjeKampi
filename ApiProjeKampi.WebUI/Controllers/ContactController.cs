using ApiProjeKampi.WebUI.Dtos.ContactDtos;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ApiProjeKampi.WebUI.Controllers
{
    public class ContactController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private JsonSerializerOptions _jsonSerializerOptions;

        public ContactController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            _jsonSerializerOptions = new JsonSerializerOptions() {
             DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
             PropertyNameCaseInsensitive = true,             
            };
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseClient = await client.GetAsync("https://localhost:7085/api/Contacts");
            if (responseClient.IsSuccessStatusCode)
            {

                var value = await responseClient.Content.ReadFromJsonAsync<List<ResultContactDto>>();
                return View(value);
            }
            else { 
                return View();            
            }
        }

        [HttpGet]
        public IActionResult CreateContact() {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateContact(CreateContactDto createContactDto) {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.PostAsJsonAsync<CreateContactDto>("https://localhost:7085/api/Contacts", createContactDto);
                if (response.IsSuccessStatusCode) { 
                  return RedirectToAction("Index");
                }
            
            }
            return View(createContactDto);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateContact(int id) {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"https://localhost:7085/api/Contacts/GetContact?id={id}");
            if (response.IsSuccessStatusCode)
            {
                var value = await response.Content.ReadFromJsonAsync<UpdateContactDto>();
                return View(value);

            }
            else
            {
                return RedirectToAction("Index");
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateContact(UpdateContactDto updateContactDto) {

            var client = _httpClientFactory.CreateClient();
            var response = await client.PutAsJsonAsync<UpdateContactDto>("https://localhost:7085/api/Contacts", updateContactDto);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            else
            { 
             return View(updateContactDto);
            }
        }

        public async Task<IActionResult> DeleteContact(int id) {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"https://localhost:7085/api/Contacts?id={id}");
            return RedirectToAction("Index");
        }


        
    }
}
