using Microsoft.AspNetCore.Mvc;
using ShopApi.Dtos;
using ShopApi.Interfaces;

namespace ShopApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        try
        {
            var all = _productService.GetAllProducts();
            if (all.Any())
            {
                return Ok(all);
            }
            else
            {
                return NotFound();
            }
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        try
        {
            var specificProduct = _productService.GetProductById(id);
            if (specificProduct == null)
            {
                return NotFound();
            }
            return Ok(specificProduct);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteProduct(int id)
    {
        try
        {
            var product = _productService.GetProductById(id);
            if (product == null)
            {
                return NotFound("no profuct found");
            }

            _productService.DeleteProduct(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpPost]
    public IActionResult AddNewProduct(ProductDto req)
    {
        try
        {
            _productService.AddProduct(req);
            return StatusCode(201, "Product_Added_On_Success");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpPut("{id}")]
    public IActionResult UpdateProduct(int id, ProductDto req)
    {
        try
        {
            var product = _productService.GetProductById(id);
            if (product == null)
            {
                return NotFound("no profuct found");
            }
            _productService.UpdateProduct(id, req);
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}
