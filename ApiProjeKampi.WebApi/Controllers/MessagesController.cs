using ApiProjeKampi.WebApi.Context;
using ApiProjeKampi.WebApi.Dtos.MessageDtos;
using ApiProjeKampi.WebApi.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ApiContext _context;

        public MessagesController(ApiContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult MessageList()
        {
            var values = _context.Messages.ToList();
            return Ok(_mapper.Map<List<ResultMessageDto>>(values));
        }

        [HttpGet("GetMessage")]
        public IActionResult GetMessage(int id)
        {
            var value = _context.Messages.Find(id);
            return Ok(_mapper.Map<ResultMessageDto>(value));
        }

        [HttpPost]
        public IActionResult CreateMessage(CreateMessageDto createMessageDto)
        {
            _context.Messages.Add(_mapper.Map<Message>(createMessageDto));
            _context.SaveChanges();
            return Ok("Ekleme islemi basarili");
        }

        [HttpPut]
        public IActionResult UpdateMessage(UpdateMessageDto updateMessageDto)
        {
            _context.Messages.Update(_mapper.Map<Message>(updateMessageDto));
            _context.SaveChanges();
            return Ok("Guncelleme islemi basarili");

        }

        [HttpDelete]
        public IActionResult DeleteMessage(int id)
        {
            _context.Messages.Remove(_context.Messages.Find(id));
            _context.SaveChanges();
            return Ok("Silme islemi basarili");
        }


        [HttpGet("MessageListByIsReadFalse")]
        public IActionResult MessageListByIsReadFalse() { 
            var result = _context.Messages.Where(x => x.IsRead == false).ToList();
            if (result.Count == 0)
            {
                return NotFound("Okunmamis mesaj bulunamadi");
            }
            return Ok(result);
        }
    }
}
