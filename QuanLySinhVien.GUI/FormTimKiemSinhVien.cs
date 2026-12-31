using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.GUI;

public partial class FormTimKiemSinhVien : Form
{
    private readonly SinhVienBLL sinhVienBLL = new SinhVienBLL();
    private readonly KhoaBLL khoaBLL = new KhoaBLL();
    private bool dangKhoiTao = true;

    public FormTimKiemSinhVien()
    {
        InitializeComponent();
    }

    private void FormTimKiemSinhVien_Load(object sender, EventArgs e)
    {
        try
        {
            dangKhoiTao = true;

            var dsKhoa = new List<Khoa>
            {
                new Khoa { Id = 0, TenKhoa = "-- Tất cả Khoa --" }
            };
            dsKhoa.AddRange(khoaBLL.LayDanhSach());

            cboKhoa.DataSource = dsKhoa;
            cboKhoa.DisplayMember = nameof(Khoa.TenKhoa);
            cboKhoa.ValueMember = nameof(Khoa.Id);
            cboKhoa.SelectedIndex = 0;

            dangKhoiTao = false;
            ThucHienTimKiem();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi tải dữ liệu tìm kiếm:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ThucHienTimKiem()
    {
        try
        {
            int? khoaId = cboKhoa.SelectedValue is int id && id > 0 ? id : null;
            double diemTu = (double)nudDiemTu.Value;
            double diemDen = (double)nudDiemDen.Value;

            List<SinhVien> ketQua = sinhVienBLL.TimKiem(
                txtTuKhoa.Text,
                khoaId,
                diemTu,
                diemDen,
                chkBaoGomChuaCoDiem.Checked);

            dgvKetQua.DataSource = null;
            dgvKetQua.DataSource = ketQua;

            if (dgvKetQua.Columns[nameof(SinhVien.Id)] != null)
            {
                dgvKetQua.Columns[nameof(SinhVien.Id)]!.Visible = false;
            }

            lblKetQua.Text = $"Tìm thấy: {ketQua.Count} sinh viên";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BoLoc_Changed(object sender, EventArgs e)
    {
        if (dangKhoiTao) return;
        ThucHienTimKiem();
    }

    private void btnXoaBoLoc_Click(object sender, EventArgs e)
    {
        dangKhoiTao = true;
        txtTuKhoa.Clear();
        if (cboKhoa.Items.Count > 0)
        {
            cboKhoa.SelectedIndex = 0;
        }
        nudDiemTu.Value = 0;
        nudDiemDen.Value = 10;
        chkBaoGomChuaCoDiem.Checked = true;
        dangKhoiTao = false;

        ThucHienTimKiem();
        txtTuKhoa.Focus();
    }

    private void dgvKetQua_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

        string colName = dgvKetQua.Columns[e.ColumnIndex].Name;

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
}
