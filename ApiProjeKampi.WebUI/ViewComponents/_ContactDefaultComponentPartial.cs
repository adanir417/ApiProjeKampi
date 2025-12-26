using ApiProjeKampi.WebUI.Dtos.ContactDtos;
using ApiProjeKampi.WebUI.Dtos.MessageDtos;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ApiProjeKampi.WebUI.ViewComponents
{
    public class _ContactDefaultComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _ContactDefaultComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync(CancellationToken cancellationToken)
        {
            var client = _httpClientFactory.CreateClient();
            //var response = await client.GetAsync("https://localhost:7085/api/Contacts", cancellationToken);
            //var responseClient = await response.Content.ReadFromJsonAsync<ResultContactDto>(new JsonSerializerOptions
            //{
            //    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            //    PropertyNameCaseInsensitive = true,
            //}, cancellationToken);
            var responseClient = await client.GetFromJsonAsync<List<ResultContactDto>>("https://localhost:7085/api/Contacts", new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                PropertyNameCaseInsensitive = true,
            }, cancellationToken);

            var result = new ContactPageViewModel() {
              ResultContact = responseClient,
              CreateMessage = new CreateMessageDto()
            };
            return View(result);
        }
    }
}
