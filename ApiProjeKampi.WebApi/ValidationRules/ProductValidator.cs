using ApiProjeKampi.WebApi.Entities;
using FluentValidation;

namespace ApiProjeKampi.WebApi.ValidationRules
{
    public class ProductValidator:AbstractValidator<Product>
    {
        public ProductValidator()
        {
            RuleFor(x => x.ProductName).NotEmpty().WithMessage("Product name cannot be empty");
            RuleFor(x => x.ProductName).MinimumLength(2).WithMessage("Product name needs at least two(2) characters ");
            RuleFor(x => x.ProductName).MaximumLength(60).WithMessage("Product name cannot exceeds 60 characters");

            decimal price = 1000;
            RuleFor(x => x.Price).GreaterThan(0).WithMessage("Product Price cannot below zero(0)").LessThan(price).WithMessage($"Product Price cannot exceeds {price}").NotEmpty().WithMessage("Product name cannot be empty");

        }
    }
}
