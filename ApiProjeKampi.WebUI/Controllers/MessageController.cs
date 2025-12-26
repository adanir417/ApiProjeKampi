using ApiProjeKampi.WebUI.Dtos.MessageDtos;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ApiProjeKampi.WebUI.Controllers
{
    public class MessageController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private JsonSerializerOptions _jsonSerializerOptions;

        public MessageController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            _jsonSerializerOptions = new JsonSerializerOptions()
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                PropertyNameCaseInsensitive = true,
            };
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseClient = await client.GetAsync("https://localhost:7085/api/Messages");
            if (responseClient.IsSuccessStatusCode)
            {

                var value = await responseClient.Content.ReadFromJsonAsync<List<ResultMessageDto>>();
                return View(value);
            }
            else
            {
                return View();
            }
        }

        [HttpGet]
        public IActionResult CreateMessage()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateMessage(CreateMessageDto createMessageDto)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.PostAsJsonAsync<CreateMessageDto>("https://localhost:7085/api/Messages", createMessageDto);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }

            }
            return View(createMessageDto);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateMessage(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"https://localhost:7085/api/Messages/GetMessage?id={id}");
            if (response.IsSuccessStatusCode)
            {
                var value = await response.Content.ReadFromJsonAsync<UpdateMessageDto>();
                return View(value);

            }
            else
            {
                return RedirectToAction("Index");
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateMessage(UpdateMessageDto updateMessageDto)
        {

            var client = _httpClientFactory.CreateClient();
            var response = await client.PutAsJsonAsync<UpdateMessageDto>("https://localhost:7085/api/Messages", updateMessageDto);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            else
            {
                return View(updateMessageDto);
            }
        }

        public async Task<IActionResult> DeleteMessage(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"https://localhost:7085/api/Messages?id={id}");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DetailMessage(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"https://localhost:7085/api/Messages/GetMessage?id={id}");
            if (response.IsSuccessStatusCode)
            {
                var value = await response.Content.ReadFromJsonAsync<GetMessageByIDDto>(_jsonSerializerOptions);
                return View(value);

            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetMessageFromPage(CreateMessageDto createMessageDto)
        {
            bool isMessageClear = false;

            try
            {
                var clientDetoxify = _httpClientFactory.CreateClient();
                // client 3 dakika bekleyecek
                clientDetoxify.Timeout = TimeSpan.FromSeconds(180);
                var message = createMessageDto.MessageDetails;
                //var jsonMessageData = JsonSerializer.Serialize(message);
                //var content = new StringContent(jsonMessageData,Encoding.UTF8,MediaTypeNames.Application.Json);
                var responseDetoxify = await clientDetoxify.GetAsync($"http://127.0.0.1:8000/detoxify?text={message}");
                if (responseDetoxify.IsSuccessStatusCode)
                {
                    var jsonDetoxifyData = await responseDetoxify.Content.ReadAsStringAsync();
                    var resultDetoxify = JsonSerializer.Deserialize<DetoxifyResponseDto>(jsonDetoxifyData, _jsonSerializerOptions);
                    //var convertedValue = Convert.ToDecimal(resultDetoxify.ToxicityScore[0]);
                    var convertedValue = resultDetoxify.ToxicityScore[0];
                    if (convertedValue < 0.01m)
                    {
                        isMessageClear = true;
                    }

                }
                if (isMessageClear)
                {
                    var client = _httpClientFactory.CreateClient();
                    var jsonData = JsonSerializer.Serialize(createMessageDto);
                    var content = new StringContent(jsonData, Encoding.UTF8, MediaTypeNames.Application.Json);
                    var response = client.PostAsync("https://localhost:7085/api/Messages", content);
                }

            }
            catch (Exception ex)
            {
                //hatalar hatalar
            }





            return RedirectToAction("Index", "Default");

        }

        [HttpPost]
        public async Task<IActionResult> GetMessageFromPageWithoutDetoxify(CreateMessageDto createMessageDto)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonSerializer.Serialize(createMessageDto);
                var content = new StringContent(jsonData, Encoding.UTF8, MediaTypeNames.Application.Json);
                var response = client.PostAsync("https://localhost:7085/api/Messages", content);
            }
            catch (Exception ex)
            {
                //hatalar hatalar
            }

            return RedirectToAction("Index", "Default");

        }


    }

    public class DetoxifyResponseDto
    {
        public string Text { get; set; }
        public List<decimal> ToxicityScore { get; set; }
    }
}
