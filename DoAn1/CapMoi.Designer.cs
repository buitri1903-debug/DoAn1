namespace DoAn1
{
    partial class CapMoi
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblMaSoBHXH;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.Label lblCCCD;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.Label lblLoaiDT;
        private System.Windows.Forms.Label lblKCB;
        private System.Windows.Forms.Label lblNgayBatDau;
        private System.Windows.Forms.Label lblNgayKetThuc;
        private System.Windows.Forms.Label lblMaThe;

        private System.Windows.Forms.TextBox txtMaSoBHXH;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.TextBox txtCCCD;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.ComboBox cboGioiTinh;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.ComboBox cboLoaiDT;
        private System.Windows.Forms.TextBox txtKCB;
        private System.Windows.Forms.DateTimePicker dtpNgayBatDau;
        private System.Windows.Forms.DateTimePicker dtpNgayKetThuc;
        private System.Windows.Forms.TextBox txtMaThe;

        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblMaSoBHXH = new Label();
            lblHoTen = new Label();
            lblCCCD = new Label();
            lblNgaySinh = new Label();
            lblGioiTinh = new Label();
            lblDiaChi = new Label();
            lblLoaiDT = new Label();
            lblKCB = new Label();
            lblNgayBatDau = new Label();
            lblNgayKetThuc = new Label();
            lblMaThe = new Label();
            txtMaSoBHXH = new TextBox();
            txtHoTen = new TextBox();
            txtCCCD = new TextBox();
            dtpNgaySinh = new DateTimePicker();
            cboGioiTinh = new ComboBox();
            txtDiaChi = new TextBox();
            cboLoaiDT = new ComboBox();
            txtKCB = new TextBox();
            dtpNgayBatDau = new DateTimePicker();
            dtpNgayKetThuc = new DateTimePicker();
            txtMaThe = new TextBox();
            btnLuu = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // 
            // lblMaSoBHXH
            // 
            lblMaSoBHXH.AutoSize = true;
            lblMaSoBHXH.Location = new Point(23, 33);
            lblMaSoBHXH.Name = "lblMaSoBHXH";
            lblMaSoBHXH.Size = new Size(154, 20);
            lblMaSoBHXH.TabIndex = 23;
            lblMaSoBHXH.Text = "Mã số BHXH (tự sinh):";
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(23, 87);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(77, 20);
            lblHoTen.TabIndex = 22;
            lblHoTen.Text = "Họ tên (*):";
            // 
            // lblCCCD
            // 
            lblCCCD.AutoSize = true;
            lblCCCD.Location = new Point(23, 140);
            lblCCCD.Name = "lblCCCD";
            lblCCCD.Size = new Size(70, 20);
            lblCCCD.TabIndex = 21;
            lblCCCD.Text = "CCCD (*):";
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(23, 193);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(97, 20);
            lblNgaySinh.TabIndex = 20;
            lblNgaySinh.Text = "Ngày sinh (*):";
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Location = new Point(23, 247);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(88, 20);
            lblGioiTinh.TabIndex = 19;
            lblGioiTinh.Text = "Giới tính (*):";
            // 
            // lblDiaChi
            // 
            lblDiaChi.AutoSize = true;
            lblDiaChi.Location = new Point(23, 300);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(78, 20);
            lblDiaChi.TabIndex = 18;
            lblDiaChi.Text = "Địa chỉ (*):";
            // 
            // lblLoaiDT
            // 
            lblLoaiDT.AutoSize = true;
            lblLoaiDT.Location = new Point(23, 353);
            lblLoaiDT.Name = "lblLoaiDT";
            lblLoaiDT.Size = new Size(130, 20);
            lblLoaiDT.TabIndex = 17;
            lblLoaiDT.Text = "Loại đối tượng (*):";
            // 
            // lblKCB
            // 
            lblKCB.AutoSize = true;
            lblKCB.Location = new Point(23, 407);
            lblKCB.Name = "lblKCB";
            lblKCB.Size = new Size(144, 20);
            lblKCB.TabIndex = 16;
            lblKCB.Text = "Nơi KCB ban đầu (*):";
            // 
            // lblNgayBatDau
            // 
            lblNgayBatDau.AutoSize = true;
            lblNgayBatDau.Location = new Point(23, 460);
            lblNgayBatDau.Name = "lblNgayBatDau";
            lblNgayBatDau.Size = new Size(102, 20);
            lblNgayBatDau.TabIndex = 15;
            lblNgayBatDau.Text = "Ngày bắt đầu:";
            // 
            // lblNgayKetThuc
            // 
            lblNgayKetThuc.AutoSize = true;
            lblNgayKetThuc.Location = new Point(23, 513);
            lblNgayKetThuc.Name = "lblNgayKetThuc";
            lblNgayKetThuc.Size = new Size(103, 20);
            lblNgayKetThuc.TabIndex = 14;
            lblNgayKetThuc.Text = "Ngày kết thúc:";
            // 
            // lblMaThe
            // 
            lblMaThe.AutoSize = true;
            lblMaThe.Location = new Point(23, 567);
            lblMaThe.Name = "lblMaThe";
            lblMaThe.Size = new Size(116, 20);
            lblMaThe.TabIndex = 13;
            lblMaThe.Text = "Mã thẻ (tự sinh):";
            // 
            // txtMaSoBHXH
            // 
            txtMaSoBHXH.Location = new Point(185, 30);
            txtMaSoBHXH.Margin = new Padding(3, 4, 3, 4);
            txtMaSoBHXH.Name = "txtMaSoBHXH";
            txtMaSoBHXH.ReadOnly = true;
            txtMaSoBHXH.Size = new Size(228, 27);
            txtMaSoBHXH.TabIndex = 12;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(185, 84);
            txtHoTen.Margin = new Padding(3, 4, 3, 4);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(228, 27);
            txtHoTen.TabIndex = 11;
            // 
            // txtCCCD
            // 
            txtCCCD.Location = new Point(185, 137);
            txtCCCD.Margin = new Padding(3, 4, 3, 4);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.Size = new Size(228, 27);
            txtCCCD.TabIndex = 10;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(185, 190);
            dtpNgaySinh.Margin = new Padding(3, 4, 3, 4);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(228, 27);
            dtpNgaySinh.TabIndex = 9;
            // 
            // cboGioiTinh
            // 
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGioiTinh.Location = new Point(185, 244);
            cboGioiTinh.Margin = new Padding(3, 4, 3, 4);
            cboGioiTinh.Name = "cboGioiTinh";
            cboGioiTinh.Size = new Size(228, 28);
            cboGioiTinh.TabIndex = 8;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(185, 297);
            txtDiaChi.Margin = new Padding(3, 4, 3, 4);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(228, 27);
            txtDiaChi.TabIndex = 7;
            // 
            // cboLoaiDT
            // 
            cboLoaiDT.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiDT.Location = new Point(185, 350);
            cboLoaiDT.Margin = new Padding(3, 4, 3, 4);
            cboLoaiDT.Name = "cboLoaiDT";
            cboLoaiDT.Size = new Size(228, 28);
            cboLoaiDT.TabIndex = 6;
            // 
            // txtKCB
            // 
            txtKCB.Location = new Point(185, 404);
            txtKCB.Margin = new Padding(3, 4, 3, 4);
            txtKCB.Name = "txtKCB";
            txtKCB.Size = new Size(228, 27);
            txtKCB.TabIndex = 5;
            // 
            // dtpNgayBatDau
            // 
            dtpNgayBatDau.Format = DateTimePickerFormat.Short;
            dtpNgayBatDau.Location = new Point(185, 457);
            dtpNgayBatDau.Margin = new Padding(3, 4, 3, 4);
            dtpNgayBatDau.Name = "dtpNgayBatDau";
            dtpNgayBatDau.Size = new Size(228, 27);
            dtpNgayBatDau.TabIndex = 4;
            // 
            // dtpNgayKetThuc
            // 
            dtpNgayKetThuc.Format = DateTimePickerFormat.Short;
            dtpNgayKetThuc.Location = new Point(185, 510);
            dtpNgayKetThuc.Margin = new Padding(3, 4, 3, 4);
            dtpNgayKetThuc.Name = "dtpNgayKetThuc";
            dtpNgayKetThuc.Size = new Size(228, 27);
            dtpNgayKetThuc.TabIndex = 3;
            // 
            // txtMaThe
            // 
            txtMaThe.Location = new Point(185, 564);
            txtMaThe.Margin = new Padding(3, 4, 3, 4);
            txtMaThe.Name = "txtMaThe";
            txtMaThe.ReadOnly = true;
            txtMaThe.Size = new Size(228, 27);
            txtMaThe.TabIndex = 2;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(107, 627);
            btnLuu.Margin = new Padding(3, 4, 3, 4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(97, 47);
            btnLuu.TabIndex = 1;
            btnLuu.Text = "Lưu";
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(282, 627);
            btnHuy.Margin = new Padding(3, 4, 3, 4);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(97, 47);
            btnHuy.TabIndex = 0;
            btnHuy.Text = "Hủy";
            // 
            // CapMoi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(470, 707);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(txtMaThe);
            Controls.Add(dtpNgayKetThuc);
            Controls.Add(dtpNgayBatDau);
            Controls.Add(txtKCB);
            Controls.Add(cboLoaiDT);
            Controls.Add(txtDiaChi);
            Controls.Add(cboGioiTinh);
            Controls.Add(dtpNgaySinh);
            Controls.Add(txtCCCD);
            Controls.Add(txtHoTen);
            Controls.Add(txtMaSoBHXH);
            Controls.Add(lblMaThe);
            Controls.Add(lblNgayKetThuc);
            Controls.Add(lblNgayBatDau);
            Controls.Add(lblKCB);
            Controls.Add(lblLoaiDT);
            Controls.Add(lblDiaChi);
            Controls.Add(lblGioiTinh);
            Controls.Add(lblNgaySinh);
            Controls.Add(lblCCCD);
            Controls.Add(lblHoTen);
            Controls.Add(lblMaSoBHXH);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CapMoi";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cấp mới thẻ BHYT";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}