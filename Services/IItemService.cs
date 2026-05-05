using SmartERP.DTOs;

namespace SmartERP.Services
{
    public interface IItemService
    {
        Task<IEnumerable<ItemDTO>> GetAllItems();
        Task<ItemDTO> GetItem(int id);
        Task<ItemDTO> AddItem(ItemDTO itemDto);
        Task<bool> DeleteItem(int id);
    }
}