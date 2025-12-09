using KhoaCNTT.Data;
using KhoaCNTT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhoaCNTT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LichThiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LichThiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL - User & Admin
        [HttpGet]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> GetAll()
        {
            var items = await _context.LichThis.ToListAsync();
            return Ok(items);
        }

        // GET /id - User & Admin
        [HttpGet("{id}")]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _context.LichThis.FindAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        // CREATE - Admin only
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(LichThi model)
        {
            _context.LichThis.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        // UPDATE - Admin only
        [HttpPut("{id}")]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Update(int id, LichThi model)
        {
            var item = await _context.LichThis.FindAsync(id);
            if (item == null) return NotFound();

            item.MonThi = model.MonThi;
            item.Id = model.Id;
            item.NgayThi = model.NgayThi;
            item.Lop = model.Lop;
            item.PhongThi = model.PhongThi;

            await _context.SaveChangesAsync();
            return Ok(item);
        }

        // DELETE - Admin only
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.LichThis.FindAsync(id);
            if (item == null) return NotFound();

            _context.LichThis.Remove(item);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Deleted" });
        }
    }
}
