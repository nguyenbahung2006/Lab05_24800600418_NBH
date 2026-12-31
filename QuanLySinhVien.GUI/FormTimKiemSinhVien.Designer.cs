namespace QuanLySinhVien.GUI;

partial class FormTimKiemSinhVien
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
        grpBoLoc = new GroupBox();
        lblTuKhoa = new Label();
        txtTuKhoa = new TextBox();
        lblKhoa = new Label();
        cboKhoa = new ComboBox();
        lblDiemTu = new Label();
        nudDiemTu = new NumericUpDown();
        lblDiemDen = new Label();
        nudDiemDen = new NumericUpDown();
        chkBaoGomChuaCoDiem = new CheckBox();
        btnXoaBoLoc = new Button();
        lblKetQua = new Label();
        dgvKetQua = new DataGridView();

        grpBoLoc.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudDiemTu).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudDiemDen).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
        SuspendLayout();

        // lblTieuDe
        lblTieuDe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(11, 61, 145);
        lblTieuDe.Location = new Point(12, 12);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(936, 36);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "TRA CỨU SINH VIÊN";
        lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;

        // grpBoLoc
        grpBoLoc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpBoLoc.Controls.Add(lblTuKhoa);
        grpBoLoc.Controls.Add(txtTuKhoa);
        grpBoLoc.Controls.Add(lblKhoa);
        grpBoLoc.Controls.Add(cboKhoa);
        grpBoLoc.Controls.Add(lblDiemTu);
        grpBoLoc.Controls.Add(nudDiemTu);
        grpBoLoc.Controls.Add(lblDiemDen);
        grpBoLoc.Controls.Add(nudDiemDen);
        grpBoLoc.Controls.Add(chkBaoGomChuaCoDiem);
        grpBoLoc.Controls.Add(btnXoaBoLoc);
        grpBoLoc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpBoLoc.Location = new Point(16, 56);
        grpBoLoc.Name = "grpBoLoc";
        grpBoLoc.Size = new Size(928, 124);
        grpBoLoc.TabIndex = 1;
        grpBoLoc.TabStop = false;
        grpBoLoc.Text = "Bộ Lọc Tìm Kiếm";

        // lblTuKhoa
        lblTuKhoa.AutoSize = true;
        lblTuKhoa.Font = new Font("Segoe UI", 9.5F);
        lblTuKhoa.Location = new Point(16, 34);
        lblTuKhoa.Name = "lblTuKhoa";
        lblTuKhoa.Size = new Size(69, 21);
        lblTuKhoa.TabIndex = 0;
        lblTuKhoa.Text = "Từ khóa:";

        // txtTuKhoa
        txtTuKhoa.Font = new Font("Segoe UI", 9.5F);
        txtTuKhoa.Location = new Point(92, 31);
        txtTuKhoa.Name = "txtTuKhoa";
        txtTuKhoa.PlaceholderText = "Nhập Mã SV hoặc Họ tên...";
        txtTuKhoa.Size = new Size(340, 28);
        txtTuKhoa.TabIndex = 1;
        txtTuKhoa.TextChanged += BoLoc_Changed;

        // lblKhoa
        lblKhoa.AutoSize = true;
        lblKhoa.Font = new Font("Segoe UI", 9.5F);
        lblKhoa.Location = new Point(458, 34);
        lblKhoa.Name = "lblKhoa";
        lblKhoa.Size = new Size(46, 21);
        lblKhoa.TabIndex = 2;
        lblKhoa.Text = "Khoa:";

        // cboKhoa
        cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKhoa.Font = new Font("Segoe UI", 9.5F);
        cboKhoa.FormattingEnabled = true;
        cboKhoa.Location = new Point(512, 30);
        cboKhoa.Name = "cboKhoa";
        cboKhoa.Size = new Size(256, 29);
        cboKhoa.TabIndex = 3;
        cboKhoa.SelectedIndexChanged += BoLoc_Changed;

        // lblDiemTu
        lblDiemTu.AutoSize = true;
        lblDiemTu.Font = new Font("Segoe UI", 9.5F);
        lblDiemTu.Location = new Point(16, 78);
        lblDiemTu.Name = "lblDiemTu";
        lblDiemTu.Size = new Size(88, 21);
        lblDiemTu.TabIndex = 4;
        lblDiemTu.Text = "Điểm TB từ:";

        // nudDiemTu
        nudDiemTu.DecimalPlaces = 1;
        nudDiemTu.Font = new Font("Segoe UI", 9.5F);
        nudDiemTu.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        nudDiemTu.Location = new Point(112, 75);
        nudDiemTu.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
        nudDiemTu.Name = "nudDiemTu";
        nudDiemTu.Size = new Size(88, 28);
        nudDiemTu.TabIndex = 5;
        nudDiemTu.ValueChanged += BoLoc_Changed;

        // lblDiemDen
        lblDiemDen.AutoSize = true;
        lblDiemDen.Font = new Font("Segoe UI", 9.5F);
        lblDiemDen.Location = new Point(214, 78);
        lblDiemDen.Name = "lblDiemDen";
        lblDiemDen.Size = new Size(37, 21);
        lblDiemDen.TabIndex = 6;
        lblDiemDen.Text = "đến:";

        // nudDiemDen
        nudDiemDen.DecimalPlaces = 1;
        nudDiemDen.Font = new Font("Segoe UI", 9.5F);
        nudDiemDen.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        nudDiemDen.Location = new Point(258, 75);
        nudDiemDen.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
        nudDiemDen.Name = "nudDiemDen";
        nudDiemDen.Size = new Size(88, 28);
        nudDiemDen.TabIndex = 7;
        nudDiemDen.Value = new decimal(new int[] { 10, 0, 0, 0 });
        nudDiemDen.ValueChanged += BoLoc_Changed;

        // chkBaoGomChuaCoDiem
        chkBaoGomChuaCoDiem.AutoSize = true;
        chkBaoGomChuaCoDiem.Checked = true;
        chkBaoGomChuaCoDiem.CheckState = CheckState.Checked;
        chkBaoGomChuaCoDiem.Font = new Font("Segoe UI", 9.5F);
        chkBaoGomChuaCoDiem.Location = new Point(374, 77);
        chkBaoGomChuaCoDiem.Name = "chkBaoGomChuaCoDiem";
        chkBaoGomChuaCoDiem.Size = new Size(216, 25);
        chkBaoGomChuaCoDiem.TabIndex = 8;
        chkBaoGomChuaCoDiem.Text = "Bao gồm SV chưa có điểm";
        chkBaoGomChuaCoDiem.UseVisualStyleBackColor = true;
        chkBaoGomChuaCoDiem.CheckedChanged += BoLoc_Changed;

        // btnXoaBoLoc
        btnXoaBoLoc.BackColor = Color.FromArgb(108, 117, 125);
        btnXoaBoLoc.FlatAppearance.BorderSize = 0;
        btnXoaBoLoc.FlatStyle = FlatStyle.Flat;
        btnXoaBoLoc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnXoaBoLoc.ForeColor = Color.White;
        btnXoaBoLoc.Location = new Point(786, 52);
        btnXoaBoLoc.Name = "btnXoaBoLoc";
        btnXoaBoLoc.Size = new Size(124, 38);
        btnXoaBoLoc.TabIndex = 9;
        btnXoaBoLoc.Text = "Xóa bộ lọc";
        btnXoaBoLoc.UseVisualStyleBackColor = false;
        btnXoaBoLoc.Click += btnXoaBoLoc_Click;

        // lblKetQua
        lblKetQua.AutoSize = true;
        lblKetQua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblKetQua.ForeColor = Color.FromArgb(11, 61, 145);
        lblKetQua.Location = new Point(16, 190);
        lblKetQua.Name = "lblKetQua";
        lblKetQua.Size = new Size(165, 21);
        lblKetQua.TabIndex = 2;
        lblKetQua.Text = "Tìm thấy: 0 sinh viên";

        // dgvKetQua
        dgvKetQua.AllowUserToAddRows = false;
        dgvKetQua.AllowUserToDeleteRows = false;
        dgvKetQua.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvKetQua.BackgroundColor = Color.White;
        dgvKetQua.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvKetQua.Location = new Point(16, 218);
        dgvKetQua.MultiSelect = false;
        dgvKetQua.Name = "dgvKetQua";
        dgvKetQua.ReadOnly = true;
        dgvKetQua.RowHeadersVisible = false;
        dgvKetQua.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvKetQua.Size = new Size(928, 304);
        dgvKetQua.TabIndex = 3;
        dgvKetQua.CellFormatting += dgvKetQua_CellFormatting;

        // FormTimKiemSinhVien
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(960, 540);
        Controls.Add(dgvKetQua);
        Controls.Add(lblKetQua);
        Controls.Add(grpBoLoc);
        Controls.Add(lblTieuDe);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(840, 480);
        Name = "FormTimKiemSinhVien";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Tra cứu Sinh viên";
        Load += FormTimKiemSinhVien_Load;

        grpBoLoc.ResumeLayout(false);
        grpBoLoc.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudDiemTu).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudDiemDen).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTieuDe = null!;
    private GroupBox grpBoLoc = null!;
    private Label lblTuKhoa = null!;
    private TextBox txtTuKhoa = null!;
    private Label lblKhoa = null!;
    private ComboBox cboKhoa = null!;
    private Label lblDiemTu = null!;
    private NumericUpDown nudDiemTu = null!;
    private Label lblDiemDen = null!;
    private NumericUpDown nudDiemDen = null!;
    private CheckBox chkBaoGomChuaCoDiem = null!;
    private Button btnXoaBoLoc = null!;
    private Label lblKetQua = null!;
    private DataGridView dgvKetQua = null!;
}
