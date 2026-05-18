namespace DoAn1
{
    partial class FormHoaDon
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMaPhieu;
        private System.Windows.Forms.Label lblTenKhachHang;
        private System.Windows.Forms.Label lblMaThe;
        private System.Windows.Forms.Label lblSoThang;
        private System.Windows.Forms.Label lblNgayLap;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Button btnDong;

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
            panelHeader = new Panel();
            lblTitle = new Label();
            lblMaPhieu = new Label();
            lblTenKhachHang = new Label();
            lblMaThe = new Label();
            lblSoThang = new Label();
            lblNgayLap = new Label();
            lblNhanVien = new Label();
            lblTongTien = new Label();
            btnDong = new Button();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(41, 128, 185);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Margin = new Padding(4, 5, 4, 5);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(645, 92);
            panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(645, 92);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "HÓA ĐƠN PHIẾU THU BHYT";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMaPhieu
            // 
            lblMaPhieu.AutoSize = true;
            lblMaPhieu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMaPhieu.ForeColor = Color.FromArgb(41, 128, 185);
            lblMaPhieu.Location = new Point(53, 131);
            lblMaPhieu.Margin = new Padding(4, 0, 4, 0);
            lblMaPhieu.Name = "lblMaPhieu";
            lblMaPhieu.Size = new Size(149, 25);
            lblMaPhieu.TabIndex = 1;
            lblMaPhieu.Text = "MÃ HÓA ĐƠN: ";
            // 
            // lblTenKhachHang
            // 
            lblTenKhachHang.AutoSize = true;
            lblTenKhachHang.Font = new Font("Segoe UI", 10F);
            lblTenKhachHang.Location = new Point(53, 192);
            lblTenKhachHang.Margin = new Padding(4, 0, 4, 0);
            lblTenKhachHang.Name = "lblTenKhachHang";
            lblTenKhachHang.Size = new Size(110, 23);
            lblTenKhachHang.TabIndex = 2;
            lblTenKhachHang.Text = "Khách hàng: ";
            // 
            // lblMaThe
            // 
            lblMaThe.AutoSize = true;
            lblMaThe.Font = new Font("Segoe UI", 10F);
            lblMaThe.Location = new Point(53, 254);
            lblMaThe.Margin = new Padding(4, 0, 4, 0);
            lblMaThe.Name = "lblMaThe";
            lblMaThe.Size = new Size(148, 23);
            lblMaThe.TabIndex = 3;
            lblMaThe.Text = "Áp dụng cho thẻ: ";
            // 
            // lblSoThang
            // 
            lblSoThang.AutoSize = true;
            lblSoThang.Font = new Font("Segoe UI", 10F);
            lblSoThang.Location = new Point(53, 315);
            lblSoThang.Margin = new Padding(4, 0, 4, 0);
            lblSoThang.Name = "lblSoThang";
            lblSoThang.Size = new Size(133, 23);
            lblSoThang.TabIndex = 4;
            lblSoThang.Text = "Số tháng đóng: ";
            // 
            // lblNgayLap
            // 
            lblNgayLap.AutoSize = true;
            lblNgayLap.Font = new Font("Segoe UI", 10F);
            lblNgayLap.Location = new Point(53, 377);
            lblNgayLap.Margin = new Padding(4, 0, 4, 0);
            lblNgayLap.Name = "lblNgayLap";
            lblNgayLap.Size = new Size(124, 23);
            lblNgayLap.TabIndex = 5;
            lblNgayLap.Text = "Ngày thu tiền: ";
            // 
            // lblNhanVien
            // 
            lblNhanVien.AutoSize = true;
            lblNhanVien.Font = new Font("Segoe UI", 10F);
            lblNhanVien.Location = new Point(53, 447);
            lblNhanVien.Margin = new Padding(4, 0, 4, 0);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(173, 23);
            lblNhanVien.TabIndex = 6;
            lblNhanVien.Text = "Nhân viên lập phiếu: ";
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.Crimson;
            lblTongTien.Location = new Point(53, 515);
            lblTongTien.Margin = new Padding(4, 0, 4, 0);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(201, 28);
            lblTongTien.TabIndex = 7;
            lblTongTien.Text = "Tổng tiền thực thu: ";
            // 
            // btnDong
            // 
            btnDong.BackColor = Color.FromArgb(149, 165, 166);
            btnDong.Cursor = Cursors.Hand;
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDong.ForeColor = Color.White;
            btnDong.Location = new Point(233, 600);
            btnDong.Margin = new Padding(4, 5, 4, 5);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(173, 54);
            btnDong.TabIndex = 8;
            btnDong.Text = "ĐÓNG LẠI";
            btnDong.UseVisualStyleBackColor = false;
            // 
            // FormHoaDon
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(645, 694);
            Controls.Add(btnDong);
            Controls.Add(lblTongTien);
            Controls.Add(lblNhanVien);
            Controls.Add(lblNgayLap);
            Controls.Add(lblSoThang);
            Controls.Add(lblMaThe);
            Controls.Add(lblTenKhachHang);
            Controls.Add(lblMaPhieu);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormHoaDon";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chi Tiết Hóa Đơn Phiếu Thu";
            panelHeader.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
    }
}