using Microsoft.AspNetCore.Mvc;
using KhoaCNTT.Models.DTO;
using System;
using System.IO;

namespace KhoaCNTT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TinTucController : ControllerBase
    {
        [HttpPost("upload")]
        public IActionResult UploadImage([FromForm] TinTucUploadDto model)
        {
            if (model.Anh == null || model.Anh.Length == 0)
                return BadRequest("Vui lòng chọn ảnh");

            // Tạo thư mục Uploads nếu chưa có
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            // Tạo tên file mới không trùng
            var fileName = Guid.NewGuid() + Path.GetExtension(model.Anh.FileName);
            var filePath = Path.Combine(uploadPath, fileName);

            // Lưu file vào thư mục
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                model.Anh.CopyTo(stream);
            }

            return Ok(new
            {
                message = "Upload thành công",
                file = fileName,
                url = $"{Request.Scheme}://{Request.Host}/Uploads/{fileName}"
            });
        }
    }
}
