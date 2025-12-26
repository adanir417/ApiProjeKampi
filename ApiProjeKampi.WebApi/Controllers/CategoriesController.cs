using ApiProjeKampi.WebApi.Context;
using ApiProjeKampi.WebApi.Dtos.CategoryDtos;
using ApiProjeKampi.WebApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ApiContext _context;

        public CategoriesController(ApiContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult CategoryList()
        {
            var values = _context.Categories.ToList();
            return Ok(values);
        }

        [HttpPost]
        public IActionResult CreateCategory(CreateCategoryDto createCategoryDto)
        {
            if (string.IsNullOrEmpty(createCategoryDto.CategoryName))
            {
                return BadRequest("Kategori adı boş olamaz.");
            }
            var category = new Category
            {
                CategoryName = createCategoryDto.CategoryName
            };

            _context.Categories.Add(category);
            _context.SaveChanges();
            return Ok("Kategori ekleme islemi basarili");
        }

        [HttpDelete]
        public IActionResult DeleteCategory(int id)
        {
            var value = _context.Categories.Find(id);
            if (value != null)
            {
                _context.Categories.Remove(value);
                _context.SaveChanges();
                return Ok("Kategori silme islemi basarili");
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet("GetCategoryByID")]
        public IActionResult GetCategoryByID(int id)
        {
            var value = _context.Categories.Find(id);
            return Ok(value);
        }



        [HttpPut]
        public IActionResult UpdateCategory(UpdateCategoryDto updateCategoryDto)
        {
            if (string.IsNullOrEmpty(updateCategoryDto.CategoryName) || updateCategoryDto.CategoryId <= 0)
            {
                return BadRequest("Kategori adı boş olamaz veya geçersiz kategori ID'si.");
            }
            var category = _context.Categories.Find(updateCategoryDto.CategoryId);
            if (category == null)
            {
                return NotFound("Kategori bulunamadı.");
            }

            category.CategoryId = updateCategoryDto.CategoryId;
            category.CategoryName = updateCategoryDto.CategoryName;

            _context.Categories.Update(category);
            _context.SaveChanges();
            return Ok("Kategori güncelleme islemi basarili");
        }






    }
}
