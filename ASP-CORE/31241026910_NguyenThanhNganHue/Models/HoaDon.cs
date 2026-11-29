
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _31241026910_NguyenThanhNganHue.Models
{
    public class HoaDon
    {
        [Key]
        public int MaHoaDon { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTien { get; set; }

        public DateTime NgayLap { get; set; }

        public int? MaKhachHang { get; set; }

        public ICollection<ChiTietHoaDon> ChiTietHoaDons
            { get; set; } = new List<ChiTietHoaDon>();
    }
}
