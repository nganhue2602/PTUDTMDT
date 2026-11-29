
using System;
using System.ComponentModel.DataAnnotations;

namespace _31241026910_NguyenThanhNganHue.Models
{
    public class ShippingDetail
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [Display(Name = "Họ và tên")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
        [Display(Name = "Địa chỉ giao hàng")]
        public string Address { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        [Phone]
        [Display(Name = "Số điện thoại")]
        public string Mobile { get; set; } = "";

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày giao hàng")]
        public DateTime DeliveryDate { get; set; } =
            DateTime.Today.AddDays(3);
    }
}
