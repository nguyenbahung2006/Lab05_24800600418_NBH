using System.ComponentModel;

namespace QuanLySinhVien.DAL.Models;

public class SinhVien
{
    public int Id { get; set; }

    [DisplayName("Mã SV")]
    public string MaSV { get; set; } = "";

    [DisplayName("Họ tên")]
    public string HoTen { get; set; } = "";

    [DisplayName("Ngày sinh")]
    public DateTime NgaySinh { get; set; }

    [DisplayName("Giới tính")]
    public string GioiTinh { get; set; } = "";

    [DisplayName("Điểm TB")]
    public double? DiemTB { get; set; } // null = chưa có điểm

    // ===== Khóa ngoại (Foreign Key) trỏ tới Khoa =====
    [Browsable(false)] // Ẩn khỏi DataGridView khi AutoGenerateColumns
    public int KhoaId { get; set; }

    [DisplayName("Khoa")]
    public Khoa? Khoa { get; set; } // Navigation property — EF Core dùng để "nối" 2 bảng
}
