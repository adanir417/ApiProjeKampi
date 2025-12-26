using ApiProjeKampi.WebApi.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatisticsController : ControllerBase
    {
        private readonly ApiContext _context;

        public StatisticsController(ApiContext context)
        {
            _context = context;
        }

        [HttpGet("ProductCount")]
        [Route("ProductCount")]
        public IActionResult ProductCount()
        {
            var count = _context.Products.Count();
            return Ok(count);
        }

        [HttpGet("ReservationCount")]
        [Route("ReservationCount")]
        public IActionResult ReservationCount()
        {
            var count = _context.Reservations.Count();
            return Ok(count);
        }

        [HttpGet("ChefCount")]
        [Route("ChefCount")]
        public IActionResult ChefCount()
        {
            var count = _context.Chefs.Count();
            return Ok(count);
        }

        [HttpGet("TotalGuestCount")]
        [Route("TotalGuestCount")]
        public IActionResult TotalGuestCount()
        {
            var count = _context.Reservations.Sum(x => x.CountOfPeople);
            return Ok(count);
        }


    }
}
