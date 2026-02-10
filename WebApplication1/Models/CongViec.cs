using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class CongViec
    {
        [Key]
        [Required(ErrorMessage = "Mã công việc là bắt buộc")]
        [Range(1, 9999, ErrorMessage = "Mã công việc phải là số dương")]
        [Display(Name = "Mã công việc")]
        public int MaCongViec { get; set; }   // Mã công việc (ID)

        [Required(ErrorMessage = "Tên công việc là bắt buộc")]
        [StringLength(50, ErrorMessage = "Tên công việc không được vượt quá 50 ký tự")]
        public string TenCongViec { get; set; }   // Tên công việc

        public bool TrangThaiHoanThanh { get; set; }
    }
}
