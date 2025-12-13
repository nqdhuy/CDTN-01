using KhoaCNTT.Data;
using KhoaCNTT.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhoaCNTT_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LichHocController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LichHocController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ======================
        // GET: api/LichHoc
        // ======================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.LichHocs.ToListAsync();
            return Ok(data);
        }

        // ======================
        // GET: api/LichHoc/5
        // ======================
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _context.LichHocs.FindAsync(id);
            if (item == null) return NotFound();

            return Ok(item);
        }

        // ======================
        // POST: api/LichHoc
        // ======================
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LichHoc model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.LichHocs.Add(model);
            await _context.SaveChangesAsync();

            return Ok(model);
        }

        // ======================
        // PUT: api/LichHoc/5
        // ======================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] LichHoc model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Nếu client gửi model.Id khác id trong route -> phản hồi BadRequest
            if (model.Id != 0 && model.Id != id)
            {
                return BadRequest("Id trong body không khớp với id trong route.");
            }

            var item = await _context.LichHocs.FindAsync(id);
            if (item == null) return NotFound("Không tìm thấy lịch học");

            // GÁN TỪNG TRƯỜNG (KHÔNG GÁN Id) ↓↓↓ 
            item.MonHoc = model.MonHoc;
            item.Lop = model.Lop;
            item.ThoiGian = model.ThoiGian;
            item.GiangVien = model.GiangVien;
            item.PhongHoc = model.PhongHoc;
            // **LƯU Ý: không gán item.Id = model.Id;**

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // kiểm tra lại xem entity có còn không
                if (!await _context.LichHocs.AnyAsync(e => e.Id == id))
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

        // ======================
        // DELETE: api/LichHoc/5
        // ======================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.LichHocs.FindAsync(id);
            if (item == null) return NotFound();

            _context.LichHocs.Remove(item);
            await _context.SaveChangesAsync();

            return Ok("Deleted");
        }
    }
}
