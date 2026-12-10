using ShopApi.Dtos;

namespace ShopApi.Interfaces;

public interface IProductService
{
    void AddProduct(ProductDto product);
    List<ProductDto> GetAllProducts();
    ProductDto? GetProductById(int id);
    void UpdateProduct(int id, ProductDto product);
    void DeleteProduct(int id);
}
