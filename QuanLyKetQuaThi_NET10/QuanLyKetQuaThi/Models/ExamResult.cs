using System.ComponentModel.DataAnnotations;

namespace QuanLyKetQuaThi.Models;

public class ExamResult
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã sinh viên.")]
    [StringLength(30)]
    [Display(Name = "Mã sinh viên")]
    public string StudentCode { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [StringLength(150)]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = "";

    [StringLength(100)]
    [Display(Name = "Lớp")]
    public string? ClassName { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày thi")]
    public DateTime ExamDate { get; set; } = DateTime.Today;

    [Range(0, 10, ErrorMessage = "Điểm phải từ 0 đến 10.")]
    [Display(Name = "Điểm lý thuyết")]
    public decimal TheoryScore { get; set; }

    [Range(0, 10, ErrorMessage = "Điểm phải từ 0 đến 10.")]
    [Display(Name = "Điểm thực hành")]
    public decimal PracticeScore { get; set; }

    [Display(Name = "Điểm tổng")]
    public decimal TotalScore { get; set; }

    [StringLength(20)]
    [Display(Name = "Kết quả")]
    public string Result { get; set; } = "";
}
