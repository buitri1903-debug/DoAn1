namespace DoAn1
{
    partial class frmXuatExcel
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
            this.cboLuaChonData = new System.Windows.Forms.ComboBox();
            this.lblHuongDan = new System.Windows.Forms.Label();
            this.dgvPreview = new System.Windows.Forms.DataGridView();
            this.btnThucHienXuat = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // cboLuaChonData
            // 
            this.cboLuaChonData.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLuaChonData.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboLuaChonData.FormattingEnabled = true;
            this.cboLuaChonData.Location = new System.Drawing.Point(240, 22);
            this.cboLuaChonData.Name = "cboLuaChonData";
            this.cboLuaChonData.Size = new System.Drawing.Size(300, 31);
            this.cboLuaChonData.TabIndex = 0;
            // 
            // lblHuongDan
            // 
            this.lblHuongDan.AutoSize = true;
            this.lblHuongDan.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblHuongDan.Location = new System.Drawing.Point(20, 25);
            this.lblHuongDan.Name = "lblHuongDan";
            this.lblHuongDan.Size = new System.Drawing.Size(201, 23);
            this.lblHuongDan.TabIndex = 1;
            this.lblHuongDan.Text = "Chọn Dữ Liệu Cần Xuất:";
            // 
            // dgvPreview
            // 
            this.dgvPreview.AllowUserToAddRows = false;
            this.dgvPreview.BackgroundColor = System.Drawing.Color.White;
            this.dgvPreview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPreview.Location = new System.Drawing.Point(20, 75);
            this.dgvPreview.Name = "dgvPreview";
            this.dgvPreview.RowHeadersWidth = 51;
            this.dgvPreview.Size = new System.Drawing.Size(740, 320);
            this.dgvPreview.TabIndex = 2;
            // 
            // btnThucHienXuat
            // 
            this.btnThucHienXuat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnThucHienXuat.FlatAppearance.BorderSize = 0;
            this.btnThucHienXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThucHienXuat.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnThucHienXuat.ForeColor = System.Drawing.Color.White;
            this.btnThucHienXuat.Location = new System.Drawing.Point(560, 18);
            this.btnThucHienXuat.Name = "btnThucHienXuat";
            this.btnThucHienXuat.Size = new System.Drawing.Size(200, 40);
            this.btnThucHienXuat.TabIndex = 3;
            this.btnThucHienXuat.Text = "📥 Xuất Ra Excel";
            this.btnThucHienXuat.UseVisualStyleBackColor = false;
            // 
            // frmXuatExcel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(780, 420);
            this.Controls.Add(this.btnThucHienXuat);
            this.Controls.Add(this.dgvPreview);
            this.Controls.Add(this.lblHuongDan);
            this.Controls.Add(this.cboLuaChonData);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmXuatExcel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống kết xuất báo cáo Excel Dòng tiền & Nhân sự";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cboLuaChonData;
        private System.Windows.Forms.Label lblHuongDan;
        private System.Windows.Forms.DataGridView dgvPreview;
        private System.Windows.Forms.Button btnThucHienXuat;
    }
}