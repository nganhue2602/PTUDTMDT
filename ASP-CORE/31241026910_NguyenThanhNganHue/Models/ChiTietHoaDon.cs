
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _31241026910_NguyenThanhNganHue.Models
{
    public class ChiTietHoaDon
    {
        [Key]
        public int MaChiTietHoaDon { get; set; }

        public int MaHoaDon { get; set; }

        [ForeignKey(nameof(MaHoaDon))]
        public HoaDon HoaDonObj { get; set; } = null!;

        public int MaMovie { get; set; }

        [ForeignKey(nameof(MaMovie))]
        public Movie MovieObj { get; set; } = null!;

        public int SoLuong { get; set; }
    }
}
