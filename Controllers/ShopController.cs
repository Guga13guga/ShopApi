using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopApi.Dtos;
using ShopApi.Interfaces;
using ShopApi.Services;

namespace ShopApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ShopController : ControllerBase
{
    private readonly IShopService _shopService;

    public ShopController(IShopService shopService)
    {
        _shopService = shopService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        try
        {
            var all = _shopService.GetAllShops();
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
            var specificProduct = _shopService.GetShopById(id);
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
    public IActionResult Delete(int id)
    {
        try
        {
            var product = _shopService.GetShopById(id);
            if (product == null)
            {
                return NotFound("no profuct found");
            }

            _shopService.DeleteShop(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpPost]
    public IActionResult AddNewShop(ShopDto req)
    {
        try
        {
            _shopService.AddShop(req);
            return StatusCode(201, "Product_Added_On_Success");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpPut("{id}")]
    public IActionResult UpdateShop(int id, ShopDto req)
    {
        try
        {
            var product = _shopService.GetShopById(id);
            if (product == null)
            {
                return NotFound("no product found");
            }
            _shopService.UpdateShop(id, req);
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

}
