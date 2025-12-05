using KhoaCNTT.Data;
using KhoaCNTT.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhoaCNTT_API.Controllers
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

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.LichThis.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _context.LichThis.FindAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create(LichThi model)
        {
            _context.LichThis.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, LichThi model)
        {
            model.Id = id;
            _context.LichThis.Update(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.LichThis.FindAsync(id);
            if (item == null) return NotFound();

            _context.LichThis.Remove(item);
            await _context.SaveChangesAsync();
            return Ok("Deleted");
        }
    }
}
