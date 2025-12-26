using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebUI.ViewComponents
{
    public class _ReservationDefaultComponentPartial:ViewComponent
    {
        private IHttpClientFactory _httpClientFactory;

        public _ReservationDefaultComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync() {            
            return View();
        }
    }
}
