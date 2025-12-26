using ApiProjeKampi.WebApi.Context;
using ApiProjeKampi.WebApi.Dtos.ReservationDtos;
using ApiProjeKampi.WebApi.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationsController : ControllerBase
    {
        private readonly ApiContext _context;
        private readonly IMapper _mapper;

        public ReservationsController(ApiContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetReservationList() { 
           var reservationValues = _context.Reservations.ToList();
            if (reservationValues != null)
            {
                return Ok(reservationValues);
            }
            else {
                return NotFound("Reservation is not found");                
            }
        }

        [HttpPost]
        public IActionResult CreateReservation(CreateReservationDto createReservationDto)
        {
            var value = _mapper.Map<Reservation>(createReservationDto);
            _context.Reservations.Add(value);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetReservation), new { id = value.ReservationId } ,value);
        
        }

        [HttpPut]
        public IActionResult UpdateReservation(UpdateReservationDto updateReservationDto) {
            var value = _mapper.Map<Reservation>(updateReservationDto);
            _context.Reservations.Update(value);
            _context.SaveChanges();
            return Ok("Reservation Updated");
        }

        [HttpDelete]
        public IActionResult DeleteReservation(int id) {
            var value = _context.Reservations.FirstOrDefault(x => x.ReservationId == id);
            if (value == null)
            {
                return NotFound("Reservation is not found");
            }
            _context.Reservations.Remove(value);
            _context.SaveChanges();
            return Ok("Reservation Deleted");
        }

        [HttpGet("GetReservation")]
        public IActionResult GetReservation(int id) {
            var reservationValue = _context.Reservations.FirstOrDefault(x => x.ReservationId == id);
            if (reservationValue != null)
            {
                return Ok(reservationValue);
            }
            else
            {
                return NotFound("Reservation is not found");
            }
        }

        //[HttpGet("reservations/count")]
        [HttpGet("count")]
        public IActionResult GetTotalReservationCount()
        {
            var count = _context.Reservations.Count();
            return Ok(count);
        }

        //[HttpGet("reservations/customer")]
        [HttpGet("customer")]
        public IActionResult GetTotalCustomerCount()
        {
            var value = _context.Reservations.Sum(x => x.CountOfPeople);
            return Ok(value);
        }

        //[HttpGet("reservations/pending")]
        [HttpGet("pending")]
        public IActionResult GetPendingReservation()
        {
            var count = _context.Reservations.Where(x => x.ReservationStatus == "Onay Bekliyor").Count();
            return Ok(count);
        }

        //[HttpGet("reservations/approved")]
        [HttpGet("approved")]
        public IActionResult GetApprovedReservation()
        {
            var count = _context.Reservations.Where(x => x.ReservationStatus == "Onaylandı").Count();
            return Ok(count);
        }



    }
}
