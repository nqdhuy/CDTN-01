using System;

namespace KhoaCNTT.Models
{
    public class TinTuc
    {
        public int Id { get; set; }
        public string TieuDe { get; set; }
        public string NoiDung { get; set; }
        public string Anh { get; set; } // lưu tên file ảnh
        public DateTime NgayDang { get; set; }
    }
}
