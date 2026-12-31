namespace QuanLySinhVien.GUI;

partial class FormChinh
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        menuStrip = new MenuStrip();
        mnuTep = new ToolStripMenuItem();
        mnuThoat = new ToolStripMenuItem();
        mnuDuLieu = new ToolStripMenuItem();
        mnuQuanLyKhoa = new ToolStripMenuItem();
        mnuTimKiem = new ToolStripMenuItem();
        lblTieuDe = new Label();
        grpThongTin = new GroupBox();
        lblMaSV = new Label();
        txtMaSV = new TextBox();
        lblHoTen = new Label();
        txtHoTen = new TextBox();
        lblNgaySinh = new Label();
        dtpNgaySinh = new DateTimePicker();
        lblGioiTinh = new Label();
        rdoNam = new RadioButton();
        rdoNu = new RadioButton();
        lblKhoa = new Label();
        cboKhoa = new ComboBox();
        btnThemKhoa = new Button();
        lblDiemTB = new Label();
        txtDiemTB = new TextBox();
        btnThem = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        btnLamMoi = new Button();
        dgvSinhVien = new DataGridView();
        statusStrip = new StatusStrip();
        lblTrangThai = new ToolStripStatusLabel();
        lblKhoangTrong = new ToolStripStatusLabel();
        lblTongSo = new ToolStripStatusLabel();

        menuStrip.SuspendLayout();
        grpThongTin.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
        statusStrip.SuspendLayout();
        SuspendLayout();

        // menuStrip
        menuStrip.Items.AddRange(new ToolStripItem[] { mnuTep, mnuDuLieu });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(1040, 28);
        menuStrip.TabIndex = 0;

        // mnuTep
        mnuTep.DropDownItems.AddRange(new ToolStripItem[] { mnuThoat });
        mnuTep.Name = "mnuTep";
        mnuTep.Size = new Size(44, 24);
        mnuTep.Text = "&Tệp";

        // mnuThoat
        mnuThoat.Name = "mnuThoat";
        mnuThoat.ShortcutKeys = Keys.Alt | Keys.F4;
        mnuThoat.Size = new Size(160, 24);
        mnuThoat.Text = "&Thoát";
        mnuThoat.Click += mnuThoat_Click;

        // mnuDuLieu
        mnuDuLieu.DropDownItems.AddRange(new ToolStripItem[] { mnuQuanLyKhoa, mnuTimKiem });
        mnuDuLieu.Name = "mnuDuLieu";
        mnuDuLieu.Size = new Size(68, 24);
        mnuDuLieu.Text = "&Dữ liệu";

        // mnuQuanLyKhoa
        mnuQuanLyKhoa.Name = "mnuQuanLyKhoa";
        mnuQuanLyKhoa.ShortcutKeys = Keys.F1;
        mnuQuanLyKhoa.Size = new Size(210, 24);
        mnuQuanLyKhoa.Text = "Quản lý &khoa";
        mnuQuanLyKhoa.Click += mnuQuanLyKhoa_Click;

        // mnuTimKiem
        mnuTimKiem.Name = "mnuTimKiem";
        mnuTimKiem.ShortcutKeys = Keys.Control | Keys.F;
        mnuTimKiem.Size = new Size(210, 24);
        mnuTimKiem.Text = "&Tìm kiếm";
        mnuTimKiem.Click += mnuTimKiem_Click;

        // lblTieuDe
        lblTieuDe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(11, 61, 145);
        lblTieuDe.Location = new Point(12, 36);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(1016, 36);
        lblTieuDe.TabIndex = 1;
        lblTieuDe.Text = "QUẢN LÝ THÔNG TIN SINH VIÊN";
        lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;

        // grpThongTin
        grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        grpThongTin.Controls.Add(lblMaSV);
        grpThongTin.Controls.Add(txtMaSV);
        grpThongTin.Controls.Add(lblHoTen);
        grpThongTin.Controls.Add(txtHoTen);
        grpThongTin.Controls.Add(lblNgaySinh);
        grpThongTin.Controls.Add(dtpNgaySinh);
        grpThongTin.Controls.Add(lblGioiTinh);
        grpThongTin.Controls.Add(rdoNam);
        grpThongTin.Controls.Add(rdoNu);
        grpThongTin.Controls.Add(lblKhoa);
        grpThongTin.Controls.Add(cboKhoa);
        grpThongTin.Controls.Add(btnThemKhoa);
        grpThongTin.Controls.Add(lblDiemTB);
        grpThongTin.Controls.Add(txtDiemTB);
        grpThongTin.Controls.Add(btnThem);
        grpThongTin.Controls.Add(btnSua);
        grpThongTin.Controls.Add(btnXoa);
        grpThongTin.Controls.Add(btnLamMoi);
        grpThongTin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpThongTin.Location = new Point(16, 82);
        grpThongTin.Name = "grpThongTin";
        grpThongTin.Size = new Size(340, 466);
        grpThongTin.TabIndex = 2;
        grpThongTin.TabStop = false;
        grpThongTin.Text = "Thông Tin Sinh Viên";

        // lblMaSV
        lblMaSV.AutoSize = true;
        lblMaSV.Font = new Font("Segoe UI", 9.5F);
        lblMaSV.Location = new Point(16, 36);
        lblMaSV.Name = "lblMaSV";
        lblMaSV.Size = new Size(56, 21);
        lblMaSV.TabIndex = 0;
        lblMaSV.Text = "Mã SV:";

        // txtMaSV
        txtMaSV.Font = new Font("Segoe UI", 9.5F);
        txtMaSV.Location = new Point(108, 33);
        txtMaSV.Name = "txtMaSV";
        txtMaSV.Size = new Size(214, 28);
        txtMaSV.TabIndex = 1;

        // lblHoTen
        lblHoTen.AutoSize = true;
        lblHoTen.Font = new Font("Segoe UI", 9.5F);
        lblHoTen.Location = new Point(16, 78);
        lblHoTen.Name = "lblHoTen";
        lblHoTen.Size = new Size(59, 21);
        lblHoTen.TabIndex = 2;
        lblHoTen.Text = "Họ tên:";

        // txtHoTen
        txtHoTen.Font = new Font("Segoe UI", 9.5F);
        txtHoTen.Location = new Point(108, 75);
        txtHoTen.Name = "txtHoTen";
        txtHoTen.Size = new Size(214, 28);
        txtHoTen.TabIndex = 3;

        // lblNgaySinh
        lblNgaySinh.AutoSize = true;
        lblNgaySinh.Font = new Font("Segoe UI", 9.5F);
        lblNgaySinh.Location = new Point(16, 120);
        lblNgaySinh.Name = "lblNgaySinh";
        lblNgaySinh.Size = new Size(80, 21);
        lblNgaySinh.TabIndex = 4;
        lblNgaySinh.Text = "Ngày sinh:";

        // dtpNgaySinh
        dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
        dtpNgaySinh.Font = new Font("Segoe UI", 9.5F);
        dtpNgaySinh.Format = DateTimePickerFormat.Custom;
        dtpNgaySinh.Location = new Point(108, 117);
        dtpNgaySinh.Name = "dtpNgaySinh";
        dtpNgaySinh.Size = new Size(214, 28);
        dtpNgaySinh.TabIndex = 5;

        // lblGioiTinh
        lblGioiTinh.AutoSize = true;
        lblGioiTinh.Font = new Font("Segoe UI", 9.5F);
        lblGioiTinh.Location = new Point(16, 162);
        lblGioiTinh.Name = "lblGioiTinh";
        lblGioiTinh.Size = new Size(71, 21);
        lblGioiTinh.TabIndex = 6;
        lblGioiTinh.Text = "Giới tính:";

        // rdoNam
        rdoNam.AutoSize = true;
        rdoNam.Checked = true;
        rdoNam.Font = new Font("Segoe UI", 9.5F);
        rdoNam.Location = new Point(108, 160);
        rdoNam.Name = "rdoNam";
        rdoNam.Size = new Size(63, 25);
        rdoNam.TabIndex = 7;
        rdoNam.TabStop = true;
        rdoNam.Text = "Nam";
        rdoNam.UseVisualStyleBackColor = true;

        // rdoNu
        rdoNu.AutoSize = true;
        rdoNu.Font = new Font("Segoe UI", 9.5F);
        rdoNu.Location = new Point(196, 160);
        rdoNu.Name = "rdoNu";
        rdoNu.Size = new Size(51, 25);
        rdoNu.TabIndex = 8;
        rdoNu.Text = "Nữ";
        rdoNu.UseVisualStyleBackColor = true;

        // lblKhoa
        lblKhoa.AutoSize = true;
        lblKhoa.Font = new Font("Segoe UI", 9.5F);
        lblKhoa.Location = new Point(16, 204);
        lblKhoa.Name = "lblKhoa";
        lblKhoa.Size = new Size(46, 21);
        lblKhoa.TabIndex = 9;
        lblKhoa.Text = "Khoa:";

        // cboKhoa
        cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKhoa.Font = new Font("Segoe UI", 9.5F);
        cboKhoa.FormattingEnabled = true;
        cboKhoa.Location = new Point(108, 200);
        cboKhoa.Name = "cboKhoa";
        cboKhoa.Size = new Size(176, 29);
        cboKhoa.TabIndex = 10;

        // btnThemKhoa
        btnThemKhoa.BackColor = Color.FromArgb(255, 193, 7);
        btnThemKhoa.FlatAppearance.BorderSize = 0;
        btnThemKhoa.FlatStyle = FlatStyle.Flat;
        btnThemKhoa.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnThemKhoa.ForeColor = Color.Black;
        btnThemKhoa.Location = new Point(290, 200);
        btnThemKhoa.Name = "btnThemKhoa";
        btnThemKhoa.Size = new Size(32, 29);
        btnThemKhoa.TabIndex = 11;
        btnThemKhoa.Text = "+";
        btnThemKhoa.UseVisualStyleBackColor = false;
        btnThemKhoa.Click += btnThemKhoa_Click;

        // lblDiemTB
        lblDiemTB.AutoSize = true;
        lblDiemTB.Font = new Font("Segoe UI", 9.5F);
        lblDiemTB.Location = new Point(16, 246);
        lblDiemTB.Name = "lblDiemTB";
        lblDiemTB.Size = new Size(69, 21);
        lblDiemTB.TabIndex = 12;
        lblDiemTB.Text = "Điểm TB:";

        // txtDiemTB
        txtDiemTB.Font = new Font("Segoe UI", 9.5F);
        txtDiemTB.Location = new Point(108, 243);
        txtDiemTB.Name = "txtDiemTB";
        txtDiemTB.PlaceholderText = "Để trống nếu chưa có";
        txtDiemTB.Size = new Size(214, 28);
        txtDiemTB.TabIndex = 13;

        // btnThem
        btnThem.BackColor = Color.FromArgb(25, 135, 84);
        btnThem.FlatAppearance.BorderSize = 0;
        btnThem.FlatStyle = FlatStyle.Flat;
        btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnThem.ForeColor = Color.White;
        btnThem.Location = new Point(16, 304);
        btnThem.Name = "btnThem";
        btnThem.Size = new Size(148, 38);
        btnThem.TabIndex = 14;
        btnThem.Text = "+ Thêm";
        btnThem.UseVisualStyleBackColor = false;
        btnThem.Click += btnThem_Click;

        // btnSua
        btnSua.BackColor = Color.FromArgb(13, 110, 253);
        btnSua.FlatAppearance.BorderSize = 0;
        btnSua.FlatStyle = FlatStyle.Flat;
        btnSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSua.ForeColor = Color.White;
        btnSua.Location = new Point(174, 304);
        btnSua.Name = "btnSua";
        btnSua.Size = new Size(148, 38);
        btnSua.TabIndex = 15;
        btnSua.Text = "Sửa";
        btnSua.UseVisualStyleBackColor = false;
        btnSua.Click += btnSua_Click;

        // btnXoa
        btnXoa.BackColor = Color.FromArgb(220, 53, 69);
        btnXoa.FlatAppearance.BorderSize = 0;
        btnXoa.FlatStyle = FlatStyle.Flat;
        btnXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnXoa.ForeColor = Color.White;
        btnXoa.Location = new Point(16, 354);
        btnXoa.Name = "btnXoa";
        btnXoa.Size = new Size(148, 38);
        btnXoa.TabIndex = 16;
        btnXoa.Text = "Xóa";
        btnXoa.UseVisualStyleBackColor = false;
        btnXoa.Click += btnXoa_Click;

        // btnLamMoi
        btnLamMoi.BackColor = Color.FromArgb(108, 117, 125);
        btnLamMoi.FlatAppearance.BorderSize = 0;
        btnLamMoi.FlatStyle = FlatStyle.Flat;
        btnLamMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLamMoi.ForeColor = Color.White;
        btnLamMoi.Location = new Point(174, 354);
        btnLamMoi.Name = "btnLamMoi";
        btnLamMoi.Size = new Size(148, 38);
        btnLamMoi.TabIndex = 17;
        btnLamMoi.Text = "Làm mới";
        btnLamMoi.UseVisualStyleBackColor = false;
        btnLamMoi.Click += btnLamMoi_Click;

        // dgvSinhVien
        dgvSinhVien.AllowUserToAddRows = false;
        dgvSinhVien.AllowUserToDeleteRows = false;
        dgvSinhVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSinhVien.BackgroundColor = Color.White;
        dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvSinhVien.Location = new Point(370, 90);
        dgvSinhVien.MultiSelect = false;
        dgvSinhVien.Name = "dgvSinhVien";
        dgvSinhVien.ReadOnly = true;
        dgvSinhVien.RowHeadersVisible = false;
        dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSinhVien.Size = new Size(654, 458);
        dgvSinhVien.TabIndex = 3;
        dgvSinhVien.CellClick += dgvSinhVien_CellClick;
        dgvSinhVien.CellFormatting += dgvSinhVien_CellFormatting;

        // statusStrip
        statusStrip.Items.AddRange(new ToolStripItem[] { lblTrangThai, lblKhoangTrong, lblTongSo });
        statusStrip.Location = new Point(0, 560);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1040, 26);
        statusStrip.TabIndex = 4;

        // lblTrangThai
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(68, 20);
        lblTrangThai.Text = "Sẵn sàng";

        // lblKhoangTrong
        lblKhoangTrong.Name = "lblKhoangTrong";
        lblKhoangTrong.Size = new Size(820, 20);
        lblKhoangTrong.Spring = true;

        // lblTongSo
        lblTongSo.Name = "lblTongSo";
        lblTongSo.Size = new Size(136, 20);
        lblTongSo.Text = "Tổng số sinh viên: 0";

        // FormChinh
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1040, 586);
        Controls.Add(dgvSinhVien);
        Controls.Add(grpThongTin);
        Controls.Add(lblTieuDe);
        Controls.Add(statusStrip);
        Controls.Add(menuStrip);
        Font = new Font("Segoe UI", 9.5F);
        MainMenuStrip = menuStrip;
        MinimumSize = new Size(920, 560);
        Name = "FormChinh";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản Lý Sinh Viên";
        Load += FormChinh_Load;

        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        grpThongTin.ResumeLayout(false);
        grpThongTin.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip = null!;
    private ToolStripMenuItem mnuTep = null!;
    private ToolStripMenuItem mnuThoat = null!;
    private ToolStripMenuItem mnuDuLieu = null!;
    private ToolStripMenuItem mnuQuanLyKhoa = null!;
    private ToolStripMenuItem mnuTimKiem = null!;
    private Label lblTieuDe = null!;
    private GroupBox grpThongTin = null!;
    private Label lblMaSV = null!;
    private TextBox txtMaSV = null!;
    private Label lblHoTen = null!;
    private TextBox txtHoTen = null!;
    private Label lblNgaySinh = null!;
    private DateTimePicker dtpNgaySinh = null!;
    private Label lblGioiTinh = null!;
    private RadioButton rdoNam = null!;
    private RadioButton rdoNu = null!;
    private Label lblKhoa = null!;
    private ComboBox cboKhoa = null!;
    private Button btnThemKhoa = null!;
    private Label lblDiemTB = null!;
    private TextBox txtDiemTB = null!;
    private Button btnThem = null!;
    private Button btnSua = null!;
    private Button btnXoa = null!;
    private Button btnLamMoi = null!;
    private DataGridView dgvSinhVien = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel lblTrangThai = null!;
    private ToolStripStatusLabel lblKhoangTrong = null!;
    private ToolStripStatusLabel lblTongSo = null!;
}
