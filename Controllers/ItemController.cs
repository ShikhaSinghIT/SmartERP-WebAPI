using Microsoft.AspNetCore.Mvc;
using SmartERP.Services;
using SmartERP.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace SmartERP.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ItemController : ControllerBase
    {
        private readonly IItemService _service;

        public ItemController(IItemService service)
        {
            _service = service;
        }

        // GET: api/item
        [HttpGet]
        public async Task<IActionResult> GetItems()
        {
            var items = await _service.GetAllItems();
            return Ok(items);
        }

        // GET: api/item/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetItem(int id)
        {
            var item = await _service.GetItem(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        // POST: api/item
        [HttpPost]
        public async Task<IActionResult> CreateItem(ItemDTO dto)
        {
            var item = await _service.AddItem(dto);
            return Ok(item);
        }

        // DELETE: api/item/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var result = await _service.DeleteItem(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}