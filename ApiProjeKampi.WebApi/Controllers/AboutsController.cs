using ApiProjeKampi.WebApi.Context;
using ApiProjeKampi.WebApi.Dtos.AboutDtos;
using ApiProjeKampi.WebApi.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AboutsController : ControllerBase
    {
        private readonly ApiContext _context;
        private readonly IMapper _mapper;     

        public AboutsController(ApiContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult AboutList()
        {
            var aboutList = _context.Abouts.ToList();
            var returnedAboutList = _mapper.Map<List<ResultAboutDto>>(aboutList);
            return Ok(aboutList);
        }

        [HttpPost]
        public IActionResult CreateAbout(CreateAboutDto createAboutDto) {
            var about = _mapper.Map<About>(createAboutDto);
            _context.Abouts.Add(about);
            _context.SaveChanges();
            return Ok("Hakkımızda başarı ile oluşturuldu");
        }

        [HttpPut]
        public IActionResult UpdateAbout(UpdateAboutDto updateAboutDto)
        {
            var about = _mapper.Map<About>(updateAboutDto);
            _context.Abouts.Update(about);
            _context.SaveChanges();
            return Ok("Hakkımızda başarı ile güncellendi");

        }

        [HttpDelete]
        public IActionResult Delete(int id) { 
           var about = _context.Abouts.Find(id);
            if (about == null)
            {
                return NotFound("Hakkımızda bulunamadı");
            }
            _context.Abouts.Remove(about);
            _context.SaveChanges();
            return Ok("Hakkımızda silindi");


        }

        [HttpGet("GetAboutByID")]
        public IActionResult GetAboutByID(int id)
        {
            var about = _context.Abouts.Find(id);           
            if (about == null)
            {
                return NotFound("Hakkımızda bulunamadı");
            }            
            return Ok(about);

        }
    }
}
