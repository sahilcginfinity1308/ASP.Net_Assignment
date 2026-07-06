using Sahil.Catalog.Api.Models;
using Sahil.Catalog.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
namespace Sahil.Catalog.Api.Controllers;
[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
   private readonly IProductRepository repository;
    public ProductsController(IProductRepository repository)
    {
        this.repository = repository;
    }
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetAll()
    {
        var products = await repository.GetAllAsync();
        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        var product = await repository.GetByIdAsync(id);
        if (product is null)
        {
            return NotFound();
        }
        return Ok(product);
    }

    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok("API is Healthy");
    }

    [HttpPost]
    public async Task<ActionResult<Product>> Create(CreateProductDto dto)
    {
        var product = await repository.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CreateProductDto dto)
    {
        var updated = await repository.UpdateAsync(id, dto);
        if (!updated)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await repository.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }
}