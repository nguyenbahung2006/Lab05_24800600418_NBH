using QuanLySinhVien.BLL;

namespace QuanLySinhVien.GUI;

public partial class FormThemKhoa : Form
{
    private readonly KhoaBLL khoaBLL = new KhoaBLL();

    public string TenKhoaMoi { get; private set; } = string.Empty;

    public FormThemKhoa()
    {
        InitializeComponent();
    }

    private void btnLuu_Click(object sender, EventArgs e)
    {
        try
        {
            khoaBLL.ThemMoi(txtTenKhoa.Text, null, null);
            TenKhoaMoi = txtTenKhoa.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTenKhoa.Focus();
        }
    }
}
