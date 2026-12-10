using ShopApi.Dtos;

namespace ShopApi.Interfaces;

public interface IShopService
{
    void AddShop(ShopDto shop);
    List<ShopDto> GetAllShops();
    ShopDto? GetShopById(int id);
    void UpdateShop(int id, ShopDto shop);
    void DeleteShop(int id);
}
