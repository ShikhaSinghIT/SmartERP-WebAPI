using SmartERP.Data;
using SmartERP.DTOs;
using SmartERP.Models;
using Microsoft.EntityFrameworkCore;

namespace SmartERP.Services
{
    public class ItemService : IItemService
    {
        private readonly AppDbContext _context;

        public ItemService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ItemDTO>> GetAllItems()
        {
            return await _context.Items
                .Select(x => new ItemDTO
                {
                    Id = x.Id,
                    Name = x.Name,
                    Category = x.Category,
                    Quantity = x.Quantity
                }).ToListAsync();
        }

        public async Task<ItemDTO> GetItem(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null) return null;

            return new ItemDTO
            {
                Id = item.Id,
                Name = item.Name,
                Category = item.Category,
                Quantity = item.Quantity
            };
        }

        public async Task<ItemDTO> AddItem(ItemDTO dto)
        {
            var item = new Item
            {
                Name = dto.Name,
                Category = dto.Category,
                Quantity = dto.Quantity
            };

            _context.Items.Add(item);
            await _context.SaveChangesAsync();

            dto.Id = item.Id;
            return dto;
        }

        public async Task<bool> DeleteItem(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null) return false;

            _context.Items.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}