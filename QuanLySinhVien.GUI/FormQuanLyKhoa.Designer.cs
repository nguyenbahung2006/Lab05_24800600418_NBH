namespace QuanLySinhVien.GUI;

partial class FormQuanLyKhoa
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
        lblTieuDe = new Label();
        grpThongTin = new GroupBox();
        lblTenKhoa = new Label();
        txtTenKhoa = new TextBox();
        lblNamThanhLap = new Label();
        nudNamThanhLap = new NumericUpDown();
        chkChuaRoNam = new CheckBox();
        lblTongSoGV = new Label();
        nudTongSoGV = new NumericUpDown();
        chkChuaRoGV = new CheckBox();
        btnThem = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        btnLamMoi = new Button();
        dgvKhoa = new DataGridView();
        statusStrip = new StatusStrip();
        lblTrangThai = new ToolStripStatusLabel();
        lblKhoangTrong = new ToolStripStatusLabel();
        lblTongSo = new ToolStripStatusLabel();

        grpThongTin.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudNamThanhLap).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudTongSoGV).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvKhoa).BeginInit();
        statusStrip.SuspendLayout();
        SuspendLayout();

        // lblTieuDe
        lblTieuDe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(11, 61, 145);
        lblTieuDe.Location = new Point(12, 12);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(936, 36);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "QUẢN LÝ KHOA";
        lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;

        // grpThongTin
        grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        grpThongTin.Controls.Add(lblTenKhoa);
        grpThongTin.Controls.Add(txtTenKhoa);
        grpThongTin.Controls.Add(lblNamThanhLap);
        grpThongTin.Controls.Add(nudNamThanhLap);
        grpThongTin.Controls.Add(chkChuaRoNam);
        grpThongTin.Controls.Add(lblTongSoGV);
        grpThongTin.Controls.Add(nudTongSoGV);
        grpThongTin.Controls.Add(chkChuaRoGV);
        grpThongTin.Controls.Add(btnThem);
        grpThongTin.Controls.Add(btnSua);
        grpThongTin.Controls.Add(btnXoa);
        grpThongTin.Controls.Add(btnLamMoi);
        grpThongTin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpThongTin.Location = new Point(16, 58);
        grpThongTin.Name = "grpThongTin";
        grpThongTin.Size = new Size(344, 412);
        grpThongTin.TabIndex = 1;
        grpThongTin.TabStop = false;
        grpThongTin.Text = "Thông Tin Khoa";

        // lblTenKhoa
        lblTenKhoa.AutoSize = true;
        lblTenKhoa.Font = new Font("Segoe UI", 9.5F);
        lblTenKhoa.Location = new Point(16, 36);
        lblTenKhoa.Name = "lblTenKhoa";
        lblTenKhoa.Size = new Size(76, 21);
        lblTenKhoa.TabIndex = 0;
        lblTenKhoa.Text = "Tên Khoa:";

        // txtTenKhoa
        txtTenKhoa.Font = new Font("Segoe UI", 9.5F);
        txtTenKhoa.Location = new Point(16, 62);
        txtTenKhoa.Name = "txtTenKhoa";
        txtTenKhoa.Size = new Size(310, 28);
        txtTenKhoa.TabIndex = 1;

        // lblNamThanhLap
        lblNamThanhLap.AutoSize = true;
        lblNamThanhLap.Font = new Font("Segoe UI", 9.5F);
        lblNamThanhLap.Location = new Point(16, 108);
        lblNamThanhLap.Name = "lblNamThanhLap";
        lblNamThanhLap.Size = new Size(110, 21);
        lblNamThanhLap.TabIndex = 2;
        lblNamThanhLap.Text = "Năm thành lập:";

        // nudNamThanhLap
        nudNamThanhLap.Font = new Font("Segoe UI", 9.5F);
        nudNamThanhLap.Location = new Point(16, 134);
        nudNamThanhLap.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
        nudNamThanhLap.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
        nudNamThanhLap.Name = "nudNamThanhLap";
        nudNamThanhLap.Size = new Size(190, 28);
        nudNamThanhLap.TabIndex = 3;
        nudNamThanhLap.Value = new decimal(new int[] { 2000, 0, 0, 0 });

        // chkChuaRoNam
        chkChuaRoNam.AutoSize = true;
        chkChuaRoNam.Font = new Font("Segoe UI", 9.5F);
        chkChuaRoNam.Location = new Point(220, 136);
        chkChuaRoNam.Name = "chkChuaRoNam";
        chkChuaRoNam.Size = new Size(88, 25);
        chkChuaRoNam.TabIndex = 4;
        chkChuaRoNam.Text = "Chưa rõ";
        chkChuaRoNam.UseVisualStyleBackColor = true;
        chkChuaRoNam.CheckedChanged += chkChuaRoNam_CheckedChanged;

        // lblTongSoGV
        lblTongSoGV.AutoSize = true;
        lblTongSoGV.Font = new Font("Segoe UI", 9.5F);
        lblTongSoGV.Location = new Point(16, 180);
        lblTongSoGV.Name = "lblTongSoGV";
        lblTongSoGV.Size = new Size(146, 21);
        lblTongSoGV.TabIndex = 5;
        lblTongSoGV.Text = "Tổng số Giảng viên:";

        // nudTongSoGV
        nudTongSoGV.Font = new Font("Segoe UI", 9.5F);
        nudTongSoGV.Location = new Point(16, 206);
        nudTongSoGV.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        nudTongSoGV.Name = "nudTongSoGV";
        nudTongSoGV.Size = new Size(190, 28);
        nudTongSoGV.TabIndex = 6;

        // chkChuaRoGV
        chkChuaRoGV.AutoSize = true;
        chkChuaRoGV.Font = new Font("Segoe UI", 9.5F);
        chkChuaRoGV.Location = new Point(220, 208);
        chkChuaRoGV.Name = "chkChuaRoGV";
        chkChuaRoGV.Size = new Size(88, 25);
        chkChuaRoGV.TabIndex = 7;
        chkChuaRoGV.Text = "Chưa rõ";
        chkChuaRoGV.UseVisualStyleBackColor = true;
        chkChuaRoGV.CheckedChanged += chkChuaRoGV_CheckedChanged;

        // btnThem
        btnThem.BackColor = Color.FromArgb(25, 135, 84);
        btnThem.FlatAppearance.BorderSize = 0;
        btnThem.FlatStyle = FlatStyle.Flat;
        btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnThem.ForeColor = Color.White;
        btnThem.Location = new Point(16, 266);
        btnThem.Name = "btnThem";
        btnThem.Size = new Size(150, 38);
        btnThem.TabIndex = 8;
        btnThem.Text = "+ Thêm";
        btnThem.UseVisualStyleBackColor = false;
        btnThem.Click += btnThem_Click;

        // btnSua
        btnSua.BackColor = Color.FromArgb(13, 110, 253);
        btnSua.FlatAppearance.BorderSize = 0;
        btnSua.FlatStyle = FlatStyle.Flat;
        btnSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSua.ForeColor = Color.White;
        btnSua.Location = new Point(176, 266);
        btnSua.Name = "btnSua";
        btnSua.Size = new Size(150, 38);
        btnSua.TabIndex = 9;
        btnSua.Text = "Sửa";
        btnSua.UseVisualStyleBackColor = false;
        btnSua.Click += btnSua_Click;

        // btnXoa
        btnXoa.BackColor = Color.FromArgb(220, 53, 69);
        btnXoa.FlatAppearance.BorderSize = 0;
        btnXoa.FlatStyle = FlatStyle.Flat;
        btnXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnXoa.ForeColor = Color.White;
        btnXoa.Location = new Point(16, 316);
        btnXoa.Name = "btnXoa";
        btnXoa.Size = new Size(150, 38);
        btnXoa.TabIndex = 10;
        btnXoa.Text = "Xóa";
        btnXoa.UseVisualStyleBackColor = false;
        btnXoa.Click += btnXoa_Click;

        // btnLamMoi
        btnLamMoi.BackColor = Color.FromArgb(108, 117, 125);
        btnLamMoi.FlatAppearance.BorderSize = 0;
        btnLamMoi.FlatStyle = FlatStyle.Flat;
        btnLamMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLamMoi.ForeColor = Color.White;
        btnLamMoi.Location = new Point(176, 316);
        btnLamMoi.Name = "btnLamMoi";
        btnLamMoi.Size = new Size(150, 38);
        btnLamMoi.TabIndex = 11;
        btnLamMoi.Text = "Làm mới";
        btnLamMoi.UseVisualStyleBackColor = false;
        btnLamMoi.Click += btnLamMoi_Click;

        // dgvKhoa
        dgvKhoa.AllowUserToAddRows = false;
        dgvKhoa.AllowUserToDeleteRows = false;
        dgvKhoa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvKhoa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvKhoa.BackgroundColor = Color.White;
        dgvKhoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvKhoa.Location = new Point(374, 66);
        dgvKhoa.MultiSelect = false;
        dgvKhoa.Name = "dgvKhoa";
        dgvKhoa.ReadOnly = true;
        dgvKhoa.RowHeadersVisible = false;
        dgvKhoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvKhoa.Size = new Size(570, 404);
        dgvKhoa.TabIndex = 2;
        dgvKhoa.CellClick += dgvKhoa_CellClick;
        dgvKhoa.CellFormatting += dgvKhoa_CellFormatting;

        // statusStrip
        statusStrip.Items.AddRange(new ToolStripItem[] { lblTrangThai, lblKhoangTrong, lblTongSo });
        statusStrip.Location = new Point(0, 482);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(960, 26);
        statusStrip.TabIndex = 3;

        // lblTrangThai
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(68, 20);
        lblTrangThai.Text = "Sẵn sàng";

        // lblKhoangTrong
        lblKhoangTrong.Name = "lblKhoangTrong";
        lblKhoangTrong.Size = new Size(766, 20);
        lblKhoangTrong.Spring = true;

        // lblTongSo
        lblTongSo.Name = "lblTongSo";
        lblTongSo.Size = new Size(110, 20);
        lblTongSo.Text = "Tổng số Khoa: 0";

        // FormQuanLyKhoa
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(960, 508);
        Controls.Add(dgvKhoa);
        Controls.Add(grpThongTin);
        Controls.Add(lblTieuDe);
        Controls.Add(statusStrip);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(820, 460);
        Name = "FormQuanLyKhoa";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quản lý Khoa";
        Load += FormQuanLyKhoa_Load;

        grpThongTin.ResumeLayout(false);
        grpThongTin.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudNamThanhLap).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudTongSoGV).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvKhoa).EndInit();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTieuDe = null!;
    private GroupBox grpThongTin = null!;
    private Label lblTenKhoa = null!;
    private TextBox txtTenKhoa = null!;
    private Label lblNamThanhLap = null!;
    private NumericUpDown nudNamThanhLap = null!;
    private CheckBox chkChuaRoNam = null!;
    private Label lblTongSoGV = null!;
    private NumericUpDown nudTongSoGV = null!;
    private CheckBox chkChuaRoGV = null!;
    private Button btnThem = null!;
    private Button btnSua = null!;
    private Button btnXoa = null!;
    private Button btnLamMoi = null!;
    private DataGridView dgvKhoa = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel lblTrangThai = null!;
    private ToolStripStatusLabel lblKhoangTrong = null!;
    private ToolStripStatusLabel lblTongSo = null!;
}
