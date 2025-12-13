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
        public async Task<IActionResult> Create([FromBody] LichThi model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.LichThis.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        // UPDATE - User & Admin (the attribute left as you had it)
        [HttpPut("{id}")]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] LichThi model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Nếu client gửi Id trong body khác route id -> trả 400
            if (model.Id != 0 && model.Id != id)
            {
                return BadRequest("Id trong body không khớp với id trong route.");
            }

            var item = await _context.LichThis.FindAsync(id);
            if (item == null) return NotFound("Không tìm thấy lịch thi");

            // Gán từng trường mutable (KHÔNG gán item.Id)
            item.MonThi = model.MonThi;
            item.NgayThi = model.NgayThi;
            item.Lop = model.Lop;
            item.PhongThi = model.PhongThi;
            // nếu còn trường khác thì thêm ở đây (VD: item.GioThi = model.GioThi;)

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // kiểm tra xem entity có còn không
                if (!await _context.LichThis.AnyAsync(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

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
