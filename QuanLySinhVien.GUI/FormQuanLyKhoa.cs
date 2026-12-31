using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.GUI;

public partial class FormQuanLyKhoa : Form
{
    private readonly KhoaBLL khoaBLL = new KhoaBLL();
    private int idDangSua = -1;

    public FormQuanLyKhoa()
    {
        InitializeComponent();
    }

    private void FormQuanLyKhoa_Load(object sender, EventArgs e)
    {
        try
        {
            NapDanhSachKhoa();
            LamMoiNhapLieu();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi tải danh sách Khoa:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void NapDanhSachKhoa()
    {
        List<Khoa> danhSach = khoaBLL.LayDanhSach();

        dgvKhoa.DataSource = null;
        dgvKhoa.DataSource = danhSach;

        if (dgvKhoa.Columns[nameof(Khoa.Id)] != null)
        {
            dgvKhoa.Columns[nameof(Khoa.Id)]!.Visible = false;
        }

        lblTongSo.Text = $"Tổng số Khoa: {danhSach.Count}";
    }

    private void LamMoiNhapLieu()
    {
        idDangSua = -1;
        txtTenKhoa.Clear();

        chkChuaRoNam.Checked = false;
        nudNamThanhLap.Value = Math.Min(DateTime.Now.Year, (int)nudNamThanhLap.Maximum);
        nudNamThanhLap.Enabled = true;

        chkChuaRoGV.Checked = false;
        nudTongSoGV.Value = 0;
        nudTongSoGV.Enabled = true;

        dgvKhoa.ClearSelection();
        lblTrangThai.Text = "Sẵn sàng";
        txtTenKhoa.Focus();
    }

    private int? LayNamThanhLap()
    {
        return chkChuaRoNam.Checked ? null : (int)nudNamThanhLap.Value;
    }

    private int? LayTongSoGiangVien()
    {
        return chkChuaRoGV.Checked ? null : (int)nudTongSoGV.Value;
    }

    private void chkChuaRoNam_CheckedChanged(object sender, EventArgs e)
    {
        nudNamThanhLap.Enabled = !chkChuaRoNam.Checked;
    }

    private void chkChuaRoGV_CheckedChanged(object sender, EventArgs e)
    {
        nudTongSoGV.Enabled = !chkChuaRoGV.Checked;
    }

    private void btnThem_Click(object sender, EventArgs e)
    {
        try
        {
            khoaBLL.ThemMoi(txtTenKhoa.Text, LayNamThanhLap(), LayTongSoGiangVien());

            NapDanhSachKhoa();
            LamMoiNhapLieu();
            lblTrangThai.Text = "Đã thêm Khoa mới thành công.";
            MessageBox.Show("Thêm Khoa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            khoaBLL.CapNhat(idDangSua, txtTenKhoa.Text, LayNamThanhLap(), LayTongSoGiangVien());

            NapDanhSachKhoa();
            LamMoiNhapLieu();
            lblTrangThai.Text = "Đã cập nhật thông tin Khoa.";
            MessageBox.Show("Cập nhật Khoa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            MessageBox.Show("Vui lòng chọn Khoa cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult xacNhan = MessageBox.Show(
            $"Bạn có chắc chắn muốn xóa khoa \"{txtTenKhoa.Text}\" không?",
            "Xác nhận xóa",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (xacNhan != DialogResult.Yes)
        {
            return;
        }

        try
        {
            khoaBLL.Xoa(idDangSua);

            NapDanhSachKhoa();
            LamMoiNhapLieu();
            lblTrangThai.Text = "Đã xóa Khoa.";
            MessageBox.Show("Xóa Khoa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        LamMoiNhapLieu();
    }

    private void dgvKhoa_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        if (dgvKhoa.Rows[e.RowIndex].DataBoundItem is Khoa khoa)
        {
            idDangSua = khoa.Id;
            txtTenKhoa.Text = khoa.TenKhoa;

            if (khoa.NamThanhLap.HasValue)
            {
                chkChuaRoNam.Checked = false;
                nudNamThanhLap.Value = Math.Clamp(
                    khoa.NamThanhLap.Value,
                    (int)nudNamThanhLap.Minimum,
                    (int)nudNamThanhLap.Maximum);
            }
            else
            {
                chkChuaRoNam.Checked = true;
            }

            if (khoa.TongSoGiangVien.HasValue)
            {
                chkChuaRoGV.Checked = false;
                nudTongSoGV.Value = Math.Clamp(
                    khoa.TongSoGiangVien.Value,
                    (int)nudTongSoGV.Minimum,
                    (int)nudTongSoGV.Maximum);
            }
            else
            {
                chkChuaRoGV.Checked = true;
            }

            lblTrangThai.Text = $"Đang chọn: {khoa.TenKhoa}";
        }
    }

    private void dgvKhoa_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

        string colName = dgvKhoa.Columns[e.ColumnIndex].Name;

        if ((colName == nameof(Khoa.NamThanhLap) || colName == nameof(Khoa.TongSoGiangVien))
            && (e.Value == null || e.Value == DBNull.Value))
        {
            e.Value = "Chưa có";
            e.FormattingApplied = true;
        }
    }
}
