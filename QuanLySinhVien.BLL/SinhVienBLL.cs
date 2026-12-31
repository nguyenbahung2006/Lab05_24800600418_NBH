using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.BLL;

public class SinhVienBLL
{
    private readonly SinhVienDAL sinhVienDAL = new SinhVienDAL();

    public List<SinhVien> LayDanhSach()
    {
        return sinhVienDAL.LayDanhSach();
    }

    public SinhVien? LayTheoId(int id)
    {
        return sinhVienDAL.LayTheoId(id);
    }

    /// <summary>
    /// Hàm dùng chung cho ThemMoi() và CapNhat() — validate mọi điều kiện,
    /// đồng thời xuất ra giá trị diemTB đã parse xong qua tham số out.
    /// </summary>
    private void ValidateDuLieu(
        string maSV,
        string hoTen,
        int khoaId,
        string? diemTBText,
        out double? diemTB)
    {
        // Bước 1: Mã SV không được trống
        if (string.IsNullOrWhiteSpace(maSV))
        {
            throw new Exception("Vui lòng nhập Mã sinh viên!");
        }

        // Bước 2: Họ tên không được trống
        if (string.IsNullOrWhiteSpace(hoTen))
        {
            throw new Exception("Vui lòng nhập Họ tên sinh viên!");
        }

        // Bước 3: Phải có chọn Khoa (khoaId > 0)
        if (khoaId <= 0)
        {
            throw new Exception("Vui lòng chọn Khoa hợp lệ!");
        }

        // Bước 4: Điểm TB — chỉ validate nếu người dùng có nhập (được phép để trống)
        diemTB = null;
        if (!string.IsNullOrWhiteSpace(diemTBText))
        {
            if (!double.TryParse(diemTBText.Trim(), out double diem))
            {
                throw new Exception("Điểm TB phải là số hợp lệ!");
            }

            if (diem < 0 || diem > 10)
            {
                throw new Exception("Điểm TB phải nằm trong khoảng từ 0 đến 10!");
            }

            diemTB = diem;
        }
    }

    public void ThemMoi(
        string maSV,
        string hoTen,
        DateTime ngaySinh,
        string gioiTinh,
        int khoaId,
        string? diemTBText)
    {
        // Bước 1: Validate dữ liệu đầu vào
        ValidateDuLieu(maSV, hoTen, khoaId, diemTBText, out double? diemTB);

        maSV = maSV.Trim();
        hoTen = hoTen.Trim();

        // Bước 2: Kiểm tra trùng Mã SV qua DAL
        if (sinhVienDAL.KiemTraTrungMa(maSV))
        {
            throw new Exception($"Mã SV \"{maSV}\" đã tồn tại trong hệ thống!");
        }

        // Bước 3: Tạo object SinhVien mới và gọi DAL lưu xuống CSDL
        var svMoi = new SinhVien
        {
            MaSV = maSV,
            HoTen = hoTen,
            NgaySinh = ngaySinh,
            GioiTinh = gioiTinh,
            KhoaId = khoaId,
            DiemTB = diemTB
        };

        sinhVienDAL.ThemMoi(svMoi);
    }

    public void CapNhat(
        int id,
        string maSVHienTai,
        string hoTen,
        DateTime ngaySinh,
        string gioiTinh,
        int khoaId,
        string? diemTBText)
    {
        if (id <= 0)
        {
            throw new Exception("Vui lòng chọn sinh viên cần sửa!");
        }

        ValidateDuLieu(maSVHienTai, hoTen, khoaId, diemTBText, out double? diemTB);

        var svCapNhat = new SinhVien
        {
            Id = id,
            MaSV = maSVHienTai.Trim(),
            HoTen = hoTen.Trim(),
            NgaySinh = ngaySinh,
            GioiTinh = gioiTinh,
            KhoaId = khoaId,
            DiemTB = diemTB
        };

        sinhVienDAL.CapNhat(svCapNhat);
    }

    public void Xoa(int id)
    {
        if (id <= 0)
        {
            throw new Exception("Vui lòng chọn sinh viên cần xóa!");
        }

        sinhVienDAL.Xoa(id);
    }

    public List<SinhVien> TimKiem(
        string? tuKhoaVanBan,
        int? khoaId,
        double diemTu,
        double diemDen,
        bool baoGomChuaCoDiem)
    {
        // Bước 1: Kiểm tra tính hợp lý của khoảng điểm
        if (diemTu > diemDen)
        {
            throw new Exception("Điểm TB từ không được lớn hơn Điểm TB đến!");
        }

        // Bước 2: Gọi DAL thực hiện tìm kiếm
        return sinhVienDAL.TimKiem(tuKhoaVanBan, khoaId, diemTu, diemDen, baoGomChuaCoDiem);
    }
}
