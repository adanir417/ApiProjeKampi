using ApiProjeKampi.WebApi.Context;
using ApiProjeKampi.WebApi.Dtos.TestimonialDtos;
using ApiProjeKampi.WebApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestimonialController : ControllerBase
    {
        private readonly ApiContext _context;

        public TestimonialController(ApiContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult TestimonialList()
        {
            var values = _context.Testimonials.ToList();
            return Ok(values);
        }

        [HttpPost]
        public IActionResult CreateTestimonial(CreateTestimonialDto createTestimonialDto)
        {
            _context.Testimonials.Add(new Testimonial() {
            Title = createTestimonialDto.title,
                NameSurname = createTestimonialDto.nameSurname,
                Comment = createTestimonialDto.comment,
                ImageUrl = createTestimonialDto.imageUrl                
            });
            _context.SaveChanges();
            return Ok("Referans ekleme islemi basarili");
        }

        [HttpDelete]
        public IActionResult DeleteTestimonial(int id)
        {
            var value = _context.Testimonials.Find(id);
            if (value != null)
            {
                _context.Testimonials.Remove(value);
                _context.SaveChanges();
                return Ok("Referans silme islemi basarili");
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet("GetTestimonial")]
        public IActionResult GetTestimonial(int id)
        {
            var value = _context.Testimonials.Find(id);
            return Ok(value);
        }



        [HttpPut]
        public IActionResult UpdateTestimonial(Testimonial service)
        {
            _context.Testimonials.Update(service);
            _context.SaveChanges();
            return Ok("Referans güncelleme islemi basarili");
        }
    }
}
