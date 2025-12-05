using System;

namespace KhoaCNTT.Models
{
    public class DiemThi
    {
        public int Id { get; set; }

        public string MaSV { get; set; }
        public string HoTen { get; set; }

        public string MonThi { get; set; }
        public double Diem { get; set; }

        public DateTime NgayThi { get; set; }
    }
}
