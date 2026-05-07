using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockMateAPI.DTOs;
using StockMateAPI.Services;

namespace StockMateAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SuppliersController : ControllerBase
    {
        private readonly ISupplierService _suppliers;
        public SuppliersController(ISupplierService suppliers) => _suppliers = suppliers;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _suppliers.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var s = await _suppliers.GetByIdAsync(id);
            return s == null ? NotFound() : Ok(s);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateSupplierRequest request)
        {
            var s = await _suppliers.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = s.Id }, s);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateSupplierRequest request)
        {
            var s = await _suppliers.UpdateAsync(id, request);
            return s == null ? NotFound() : Ok(s);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _suppliers.DeleteAsync(id) ? NoContent() : NotFound();
        }
    }
}
