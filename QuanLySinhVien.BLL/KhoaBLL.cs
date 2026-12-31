using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.BLL;

public class KhoaBLL
{
    private readonly KhoaDAL khoaDAL = new KhoaDAL();

    public List<Khoa> LayDanhSach()
    {
        return khoaDAL.LayDanhSach();
    }

    public Khoa? LayTheoId(int id)
    {
        return khoaDAL.LayTheoId(id);
    }

    private void ValidateDuLieu(string tenKhoa, int? namThanhLap, int? tongSoGiangVien)
    {
        // Bước 1: Tên Khoa bắt buộc phải có
        if (string.IsNullOrWhiteSpace(tenKhoa))
        {
            throw new Exception("Vui lòng nhập Tên Khoa!");
        }

        // Bước 2: Năm thành lập — chỉ kiểm tra nếu người dùng có nhập
        if (namThanhLap.HasValue)
        {
            int namHienTai = DateTime.Now.Year;
            if (namThanhLap.Value < 1900 || namThanhLap.Value > namHienTai)
            {
                throw new Exception($"Năm thành lập phải nằm trong khoảng từ 1900 đến {namHienTai}!");
            }
        }

        // Bước 3: Tổng số Giảng viên — chỉ kiểm tra nếu có nhập, không được âm
        if (tongSoGiangVien.HasValue && tongSoGiangVien.Value < 0)
        {
            throw new Exception("Tổng số Giảng viên không được là số âm!");
        }
    }

    public void ThemMoi(string tenKhoa, int? namThanhLap, int? tongSoGiangVien)
    {
        ValidateDuLieu(tenKhoa, namThanhLap, tongSoGiangVien);
        tenKhoa = tenKhoa.Trim();

        // Kiểm tra trùng tên (thêm mới -> không loại trừ Id nào)
        if (khoaDAL.KiemTraTrungTen(tenKhoa))
        {
            throw new Exception($"Khoa \"{tenKhoa}\" đã tồn tại!");
        }

        var khoaMoi = new Khoa
        {
            TenKhoa = tenKhoa,
            NamThanhLap = namThanhLap,
            TongSoGiangVien = tongSoGiangVien
        };

        khoaDAL.ThemMoi(khoaMoi);
    }

    public void CapNhat(int id, string tenKhoa, int? namThanhLap, int? tongSoGiangVien)
    {
        if (id <= 0)
        {
            throw new Exception("Vui lòng chọn Khoa cần sửa!");
        }

        ValidateDuLieu(tenKhoa, namThanhLap, tongSoGiangVien);
        tenKhoa = tenKhoa.Trim();

        // Kiểm tra trùng tên nhưng loại trừ chính bản ghi đang sửa
        if (khoaDAL.KiemTraTrungTen(tenKhoa, id))
        {
            throw new Exception($"Tên khoa \"{tenKhoa}\" đã thuộc về một khoa khác!");
        }

        var khoaCapNhat = new Khoa
        {
            Id = id,
            TenKhoa = tenKhoa,
            NamThanhLap = namThanhLap,
            TongSoGiangVien = tongSoGiangVien
        };

        khoaDAL.CapNhat(khoaCapNhat);
    }

    /// <summary>
    /// Xóa Khoa — BLL chịu trách nhiệm quyết định có cho xóa hay không.
    /// </summary>
    public void Xoa(int id)
    {
        if (id <= 0)
        {
            throw new Exception("Vui lòng chọn Khoa cần xóa!");
        }

        // Bước 1: Hỏi DAL khoa này hiện có bao nhiêu sinh viên
        int soSinhVien = khoaDAL.DemSoSinhVienThuocKhoa(id);

        // Bước 2: Nếu > 0 -> không cho xóa, nêu rõ số lượng cụ thể
        if (soSinhVien > 0)
        {
            throw new Exception(
                $"Không thể xóa khoa này vì hiện đang có {soSinhVien} sinh viên thuộc khoa!\n" +
                "Vui lòng chuyển hoặc xóa các sinh viên thuộc khoa trước.");
        }

        // Bước 3: Hợp lệ -> gọi DAL xóa
        khoaDAL.Xoa(id);
    }
}
