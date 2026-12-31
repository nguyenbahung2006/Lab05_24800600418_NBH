namespace QuanLySinhVien.GUI;

partial class FormThemKhoa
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
        lblTenKhoa = new Label();
        txtTenKhoa = new TextBox();
        btnLuu = new Button();
        btnHuy = new Button();
        SuspendLayout();

        // lblTenKhoa
        lblTenKhoa.AutoSize = true;
        lblTenKhoa.Location = new Point(20, 24);
        lblTenKhoa.Name = "lblTenKhoa";
        lblTenKhoa.Size = new Size(76, 21);
        lblTenKhoa.TabIndex = 0;
        lblTenKhoa.Text = "Tên Khoa:";

        // txtTenKhoa
        txtTenKhoa.Location = new Point(20, 50);
        txtTenKhoa.Name = "txtTenKhoa";
        txtTenKhoa.PlaceholderText = "Nhập tên khoa mới...";
        txtTenKhoa.Size = new Size(340, 28);
        txtTenKhoa.TabIndex = 1;

        // btnLuu
        btnLuu.BackColor = Color.FromArgb(25, 135, 84);
        btnLuu.FlatAppearance.BorderSize = 0;
        btnLuu.FlatStyle = FlatStyle.Flat;
        btnLuu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLuu.ForeColor = Color.White;
        btnLuu.Location = new Point(176, 98);
        btnLuu.Name = "btnLuu";
        btnLuu.Size = new Size(88, 34);
        btnLuu.TabIndex = 2;
        btnLuu.Text = "Lưu";
        btnLuu.UseVisualStyleBackColor = false;
        btnLuu.Click += btnLuu_Click;

        // btnHuy
        btnHuy.BackColor = Color.FromArgb(108, 117, 125);
        btnHuy.DialogResult = DialogResult.Cancel;
        btnHuy.FlatAppearance.BorderSize = 0;
        btnHuy.FlatStyle = FlatStyle.Flat;
        btnHuy.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnHuy.ForeColor = Color.White;
        btnHuy.Location = new Point(272, 98);
        btnHuy.Name = "btnHuy";
        btnHuy.Size = new Size(88, 34);
        btnHuy.TabIndex = 3;
        btnHuy.Text = "Hủy";
        btnHuy.UseVisualStyleBackColor = false;

        // FormThemKhoa
        AcceptButton = btnLuu;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnHuy;
        ClientSize = new Size(380, 150);
        Controls.Add(btnHuy);
        Controls.Add(btnLuu);
        Controls.Add(txtTenKhoa);
        Controls.Add(lblTenKhoa);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormThemKhoa";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thêm Khoa Mới";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTenKhoa = null!;
    private TextBox txtTenKhoa = null!;
    private Button btnLuu = null!;
    private Button btnHuy = null!;
}
