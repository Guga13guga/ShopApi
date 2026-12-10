using ShopApi.Database;
using ShopApi.Dtos;
using ShopApi.Interfaces;
using ShopApi.Models;

namespace ShopApi.Services;

public class ProductService : IProductService
{
    private readonly ShopDbContext _db;

    public ProductService(ShopDbContext db)
    {
        _db = db;
    }

    public void AddProduct(ProductDto product)
    {
        var existingProduct = _db.Products.FirstOrDefault(p => p.Name == product.Name);
        if (existingProduct != null)
        {
            throw new InvalidOperationException($"A product with the name '{product.Name}' already exists.");
        }

        var productModel = new ProductModel
        {
            Name = product.Name,
            Price = product.Price,
            Currency = product.Currency,
            InternalNote = "new product created"
        };

        _db.Products.Add(productModel);
        _db.SaveChanges();
    }

    public void DeleteProduct(int id)
    {
        var product = _db.Products.Find(id);
        if (product != null)
        {
            _db.Products.Remove(product);
            _db.SaveChanges();
        }
    }

    public List<ProductDto> GetAllProducts()
    {
        return _db.Products.Select(p => new ProductDto
        {
            Name = p.Name,
            Price = p.Price,
            Id = p.Id,
            Currency = p.Currency
        }).ToList();
    }

    public ProductDto? GetProductById(int id)
    {
        var sepecifyProduct = _db.Products.FirstOrDefault(p => p.Id == id);
        if (sepecifyProduct == null)
        {
            return null;
        }

        return new ProductDto
        {
            Name = sepecifyProduct.Name,
            Price = sepecifyProduct.Price,
            Id = sepecifyProduct.Id,
            Currency = sepecifyProduct.Currency
        };
    }

    public void UpdateProduct(int id, ProductDto product)
    {
       var existingProduct = _db.Products.FirstOrDefault(p => p.Id == id);
        if (existingProduct == null)
        {
            throw new InvalidOperationException($"No product found with ID '{id}'.");
        }

        existingProduct.Name = product.Name;
        existingProduct.Price = product.Price;
        existingProduct.Currency = product.Currency;
        _db.SaveChanges();
    }
}
