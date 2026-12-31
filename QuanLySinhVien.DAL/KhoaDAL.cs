using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.DAL;

public class KhoaDAL
{
    public List<Khoa> LayDanhSach()
    {
        using var db = new QuanLySinhVienDbContext();
        return db.Khoas
            .OrderBy(k => k.TenKhoa)
            .ToList();
    }

    public Khoa? LayTheoId(int id)
    {
        using var db = new QuanLySinhVienDbContext();
        return db.Khoas.Find(id);
    }

    public bool KiemTraTrungTen(string tenKhoa, int? idLoaiTru = null)
    {
        using var db = new QuanLySinhVienDbContext();
        return db.Khoas.Any(k =>
            k.TenKhoa == tenKhoa &&
            (!idLoaiTru.HasValue || k.Id != idLoaiTru.Value));
    }

    public void ThemMoi(Khoa khoa)
    {
        using var db = new QuanLySinhVienDbContext();
        db.Khoas.Add(khoa);
        db.SaveChanges();
    }

    public void CapNhat(Khoa khoa)
    {
        using var db = new QuanLySinhVienDbContext();

        // Bước 1: Tìm bản ghi GỐC theo khoa.Id
        Khoa? khoaTrongDb = db.Khoas.Find(khoa.Id);

        // Bước 2: Nếu không tìm thấy -> báo lỗi
        if (khoaTrongDb == null)
        {
            throw new Exception("Không tìm thấy khoa cần cập nhật trong cơ sở dữ liệu!");
        }

        // Bước 3: Gán lại từng thuộc tính (KHÔNG gán lại Id)
        khoaTrongDb.TenKhoa = khoa.TenKhoa;
        khoaTrongDb.NamThanhLap = khoa.NamThanhLap;
        khoaTrongDb.TongSoGiangVien = khoa.TongSoGiangVien;

        // Bước 4: Lưu thay đổi
        db.SaveChanges();
    }

    public void Xoa(int id)
    {
        using var db = new QuanLySinhVienDbContext();
        Khoa? khoa = db.Khoas.Find(id);
        if (khoa != null)
        {
            db.Khoas.Remove(khoa);
            db.SaveChanges();
        }
    }

    public int DemSoSinhVienThuocKhoa(int khoaId)
    {
        using var db = new QuanLySinhVienDbContext();
        return db.SinhViens.Count(sv => sv.KhoaId == khoaId);
    }
}
