namespace DoAn1
{
    partial class NhanVien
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
            dgvDanhSachThe = new DataGridView();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            btnXem = new Button();
            lblMaThe = new Label();
            txtMaThe = new TextBox();
            lblMaSoBHXH = new Label();
            txtMaSoBHXH = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblKCB = new Label();
            txtKCB = new TextBox();
            lblNgayBD = new Label();
            dtpNgayBatDau = new DateTimePicker();
            lblNgayKT = new Label();
            dtpNgayKetThuc = new DateTimePicker();
            btnCapMoi = new Button();
            btnGiaHan = new Button();
            btnCapLai = new Button();
            btnXoa = new Button();
            btnInThe = new Button();
            btnreturn = new Button();
            btnXemHoaDon = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachThe).BeginInit();
            SuspendLayout();
            // 
            // dgvDanhSachThe
            // 
            dgvDanhSachThe.AllowUserToAddRows = false;
            dgvDanhSachThe.BackgroundColor = Color.White;
            dgvDanhSachThe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDanhSachThe.Location = new Point(20, 70);
            dgvDanhSachThe.Name = "dgvDanhSachThe";
            dgvDanhSachThe.RowHeadersWidth = 51;
            dgvDanhSachThe.Size = new Size(940, 280);
            dgvDanhSachThe.TabIndex = 0;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(20, 20);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(300, 27);
            txtTimKiem.TabIndex = 1;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(340, 20);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(100, 30);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // btnXem
            // 
            btnXem.Location = new Point(460, 20);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(100, 30);
            btnXem.TabIndex = 3;
            btnXem.Text = "Làm mới";
            btnXem.UseVisualStyleBackColor = true;
            // 
            // lblMaThe
            // 
            lblMaThe.AutoSize = true;
            lblMaThe.Location = new Point(20, 380);
            lblMaThe.Name = "lblMaThe";
            lblMaThe.Size = new Size(101, 20);
            lblMaThe.TabIndex = 4;
            lblMaThe.Text = "Mã Thẻ BHYT:";
            // 
            // txtMaThe
            // 
            txtMaThe.Location = new Point(140, 377);
            txtMaThe.Name = "txtMaThe";
            txtMaThe.Size = new Size(250, 27);
            txtMaThe.TabIndex = 5;
            // 
            // lblMaSoBHXH
            // 
            lblMaSoBHXH.AutoSize = true;
            lblMaSoBHXH.Location = new Point(20, 430);
            lblMaSoBHXH.Name = "lblMaSoBHXH";
            lblMaSoBHXH.Size = new Size(98, 20);
            lblMaSoBHXH.TabIndex = 6;
            lblMaSoBHXH.Text = "Mã Số BHXH:";
            // 
            // txtMaSoBHXH
            // 
            txtMaSoBHXH.Location = new Point(140, 427);
            txtMaSoBHXH.Name = "txtMaSoBHXH";
            txtMaSoBHXH.Size = new Size(250, 27);
            txtMaSoBHXH.TabIndex = 7;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(20, 480);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(116, 20);
            lblHoTen.TabIndex = 8;
            lblHoTen.Text = "Họ Tên Chủ Thẻ:";
            // 
            // txtHoTen
            // 
            txtHoTen.BackColor = Color.LightGray;
            txtHoTen.Location = new Point(140, 477);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.ReadOnly = true;
            txtHoTen.Size = new Size(250, 27);
            txtHoTen.TabIndex = 9;
            // 
            // lblKCB
            // 
            lblKCB.AutoSize = true;
            lblKCB.Location = new Point(450, 380);
            lblKCB.Name = "lblKCB";
            lblKCB.Size = new Size(66, 20);
            lblKCB.TabIndex = 10;
            lblKCB.Text = "Nơi KCB:";
            // 
            // txtKCB
            // 
            txtKCB.Location = new Point(570, 377);
            txtKCB.Name = "txtKCB";
            txtKCB.Size = new Size(200, 27);
            txtKCB.TabIndex = 11;
            // 
            // lblNgayBD
            // 
            lblNgayBD.AutoSize = true;
            lblNgayBD.Location = new Point(450, 430);
            lblNgayBD.Name = "lblNgayBD";
            lblNgayBD.Size = new Size(104, 20);
            lblNgayBD.TabIndex = 12;
            lblNgayBD.Text = "Ngày Bắt Đầu:";
            // 
            // dtpNgayBatDau
            // 
            dtpNgayBatDau.Format = DateTimePickerFormat.Short;
            dtpNgayBatDau.Location = new Point(570, 427);
            dtpNgayBatDau.Name = "dtpNgayBatDau";
            dtpNgayBatDau.Size = new Size(200, 27);
            dtpNgayBatDau.TabIndex = 13;
            // 
            // lblNgayKT
            // 
            lblNgayKT.AutoSize = true;
            lblNgayKT.Location = new Point(450, 480);
            lblNgayKT.Name = "lblNgayKT";
            lblNgayKT.Size = new Size(108, 20);
            lblNgayKT.TabIndex = 14;
            lblNgayKT.Text = "Ngày Kết Thúc:";
            // 
            // dtpNgayKetThuc
            // 
            dtpNgayKetThuc.Format = DateTimePickerFormat.Short;
            dtpNgayKetThuc.Location = new Point(570, 477);
            dtpNgayKetThuc.Name = "dtpNgayKetThuc";
            dtpNgayKetThuc.Size = new Size(200, 27);
            dtpNgayKetThuc.TabIndex = 15;
            // 
            // btnCapMoi
            // 
            btnCapMoi.BackColor = Color.FromArgb(46, 204, 113);
            btnCapMoi.FlatAppearance.BorderSize = 0;
            btnCapMoi.FlatStyle = FlatStyle.Flat;
            btnCapMoi.ForeColor = Color.White;
            btnCapMoi.Location = new Point(12, 534);
            btnCapMoi.Name = "btnCapMoi";
            btnCapMoi.Size = new Size(120, 45);
            btnCapMoi.TabIndex = 16;
            btnCapMoi.Text = " Cấp Mới";
            btnCapMoi.UseVisualStyleBackColor = false;
            btnCapMoi.Click += btnCapMoi_Click_1;
            // 
            // btnGiaHan
            // 
            btnGiaHan.BackColor = Color.FromArgb(241, 196, 15);
            btnGiaHan.FlatAppearance.BorderSize = 0;
            btnGiaHan.FlatStyle = FlatStyle.Flat;
            btnGiaHan.ForeColor = Color.Black;
            btnGiaHan.Location = new Point(154, 534);
            btnGiaHan.Name = "btnGiaHan";
            btnGiaHan.Size = new Size(120, 45);
            btnGiaHan.TabIndex = 17;
            btnGiaHan.Text = " Gia Hạn";
            btnGiaHan.UseVisualStyleBackColor = false;
            // 
            // btnCapLai
            // 
            btnCapLai.BackColor = Color.FromArgb(52, 152, 219);
            btnCapLai.FlatAppearance.BorderSize = 0;
            btnCapLai.FlatStyle = FlatStyle.Flat;
            btnCapLai.ForeColor = Color.White;
            btnCapLai.Location = new Point(290, 534);
            btnCapLai.Name = "btnCapLai";
            btnCapLai.Size = new Size(150, 45);
            btnCapLai.TabIndex = 18;
            btnCapLai.Text = " Đổi KCB/Cấp Lại";
            btnCapLai.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(231, 76, 60);
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(585, 534);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(100, 45);
            btnXoa.TabIndex = 19;
            btnXoa.Text = " Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnInThe
            // 
            btnInThe.BackColor = Color.FromArgb(155, 89, 182);
            btnInThe.FlatAppearance.BorderSize = 0;
            btnInThe.FlatStyle = FlatStyle.Flat;
            btnInThe.ForeColor = Color.White;
            btnInThe.Location = new Point(450, 534);
            btnInThe.Name = "btnInThe";
            btnInThe.Size = new Size(120, 45);
            btnInThe.TabIndex = 20;
            btnInThe.Text = "In Thẻ";
            btnInThe.UseVisualStyleBackColor = false;
            // 
            // btnreturn
            // 
            btnreturn.Location = new Point(703, 534);
            btnreturn.Name = "btnreturn";
            btnreturn.Size = new Size(120, 45);
            btnreturn.TabIndex = 21;
            btnreturn.Text = "Trở về";
            btnreturn.UseVisualStyleBackColor = true;
            btnreturn.Click += btnreturn_Click;
            // 
            // btnXemHoaDon
            // 
            btnXemHoaDon.BackColor = Color.MediumAquamarine;
            btnXemHoaDon.Location = new Point(840, 534);
            btnXemHoaDon.Name = "btnXemHoaDon";
            btnXemHoaDon.Size = new Size(120, 45);
            btnXemHoaDon.TabIndex = 22;
            btnXemHoaDon.Text = "Xem Hóa Đơn";
            btnXemHoaDon.UseVisualStyleBackColor = false;
            // 
            // NhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 591);
            Controls.Add(btnXemHoaDon);
            Controls.Add(btnreturn);
            Controls.Add(btnInThe);
            Controls.Add(btnXoa);
            Controls.Add(btnCapLai);
            Controls.Add(btnGiaHan);
            Controls.Add(btnCapMoi);
            Controls.Add(dtpNgayKetThuc);
            Controls.Add(lblNgayKT);
            Controls.Add(dtpNgayBatDau);
            Controls.Add(lblNgayBD);
            Controls.Add(txtKCB);
            Controls.Add(lblKCB);
            Controls.Add(txtHoTen);
            Controls.Add(lblHoTen);
            Controls.Add(txtMaSoBHXH);
            Controls.Add(lblMaSoBHXH);
            Controls.Add(txtMaThe);
            Controls.Add(lblMaThe);
            Controls.Add(btnXem);
            Controls.Add(btnTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(dgvDanhSachThe);
            Name = "NhanVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nhân Viên - Quản Lý Thẻ BHYT";
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachThe).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDanhSachThe;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.Label lblMaThe;
        private System.Windows.Forms.TextBox txtMaThe;
        private System.Windows.Forms.Label lblMaSoBHXH;
        private System.Windows.Forms.TextBox txtMaSoBHXH;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblKCB;
        private System.Windows.Forms.TextBox txtKCB;
        private System.Windows.Forms.Label lblNgayBD;
        private System.Windows.Forms.DateTimePicker dtpNgayBatDau;
        private System.Windows.Forms.Label lblNgayKT;
        private System.Windows.Forms.DateTimePicker dtpNgayKetThuc;
        private System.Windows.Forms.Button btnCapMoi;
        private System.Windows.Forms.Button btnGiaHan;
        private System.Windows.Forms.Button btnCapLai;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnInThe;
        private Button btnreturn;
        private Button btnXemHoaDon;
    }
}