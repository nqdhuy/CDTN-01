using Microsoft.AspNetCore.Mvc;
using KhoaCNTT.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using System;
using System.IO;

namespace KhoaCNTT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TinTucController : ControllerBase
    {
        [HttpPost("upload")]
        [Authorize(Roles = "Admin")]
        [DisableRequestSizeLimit]
        public IActionResult UploadImage([FromForm] TinTucUploadDto model)
        {
            if (model.Anh == null || model.Anh.Length == 0)
                return BadRequest("Vui lòng chọn ảnh");

            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");

            if (!Directory.Exists(uploadPath))
            {
                 Directory.CreateDirectory(uploadPath);
            }

            var fileName = Guid.NewGuid() + Path.GetExtension(model.Anh.FileName);
            var filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                model.Anh.CopyTo(stream);
            }

            return Ok(new
            {
                message = "Upload thành công",
                file = fileName,
                url = $"{Request.Scheme}://{Request.Host}/Uploads/CNTT"
            });
        }
    }
}
