using Microsoft.AspNetCore.Http;

namespace KhoaCNTT.Models.DTO
{
    public class TinTucUploadDto
    {
        public string TieuDe { get; set; }
        public string NoiDung { get; set; }

        // Đây là file upload
        public IFormFile Anh { get; set; }
    }
}
