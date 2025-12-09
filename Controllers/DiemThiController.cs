using KhoaCNTT.Data;
using KhoaCNTT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhoaCNTT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiemThiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DiemThiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ADMIN xem toàn bộ điểm
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var items = await _context.DiemThis.ToListAsync();
            return Ok(items);
        }

        // USER xem điểm của chính họ
        [HttpGet("my")]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> MyScores()
        {
            // lấy MaSV từ username login  
            var maSV = User.Identity?.Name;

            if (maSV == null)
                return Unauthorized(new { message = "Không xác định được tài khoản" });

            var scores = await _context.DiemThis
                .Where(x => x.MaSV == maSV)
                .ToListAsync();

            return Ok(scores);
        }

        // GET points by id — Admin only
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _context.DiemThis.FindAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        // CREATE - Admin only
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(DiemThi model)
        {
            _context.DiemThis.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        // UPDATE - Admin only
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, DiemThi model)
        {
            var item = await _context.DiemThis.FindAsync(id);
            if (item == null) return NotFound();

            item.MaSV = model.MaSV;
            item.MonThi = model.MonThi;
            item.HoTen = model.HoTen;
            item.Diem = model.Diem;
            item.NgayThi = model.NgayThi;
            item.Id = id;

            await _context.SaveChangesAsync();
            return Ok(item);
        }

        // DELETE - Admin only
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.DiemThis.FindAsync(id);
            if (item == null) return NotFound();

            _context.DiemThis.Remove(item);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Deleted" });
        }
    }
}
