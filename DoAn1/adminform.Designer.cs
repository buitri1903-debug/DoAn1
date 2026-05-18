namespace DoAn1
{
    partial class adminform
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();

            this.tabControlAdmin = new System.Windows.Forms.TabControl();
            this.tabNhanVien = new System.Windows.Forms.TabPage();
            this.btnLamMoiNV = new System.Windows.Forms.Button();
            this.btnXoaNV = new System.Windows.Forms.Button();
            this.btnSuaNV = new System.Windows.Forms.Button();
            this.btnThemNV = new System.Windows.Forms.Button();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtTenNV = new System.Windows.Forms.TextBox();
            this.lblTenNV = new System.Windows.Forms.Label();
            this.txtMaNV = new System.Windows.Forms.TextBox();
            this.lblMaNV = new System.Windows.Forms.Label();
            this.dgvNhanVien = new System.Windows.Forms.DataGridView();
            this.tabPhieuThu = new System.Windows.Forms.TabPage();
            this.btnMoXuatExcel = new System.Windows.Forms.Button();
            this.btnXoaPT = new System.Windows.Forms.Button();
            this.txtTrangThaiPT = new System.Windows.Forms.TextBox();
            this.lblTrangThaiPT = new System.Windows.Forms.Label();
            this.txtTongTien = new System.Windows.Forms.TextBox();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.txtSoThang = new System.Windows.Forms.TextBox();
            this.lblSoThang = new System.Windows.Forms.Label();
            this.txtMaBHXH = new System.Windows.Forms.TextBox();
            this.lblMaBHXH = new System.Windows.Forms.Label();
            this.txtMaNV_PT = new System.Windows.Forms.TextBox();
            this.lblMaNV_PT = new System.Windows.Forms.Label();
            this.txtMaPhieu = new System.Windows.Forms.TextBox();
            this.lblMaPhieu = new System.Windows.Forms.Label();
            this.dgvPhieuThu = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();

            // Khai báo cấu trúc linh kiện Tab mới cho biểu đồ thống kê
            this.tabThongKe = new System.Windows.Forms.TabPage();
            this.chartDoiTuong = new System.Windows.Forms.DataVisualization.Charting.Chart();

            this.tabControlAdmin.SuspendLayout();
            this.tabNhanVien.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).BeginInit();
            this.tabPhieuThu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuThu)).BeginInit();
            this.tabThongKe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoiTuong)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControlAdmin
            // 
            this.tabControlAdmin.Controls.Add(this.tabNhanVien);
            this.tabControlAdmin.Controls.Add(this.tabPhieuThu);
            this.tabControlAdmin.Controls.Add(this.tabThongKe); // Chèn Tab Thống Kê vào thanh điều hướng
            this.tabControlAdmin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlAdmin.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.tabControlAdmin.Location = new System.Drawing.Point(0, 0);
            this.tabControlAdmin.Name = "tabControlAdmin";
            this.tabControlAdmin.SelectedIndex = 0;
            this.tabControlAdmin.Size = new System.Drawing.Size(1000, 650);
            this.tabControlAdmin.TabIndex = 0;
            // 
            // tabNhanVien
            // 
            this.tabNhanVien.BackColor = System.Drawing.Color.White;
            this.tabNhanVien.Controls.Add(this.button1);
            this.tabNhanVien.Controls.Add(this.btnLamMoiNV);
            this.tabNhanVien.Controls.Add(this.btnXoaNV);
            this.tabNhanVien.Controls.Add(this.btnSuaNV);
            this.tabNhanVien.Controls.Add(this.btnThemNV);
            this.tabNhanVien.Controls.Add(this.txtEmail);
            this.tabNhanVien.Controls.Add(this.lblEmail);
            this.tabNhanVien.Controls.Add(this.txtDiaChi);
            this.tabNhanVien.Controls.Add(this.lblDiaChi);
            this.tabNhanVien.Controls.Add(this.txtSDT);
            this.tabNhanVien.Controls.Add(this.lblSDT);
            this.tabNhanVien.Controls.Add(this.txtTenNV);
            this.tabNhanVien.Controls.Add(this.lblTenNV);
            this.tabNhanVien.Controls.Add(this.txtMaNV);
            this.tabNhanVien.Controls.Add(this.lblMaNV);
            this.tabNhanVien.Controls.Add(this.dgvNhanVien);
            this.tabNhanVien.Location = new System.Drawing.Point(4, 32);
            this.tabNhanVien.Name = "tabNhanVien";
            this.tabNhanVien.Size = new System.Drawing.Size(992, 614);
            this.tabNhanVien.TabIndex = 0;
            this.tabNhanVien.Text = "👥 1. Quản lý Nhân viên";
            // 
            // btnLamMoiNV
            // 
            this.btnLamMoiNV.Location = new System.Drawing.Point(570, 510);
            this.btnLamMoiNV.Name = "btnLamMoiNV";
            this.btnLamMoiNV.Size = new System.Drawing.Size(130, 45);
            this.btnLamMoiNV.TabIndex = 14;
            this.btnLamMoiNV.Text = "Xóa Trắng";
            // 
            // btnXoaNV
            // 
            this.btnXoaNV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnXoaNV.ForeColor = System.Drawing.Color.White;
            this.btnXoaNV.Location = new System.Drawing.Point(420, 510);
            this.btnXoaNV.Name = "btnXoaNV";
            this.btnXoaNV.Size = new System.Drawing.Size(130, 45);
            this.btnXoaNV.TabIndex = 13;
            this.btnXoaNV.Text = "Sa Thải";
            this.btnXoaNV.UseVisualStyleBackColor = false;
            // 
            // btnSuaNV
            // 
            this.btnSuaNV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnSuaNV.ForeColor = System.Drawing.Color.White;
            this.btnSuaNV.Location = new System.Drawing.Point(270, 510);
            this.btnSuaNV.Name = "btnSuaNV";
            this.btnSuaNV.Size = new System.Drawing.Size(130, 45);
            this.btnSuaNV.TabIndex = 12;
            this.btnSuaNV.Text = " Cập Nhật";
            this.btnSuaNV.UseVisualStyleBackColor = false;
            // 
            // btnThemNV
            // 
            this.btnThemNV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnThemNV.ForeColor = System.Drawing.Color.White;
            this.btnThemNV.Location = new System.Drawing.Point(120, 510);
            this.btnThemNV.Name = "btnThemNV";
            this.btnThemNV.Size = new System.Drawing.Size(130, 45);
            this.btnThemNV.TabIndex = 11;
            this.btnThemNV.Text = " Thêm Mới";
            this.btnThemNV.UseVisualStyleBackColor = false;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(640, 377);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(300, 30);
            this.txtEmail.TabIndex = 15;
            // 
            // lblEmail
            // 
            this.lblEmail.Location = new System.Drawing.Point(480, 380);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(140, 25);
            this.lblEmail.TabIndex = 16;
            this.lblEmail.Text = "Email:";
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Location = new System.Drawing.Point(640, 327);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(300, 30);
            this.txtDiaChi.TabIndex = 17;
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.Location = new System.Drawing.Point(480, 330);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(140, 25);
            this.lblDiaChi.TabIndex = 18;
            this.lblDiaChi.Text = "Địa Chỉ:";
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(180, 430);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(250, 30);
            this.txtSDT.TabIndex = 19;
            // 
            // lblSDT
            // 
            this.lblSDT.Location = new System.Drawing.Point(30, 430);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(110, 25);
            this.lblSDT.TabIndex = 20;
            this.lblSDT.Text = "Số Điện Thoại:";
            // 
            // txtTenNV
            // 
            this.txtTenNV.Location = new System.Drawing.Point(180, 380);
            this.txtTenNV.Name = "txtTenNV";
            this.txtTenNV.Size = new System.Drawing.Size(250, 30);
            this.txtTenNV.TabIndex = 21;
            // 
            // lblTenNV
            // 
            this.lblTenNV.Location = new System.Drawing.Point(30, 380);
            this.lblTenNV.Name = "lblTenNV";
            this.lblTenNV.Size = new System.Drawing.Size(110, 25);
            this.lblTenNV.TabIndex = 22;
            this.lblTenNV.Text = "Họ và Tên:";
            // 
            // txtMaNV
            // 
            this.txtMaNV.Location = new System.Drawing.Point(180, 330);
            this.txtMaNV.Name = "txtMaNV";
            this.txtMaNV.Size = new System.Drawing.Size(250, 30);
            this.txtMaNV.TabIndex = 23;
            // 
            // lblMaNV
            // 
            this.lblMaNV.Location = new System.Drawing.Point(30, 330);
            this.lblMaNV.Name = "lblMaNV";
            this.lblMaNV.Size = new System.Drawing.Size(127, 25);
            this.lblMaNV.TabIndex = 24;
            this.lblMaNV.Text = "Mã Nhân viên:";
            // 
            // dgvNhanVien
            // 
            this.dgvNhanVien.AllowUserToAddRows = false;
            this.dgvNhanVien.BackgroundColor = System.Drawing.Color.White;
            this.dgvNhanVien.ColumnHeadersHeight = 29;
            this.dgvNhanVien.Location = new System.Drawing.Point(20, 20);
            this.dgvNhanVien.Name = "dgvNhanVien";
            this.dgvNhanVien.RowHeadersWidth = 51;
            this.dgvNhanVien.Size = new System.Drawing.Size(950, 280);
            this.dgvNhanVien.TabIndex = 0;
            // 
            // tabPhieuThu
            // 
            this.tabPhieuThu.BackColor = System.Drawing.Color.White;
            this.tabPhieuThu.Controls.Add(this.btnMoXuatExcel);
            this.tabPhieuThu.Controls.Add(this.btnXoaPT);
            this.tabPhieuThu.Controls.Add(this.txtTrangThaiPT);
            this.tabPhieuThu.Controls.Add(this.lblTrangThaiPT);
            this.tabPhieuThu.Controls.Add(this.txtTongTien);
            this.tabPhieuThu.Controls.Add(this.lblTongTien);
            this.tabPhieuThu.Controls.Add(this.txtSoThang);
            this.tabPhieuThu.Controls.Add(this.lblSoThang);
            this.tabPhieuThu.Controls.Add(this.txtMaBHXH);
            this.tabPhieuThu.Controls.Add(this.lblMaBHXH);
            this.tabPhieuThu.Controls.Add(this.txtMaNV_PT);
            this.tabPhieuThu.Controls.Add(this.lblMaNV_PT);
            this.tabPhieuThu.Controls.Add(this.txtMaPhieu);
            this.tabPhieuThu.Controls.Add(this.lblMaPhieu);
            this.tabPhieuThu.Controls.Add(this.dgvPhieuThu);
            this.tabPhieuThu.Location = new System.Drawing.Point(4, 32);
            this.tabPhieuThu.Name = "tabPhieuThu";
            this.tabPhieuThu.Size = new System.Drawing.Size(992, 614);
            this.tabPhieuThu.TabIndex = 1;
            this.tabPhieuThu.Text = "💰 2. Quản lý Phiếu thu (Tài chính)";
            // 
            // btnMoXuatExcel
            // 
            this.btnMoXuatExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.btnMoXuatExcel.ForeColor = System.Drawing.Color.White;
            this.btnMoXuatExcel.Location = new System.Drawing.Point(480, 510);
            this.btnMoXuatExcel.Name = "btnMoXuatExcel";
            this.btnMoXuatExcel.Size = new System.Drawing.Size(120, 45);
            this.btnMoXuatExcel.TabIndex = 23;
            this.btnMoXuatExcel.Text = "Xuất Excel";
            this.btnMoXuatExcel.UseVisualStyleBackColor = false;
            // 
            // btnXoaPT
            // 
            this.btnXoaPT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnXoaPT.ForeColor = System.Drawing.Color.White;
            this.btnXoaPT.Location = new System.Drawing.Point(320, 510);
            this.btnXoaPT.Name = "btnXoaPT";
            this.btnXoaPT.Size = new System.Drawing.Size(120, 45);
            this.btnXoaPT.TabIndex = 22;
            this.btnXoaPT.Text = " Hủy Phiếu";
            this.btnXoaPT.UseVisualStyleBackColor = false;
            // 
            // txtTrangThaiPT
            // 
            this.txtTrangThaiPT.Location = new System.Drawing.Point(640, 427);
            this.txtTrangThaiPT.Name = "txtTrangThaiPT";
            this.txtTrangThaiPT.Size = new System.Drawing.Size(250, 30);
            this.txtTrangThaiPT.TabIndex = 24;
            // 
            // lblTrangThaiPT
            // 
            this.lblTrangThaiPT.Location = new System.Drawing.Point(480, 430);
            this.lblTrangThaiPT.Name = "lblTrangThaiPT";
            this.lblTrangThaiPT.Size = new System.Drawing.Size(140, 25);
            this.lblTrangThaiPT.TabIndex = 25;
            this.lblTrangThaiPT.Text = "Trạng Thái:";
            // 
            // txtTongTien
            // 
            this.txtTongTien.Location = new System.Drawing.Point(640, 377);
            this.txtTongTien.Name = "txtTongTien";
            this.txtTongTien.Size = new System.Drawing.Size(250, 30);
            this.txtTongTien.TabIndex = 26;
            // 
            // lblTongTien
            // 
            this.lblTongTien.Location = new System.Drawing.Point(480, 380);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(140, 25);
            this.lblTongTien.TabIndex = 27;
            this.lblTongTien.Text = "Tổng Tiền Thu:";
            // 
            // txtSoThang
            // 
            this.txtSoThang.Location = new System.Drawing.Point(640, 327);
            this.txtSoThang.Name = "txtSoThang";
            this.txtSoThang.Size = new System.Drawing.Size(250, 30);
            this.txtSoThang.TabIndex = 28;
            // 
            // lblSoThang
            // 
            this.lblSoThang.Location = new System.Drawing.Point(480, 330);
            this.lblSoThang.Name = "lblSoThang";
            this.lblSoThang.Size = new System.Drawing.Size(140, 25);
            this.lblSoThang.TabIndex = 29;
            this.lblSoThang.Text = "Số Tháng Đóng:";
            // 
            // txtMaBHXH
            // 
            this.txtMaBHXH.Location = new System.Drawing.Point(150, 427);
            this.txtMaBHXH.Name = "txtMaBHXH";
            this.txtMaBHXH.Size = new System.Drawing.Size(250, 30);
            this.txtMaBHXH.TabIndex = 30;
            // 
            // lblMaBHXH
            // 
            this.lblMaBHXH.Location = new System.Drawing.Point(30, 430);
            this.lblMaBHXH.Name = "lblMaBHXH";
            this.lblMaBHXH.Size = new System.Drawing.Size(110, 25);
            this.lblMaBHXH.TabIndex = 31;
            this.lblMaBHXH.Text = "Mã Số BHXH:";
            // 
            // txtMaNV_PT
            // 
            this.txtMaNV_PT.Location = new System.Drawing.Point(150, 377);
            this.txtMaNV_PT.Name = "txtMaNV_PT";
            this.txtMaNV_PT.Size = new System.Drawing.Size(250, 30);
            this.txtMaNV_PT.TabIndex = 32;
            // 
            // lblMaNV_PT
            // 
            this.lblMaNV_PT.Location = new System.Drawing.Point(30, 380);
            this.lblMaNV_PT.Name = "lblMaNV_PT";
            this.lblMaNV_PT.Size = new System.Drawing.Size(110, 25);
            this.lblMaNV_PT.TabIndex = 33;
            this.lblMaNV_PT.Text = "Mã NV Lập:";
            // 
            // txtMaPhieu
            // 
            this.txtMaPhieu.Location = new System.Drawing.Point(150, 327);
            this.txtMaPhieu.Name = "txtMaPhieu";
            this.txtMaPhieu.Size = new System.Drawing.Size(250, 30);
            this.txtMaPhieu.TabIndex = 34;
            // 
            // lblMaPhieu
            // 
            this.lblMaPhieu.Location = new System.Drawing.Point(30, 330);
            this.lblMaPhieu.Name = "lblMaPhieu";
            this.lblMaPhieu.Size = new System.Drawing.Size(110, 25);
            this.lblMaPhieu.TabIndex = 35;
            this.lblMaPhieu.Text = "Mã Phiếu Thu:";
            // 
            // dgvPhieuThu
            // 
            this.dgvPhieuThu.AllowUserToAddRows = false;
            this.dgvPhieuThu.BackgroundColor = System.Drawing.Color.White;
            this.dgvPhieuThu.ColumnHeadersHeight = 29;
            this.dgvPhieuThu.Location = new System.Drawing.Point(20, 20);
            this.dgvPhieuThu.Name = "dgvPhieuThu";
            this.dgvPhieuThu.RowHeadersWidth = 51;
            this.dgvPhieuThu.Size = new System.Drawing.Size(950, 280);
            this.dgvPhieuThu.TabIndex = 0;
            // 
            // tabThongKe
            // 
            this.tabThongKe.BackColor = System.Drawing.Color.White;
            this.tabThongKe.Controls.Add(this.chartDoiTuong);
            this.tabThongKe.Location = new System.Drawing.Point(4, 32);
            this.tabThongKe.Name = "tabThongKe";
            this.tabThongKe.Padding = new System.Windows.Forms.Padding(10);
            this.tabThongKe.Size = new System.Drawing.Size(992, 614);
            this.tabThongKe.TabIndex = 2;
            this.tabThongKe.Text = "📊 3. Thống kê Đối tượng";
            // 
            // chartDoiTuong
            // 
            chartArea1.Name = "ChartArea1";
            this.chartDoiTuong.ChartAreas.Add(chartArea1);
            this.chartDoiTuong.Dock = System.Windows.Forms.DockStyle.Fill; // Đổ đầy toàn bộ diện tích Tab để biểu đồ to rộng rõ ràng
            legend1.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            legend1.Name = "Legend1";
            this.chartDoiTuong.Legends.Add(legend1);
            this.chartDoiTuong.Location = new System.Drawing.Point(10, 10);
            this.chartDoiTuong.Name = "chartDoiTuong";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie; // Định dạng hình TRÒN
            series1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            series1.Label = "#PERCENT{P1}"; // Tự hiển thị % trên các miếng bánh (Ví dụ: 35.5%)
            series1.Legend = "Legend1";
            series1.LegendText = "#VALX"; // Tự hiện tên cột chữ ở bảng chú thích bên phải
            series1.Name = "DoiTuongSeries";
            this.chartDoiTuong.Series.Add(series1);
            this.chartDoiTuong.Size = new System.Drawing.Size(972, 594);
            this.chartDoiTuong.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(722, 510);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(130, 45);
            this.button1.TabIndex = 25;
            this.button1.Text = "Trở Về ";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // adminform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.tabControlAdmin);
            this.Name = "adminform";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống Quản trị Tài chính và Nhân sự - Admin";
            this.tabControlAdmin.ResumeLayout(false);
            this.tabNhanVien.ResumeLayout(false);
            this.tabNhanVien.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).EndInit();
            this.tabPhieuThu.ResumeLayout(false);
            this.tabPhieuThu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuThu)).EndInit();
            this.tabThongKe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartDoiTuong)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlAdmin;
        private System.Windows.Forms.TabPage tabNhanVien;
        private System.Windows.Forms.DataGridView dgvNhanVien;
        private System.Windows.Forms.TabPage tabPhieuThu;
        private System.Windows.Forms.DataGridView dgvPhieuThu;

        // Bổ sung linh kiện Tab và Chart mới vào bộ điều hướng Designer
        private System.Windows.Forms.TabPage tabThongKe;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDoiTuong;

        private System.Windows.Forms.TextBox txtMaNV;
        private System.Windows.Forms.TextBox txtTenNV;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnThemNV;
        private System.Windows.Forms.Button btnSuaNV;
        private System.Windows.Forms.Button btnXoaNV;
        private System.Windows.Forms.Button btnLamMoiNV;
        private System.Windows.Forms.Label lblMaNV;
        private System.Windows.Forms.Label lblTenNV;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.Label lblEmail;

        private System.Windows.Forms.TextBox txtMaPhieu;
        private System.Windows.Forms.TextBox txtMaNV_PT;
        private System.Windows.Forms.TextBox txtMaBHXH;
        private System.Windows.Forms.TextBox txtSoThang;
        private System.Windows.Forms.TextBox txtTongTien;
        private System.Windows.Forms.TextBox txtTrangThaiPT;
        private System.Windows.Forms.Button btnXoaPT;
        private System.Windows.Forms.Button btnMoXuatExcel;
        private System.Windows.Forms.Label lblMaPhieu;
        private System.Windows.Forms.Label lblMaNV_PT;
        private System.Windows.Forms.Label lblMaBHXH;
        private System.Windows.Forms.Label lblSoThang;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Label lblTrangThaiPT;
        private Button button1;
    }
}