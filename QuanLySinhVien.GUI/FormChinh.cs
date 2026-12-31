using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.GUI;

public partial class FormChinh : Form
{
    private readonly SinhVienBLL sinhVienBLL = new SinhVienBLL();
    private readonly KhoaBLL khoaBLL = new KhoaBLL();

    private int idDangSua = -1;
    private string maSVDangSua = string.Empty;

    public FormChinh()
    {
        InitializeComponent();
    }

    private void FormChinh_Load(object sender, EventArgs e)
    {
        try
        {
            NapDanhSachKhoa();
            NapDanhSachSinhVien();
            LamMoiNhapLieu();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Lỗi tải dữ liệu từ SQL Server:\n{ex.Message}",
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void NapDanhSachKhoa(string? tenKhoaCanChon = null)
    {
        List<Khoa> dsKhoa = khoaBLL.LayDanhSach();

        cboKhoa.DataSource = null;
        cboKhoa.DataSource = dsKhoa;
        cboKhoa.DisplayMember = nameof(Khoa.TenKhoa);
        cboKhoa.ValueMember = nameof(Khoa.Id);

        if (!string.IsNullOrWhiteSpace(tenKhoaCanChon))
        {
            Khoa? khoaVuaThem = dsKhoa.FirstOrDefault(
                k => string.Equals(k.TenKhoa, tenKhoaCanChon, StringComparison.OrdinalIgnoreCase));
            if (khoaVuaThem != null)
            {
                cboKhoa.SelectedValue = khoaVuaThem.Id;
                return;
            }
        }

        if (cboKhoa.Items.Count > 0)
        {
            cboKhoa.SelectedIndex = 0;
        }
    }

    private void NapDanhSachSinhVien()
    {
        List<SinhVien> danhSach = sinhVienBLL.LayDanhSach();

        dgvSinhVien.DataSource = null;
        dgvSinhVien.DataSource = danhSach;

        if (dgvSinhVien.Columns[nameof(SinhVien.Id)] != null)
        {
            dgvSinhVien.Columns[nameof(SinhVien.Id)]!.Visible = false;
        }

        lblTongSo.Text = $"Tổng số sinh viên: {danhSach.Count}";
    }

    private void LamMoiNhapLieu()
    {
        idDangSua = -1;
        maSVDangSua = string.Empty;

        txtMaSV.Clear();
        txtMaSV.Enabled = true;
        txtHoTen.Clear();
        dtpNgaySinh.Value = new DateTime(2004, 1, 1);
        rdoNam.Checked = true;
        txtDiemTB.Clear();

        if (cboKhoa.Items.Count > 0)
        {
            cboKhoa.SelectedIndex = 0;
        }

        dgvSinhVien.ClearSelection();
        lblTrangThai.Text = "Sẵn sàng";
        txtMaSV.Focus();
    }

    private int LayKhoaIdDangChon()
    {
        return cboKhoa.SelectedValue is int khoaId ? khoaId : 0;
    }

    private void btnThem_Click(object sender, EventArgs e)
    {
        try
        {
            string gioiTinh = rdoNam.Checked ? "Nam" : "Nữ";

            sinhVienBLL.ThemMoi(
                txtMaSV.Text,
                txtHoTen.Text,
                dtpNgaySinh.Value.Date,
                gioiTinh,
                LayKhoaIdDangChon(),
                txtDiemTB.Text);

            NapDanhSachSinhVien();
            LamMoiNhapLieu();
            lblTrangThai.Text = "Đã thêm sinh viên mới thành công.";
            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnSua_Click(object sender, EventArgs e)
    {
        try
        {
            string gioiTinh = rdoNam.Checked ? "Nam" : "Nữ";

            sinhVienBLL.CapNhat(
                idDangSua,
                maSVDangSua,
                txtHoTen.Text,
                dtpNgaySinh.Value.Date,
                gioiTinh,
                LayKhoaIdDangChon(),
                txtDiemTB.Text);

            NapDanhSachSinhVien();
            LamMoiNhapLieu();
            lblTrangThai.Text = "Đã cập nhật thông tin sinh viên.";
            MessageBox.Show("Cập nhật sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnXoa_Click(object sender, EventArgs e)
    {
        if (idDangSua <= 0)
        {
            MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult xacNhan = MessageBox.Show(
            $"Bạn có chắc chắn muốn xóa sinh viên \"{maSVDangSua} - {txtHoTen.Text}\" không?",
            "Xác nhận xóa",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (xacNhan != DialogResult.Yes)
        {
            return;
        }

        try
        {
            sinhVienBLL.Xoa(idDangSua);

            NapDanhSachSinhVien();
            LamMoiNhapLieu();
            lblTrangThai.Text = "Đã xóa sinh viên.";
            MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        LamMoiNhapLieu();
    }

    private void btnThemKhoa_Click(object sender, EventArgs e)
    {
        using var frm = new FormThemKhoa();
        if (frm.ShowDialog(this) == DialogResult.OK)
        {
            NapDanhSachKhoa(frm.TenKhoaMoi);
            lblTrangThai.Text = $"Đã thêm khoa \"{frm.TenKhoaMoi}\".";
        }
    }

    private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        if (dgvSinhVien.Rows[e.RowIndex].DataBoundItem is SinhVien sv)
        {
            idDangSua = sv.Id;
            maSVDangSua = sv.MaSV;

            txtMaSV.Text = sv.MaSV;
            txtMaSV.Enabled = false;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            rdoNam.Checked = string.Equals(sv.GioiTinh, "Nam", StringComparison.OrdinalIgnoreCase);
            rdoNu.Checked = !rdoNam.Checked;
            cboKhoa.SelectedValue = sv.KhoaId;
            txtDiemTB.Text = sv.DiemTB.HasValue ? sv.DiemTB.Value.ToString("0.##") : string.Empty;

            lblTrangThai.Text = $"Đang chọn: {sv.MaSV} - {sv.HoTen}";
        }
    }

    private void dgvSinhVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

        string colName = dgvSinhVien.Columns[e.ColumnIndex].Name;

        if (colName == nameof(SinhVien.NgaySinh) && e.Value is DateTime ngaySinh)
        {
            e.Value = ngaySinh.ToString("dd/MM/yyyy");
            e.FormattingApplied = true;
        }
        else if (colName == nameof(SinhVien.DiemTB))
        {
            if (e.Value == null || e.Value == DBNull.Value)
            {
                e.Value = "Chưa có";
                e.FormattingApplied = true;
            }
            else if (e.Value is double diem)
            {
                e.Value = diem.ToString("0.##");
                e.FormattingApplied = true;
            }
        }
    }

    private void mnuQuanLyKhoa_Click(object sender, EventArgs e)
    {
        using var frm = new FormQuanLyKhoa();
        frm.ShowDialog(this);

        // Nạp lại Khoa và Sinh viên sau khi quản lý Khoa đóng lại
        NapDanhSachKhoa();
        NapDanhSachSinhVien();
        LamMoiNhapLieu();
    }

    private void mnuTimKiem_Click(object sender, EventArgs e)
    {
        using var frm = new FormTimKiemSinhVien();
        frm.ShowDialog(this);
    }

    private void mnuThoat_Click(object sender, EventArgs e)
    {
        Close();
    }
}
