using ApiProjeKampi.WebApi.Context;
using ApiProjeKampi.WebApi.Dtos.GroupReservationDtos;
using ApiProjeKampi.WebApi.Entities;
using ApiProjeKampi.WebApi.Mapping;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GroupReservationsController : ControllerBase
    {
        private readonly ApiContext _context;
        private readonly IMapper _mapper;

        public GroupReservationsController(ApiContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetGroupReservations()
        {
            var groupReservations = _context.GroupReservations.ToList();
            return Ok(groupReservations);
        }

        [HttpPost]
        public IActionResult CreateGroupReservation([FromBody] CreateGroupReservationDto createGroupReservationDto)
        {
            if (createGroupReservationDto == null)
            {
                return BadRequest("Group reservation data is null.");
            }
            var groupReservation = _mapper.Map<GroupReservation>(createGroupReservationDto);
            _context.GroupReservations.Add(groupReservation);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetGroupReservations), groupReservation);
        }

        [HttpPut]
        public IActionResult UpdateGroupReservation([FromBody] UpdateGroupReservationDto updateGroupReservationDto)
        {
            if (updateGroupReservationDto == null || updateGroupReservationDto.GroupReservationId == 0)
            {
                return BadRequest("Invalid group reservation data.");
            }
            var existingReservation = _context.GroupReservations.Find(updateGroupReservationDto.GroupReservationId);
            if (existingReservation == null)
            {
                return NotFound("Group reservation not found.");
            }

            existingReservation = _mapper.Map<GroupReservation>(updateGroupReservationDto);
            _context.GroupReservations.Update(existingReservation);
            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteGroupReservation(int id)
        {
            var groupReservation = _context.GroupReservations.Find(id);
            if (groupReservation == null)
            {
                return NotFound("Group reservation not found.");
            }
            _context.GroupReservations.Remove(groupReservation);
            _context.SaveChanges();
            return NoContent();
        }

        [HttpGet("GetByIdGroupReservation/{id}")]
        public IActionResult GetByIdGroupReservation(int id)
        {
            var groupReservation = _context.GroupReservations.Find(id);
            if (groupReservation == null)
            {
                return NotFound("Group reservation not found.");
            }
            return Ok(groupReservation);
        }
    }
}
