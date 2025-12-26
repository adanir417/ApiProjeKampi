using ApiProjeKampi.WebApi.Context;
using ApiProjeKampi.WebApi.Dtos.ProductDtos;
using ApiProjeKampi.WebApi.Entities;
using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiProjeKampi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IValidator<Product> _validator;
        private readonly ApiContext _context;
        private readonly IMapper _mapper;

        public ProductsController(IValidator<Product> validator, ApiContext context, IMapper mapper)
        {
            _validator = validator;
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetProductList()
        {
            var values = _context.Products.ToList();
            return Ok(values);
        }

        [HttpPost]
        public IActionResult CreateProduct(Product product)
        {
            ValidationResult validationResult = _validator.Validate(product);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));
            }
            else
            {
                _context.Products.Add(product);
                _context.SaveChanges();
                return Ok("Product added successfully");
            }
        }


        [HttpPut]
        public IActionResult UpdateProduct(Product product)
        {
            var validatorResult = _validator.Validate(product);
            if (!validatorResult.IsValid)
            {
                return BadRequest(validatorResult.Errors.Select(x => x.ErrorMessage));
            }
            else
            {
                _context.Products.Update(product);
                _context.SaveChanges();
                return Ok("Product updated successfully");
            }
        }

        [HttpDelete]
        public IActionResult DeleteProduct(int id)
        {
            var value = _context.Products.Find(id);
            _context.Products.Remove(value);
            _context.SaveChanges();
            return Ok("Product deleted successfully");
        }

        [HttpGet("GetProduct")]
        public IActionResult GetProduct(int id)
        {
            var value = _context.Products.Find(id);
            return Ok(value);
        }

        [HttpGet("GetProductsWithCategories")]
        public IActionResult GetProductsWithCategories()
        {
            //var values = _context.Products.Include(x => x.Category).Select(x => new
            //{
            //    x.ProductId,
            //    x.ProductName,
            //    x.ProductDescription,
            //    x.ImageUrl,
            //    x.Price,
            //    x.CategoryId,
            //    x.Category.CategoryName
            //}).ToList();

            var values = _mapper.Map<List<ResultProductDto>>(_context.Products.Include(x => x.Category).ToList());

            return Ok(values);
        }


        [HttpPost("CreateProductWithCategoryId")]
        public IActionResult CreateProductWithCategoryId(CreateProductDto createProductDto)
        {
            var value = _mapper.Map<Product>(createProductDto);
            _context.Products.Add(value);
            _context.SaveChanges();
            return Ok("Product added with categoryId");
        }


        [HttpPut("UpdateProductWithCategoryId")]
        public IActionResult UpdateProductWithCategoryId(UpdateProductWithCategoryIdDto updateProductWithCategoryIdDto)
        {
            var product = _mapper.Map<Product>(updateProductWithCategoryIdDto);
            var validatorResult = _validator.Validate(product);
            if (!validatorResult.IsValid)
            {
                return BadRequest(validatorResult.Errors.Select(x => x.ErrorMessage));
            }
            else
            {
                _context.Products.Update(product);
                _context.SaveChanges();
                return Ok("Product updated successfully");
            }
        }

        [HttpGet("GetProductWithCategory")]
        public IActionResult GetProductWithCategory(int id) {
            var product = _mapper.Map<GetProductByID>(_context.Products.Include(x => x.Category).ToList().FirstOrDefault(x => x.ProductId == id));
            if (product == null)
            {
                return NotFound("Product Not Found");
            }
            else
            {
                return Ok(product);
            }
        }
    }
}
