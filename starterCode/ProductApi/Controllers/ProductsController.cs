using Microsoft.AspNetCore.Mvc;
using ProductApi.Models;

namespace ProductApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Kahvikuppi", Price = 12.99m, Description = "Keraaminen kahvikuppi" },
        new Product { Id = 2, Name = "Teepannu", Price = 24.50m, Description = "Ruostumaton teräs" },
        new Product { Id = 3, Name = "Vesipullo", Price = 8.99m }
    };

    private static int _nextId = 4;

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_products);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);

        if (product == null)
            return NotFound();

        return Ok(product);
    }

    [HttpPost]
    public IActionResult Create(Product product)
    {
        product.Id = _nextId++;
        _products.Add(product);

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Product product)
    {
        var existing = _products.FirstOrDefault(p => p.Id == id);

        if (existing == null)
            return NotFound();

        existing.Name = product.Name;
        existing.Price = product.Price;
        existing.Description = product.Description;

        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);

        if (product == null)
            return NotFound();

        _products.Remove(product);

        return NoContent();
    }

    [HttpGet("search")]
    public IActionResult SearchProduct([FromQuery] string name)
    {
        var results = _products.Where(x => x.Name.Contains(name));

        return Ok(results);
    }
}
