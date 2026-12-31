using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.DAL;

public class SinhVienDAL
{
    public List<SinhVien> LayDanhSach()
    {
        using var db = new QuanLySinhVienDbContext();
        return db.SinhViens
            .Include(sv => sv.Khoa)
            .OrderBy(sv => sv.MaSV)
            .ToList();
    }

    public SinhVien? LayTheoId(int id)
    {
        using var db = new QuanLySinhVienDbContext();
        return db.SinhViens
            .Include(sv => sv.Khoa)
            .FirstOrDefault(sv => sv.Id == id);
    }

    public bool KiemTraTrungMa(string maSV)
    {
        using var db = new QuanLySinhVienDbContext();
        return db.SinhViens.Any(sv => sv.MaSV == maSV);
    }

    public void ThemMoi(SinhVien sv)
    {
        using var db = new QuanLySinhVienDbContext();
        db.SinhViens.Add(sv);
        db.SaveChanges();
    }

    public void CapNhat(SinhVien sv)
    {
        using var db = new QuanLySinhVienDbContext();

        // Bước 1: Tìm lại bản ghi GỐC trong database theo sv.Id
        SinhVien? svTrongDb = db.SinhViens.Find(sv.Id);
        if (svTrongDb == null)
        {
            throw new Exception("Không tìm thấy sinh viên cần cập nhật trong cơ sở dữ liệu!");
        }

        // Bước 2: Gán lại từng thuộc tính mới vào bản ghi gốc (KHÔNG gán lại Id và MaSV)
        svTrongDb.HoTen = sv.HoTen;
        svTrongDb.NgaySinh = sv.NgaySinh;
        svTrongDb.GioiTinh = sv.GioiTinh;
        svTrongDb.KhoaId = sv.KhoaId;
        svTrongDb.DiemTB = sv.DiemTB;

        // Bước 3: Lưu thay đổi
        db.SaveChanges();
    }

    public void Xoa(int id)
    {
        using var db = new QuanLySinhVienDbContext();
        SinhVien? sv = db.SinhViens.Find(id);
        if (sv != null)
        {
            db.SinhViens.Remove(sv);
            db.SaveChanges();
        }
    }

    public List<SinhVien> TimKiem(
        string? tuKhoaVanBan,
        int? khoaId,
        double diemTu,
        double diemDen,
        bool baoGomChuaCoDiem)
    {
        using var db = new QuanLySinhVienDbContext();

        // Bước 1: Bắt đầu truy vấn với Include và AsQueryable()
        var truyVan = db.SinhViens
            .Include(sv => sv.Khoa)
            .AsQueryable();

        // Bước 2: Nếu có chọn Khoa -> lọc thêm theo KhoaId ngay trên SQL
        if (khoaId.HasValue && khoaId.Value > 0)
        {
            truyVan = truyVan.Where(sv => sv.KhoaId == khoaId.Value);
        }

        // Đưa dữ liệu ra bộ nhớ để lọc từ khóa (không phân biệt hoa/thường) và khoảng Điểm TB (có xử lý null)
        IEnumerable<SinhVien> ketQua = truyVan
            .OrderBy(sv => sv.MaSV)
            .ToList();

        // Bước 3: Nếu có nhập từ khóa -> lọc theo MaSV hoặc HoTen
        if (!string.IsNullOrWhiteSpace(tuKhoaVanBan))
        {
            string tuKhoa = tuKhoaVanBan.Trim();
            ketQua = ketQua.Where(sv =>
                sv.MaSV.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                sv.HoTen.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase));
        }

        // Bước 4: Lọc theo khoảng Điểm TB và tùy chọn bao gồm SV chưa có điểm (DiemTB == null)
        ketQua = ketQua.Where(sv =>
            !sv.DiemTB.HasValue
                ? baoGomChuaCoDiem
                : sv.DiemTB.Value >= diemTu && sv.DiemTB.Value <= diemDen);

        return ketQua.ToList();
    }
}
