using Commerce.Application.DTOs;
using Commerce.Application.Interfaces;
using Commerce.Domain.Entities;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Commerce.API.Controllers;

[ApiController]
[Route("api/products")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;
    private IValidator<ProductDto> _validator;

    public ProductsController(IProductService service, IValidator<ProductDto> validator)
    {
        _service = service;
        _validator = validator;
    }

    [Authorize(Roles = "Admin,User")]
    [HttpGet]
    public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10)
    {
        pageSize = (int)Math.Min(pageSize, 100);
        PagedResult<Product> result = await _service.GetAllAsync(page, pageSize);

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(ProductDto productDto)
    {
        await _validator.ValidateAndThrowAsync(productDto);

        var product = new Product
        {
            Name = productDto.Name,
            Description = productDto.Description,
            Price = productDto.Price,
            Category = productDto.Category,
            StockQuantity = productDto.StockQuantity
        };

        await _service.CreateAsync(product);
        return Created("", product);
    }



    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        Product? product = await _service.GetByIdAsync(id);

        if (product == null)
            throw new KeyNotFoundException("Product not found");

        return Ok(product);
    }



    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, ProductDto dto)
    {
        ValidationResult validationResult = await _validator.ValidateAsync(dto);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Category = dto.Category,
            StockQuantity = dto.StockQuantity
        };

        Product? updated = await _service.UpdateAsync(id, product);

        if (updated == null)
            throw new KeyNotFoundException("Product not found");

        return Ok(updated);
    }


    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            throw new KeyNotFoundException("Product not found");

        return NoContent();
    }


}
