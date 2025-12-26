using ApiProjeKampi.WebApi.Context;
using ApiProjeKampi.WebApi.Dtos.ImageDtos;
using ApiProjeKampi.WebApi.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly ApiContext _context;
        private readonly IMapper _mapper;

        public ImagesController(ApiContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetImagesList() {
            var images = _context.Images.ToList();
            var values = _mapper.Map<List<ResultImageDto>>(images);
            return Ok(values);
        }

        [HttpPost]
        public IActionResult CreateImage(CreateImageDto createImageDto) {
            if (createImageDto != null)
            {
                var image = _mapper.Map<Image>(createImageDto);
                _context.Images.Add(image);
                _context.SaveChanges();
                return CreatedAtAction(nameof(GetImageByID),new { id = image.ImageId }, image );
            }
            else
            {
                return BadRequest();
            }
        }
        [HttpPut]
        public IActionResult UpdateImage(UpdateImageDto updateImageDto)
        {
            if (updateImageDto == null)
                return BadRequest();

            var image = _mapper.Map<Image>(updateImageDto);
            _context.Images.Update(image);
            _context.SaveChanges();
            return Ok(image);
        }

        [HttpDelete]
        public IActionResult DeleteImage(int id)
        {
            var value = _context.Images.Find(id);
            if (value == null)
            {
                return NotFound();
            }

            var imagePath = Path.Combine(Directory.GetCurrentDirectory(),value.ImageUrl);
            if (System.IO.File.Exists(imagePath))
            {
                System.IO.File.Delete(imagePath);
            }

            _context.Images.Remove(value);
            _context.SaveChanges();
            return NoContent(); // 204 No Content
        }

        [HttpGet("GetImageByID")]
        public IActionResult GetImageByID(int id) {

            var image = _context.Images.FirstOrDefault(x => x.ImageId == id);
            if (image != null)
            {
                var imageDto = _mapper.Map<GetByIDImageDto>(image);
                return Ok(imageDto);
            }
            else
            {
                return NotFound();
            }
        }
    }
}
