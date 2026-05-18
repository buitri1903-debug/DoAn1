using System;
using System.Data;
using System.Windows.Forms;
using System.Drawing;
using System.Windows.Forms.DataVisualization.Charting; // Thêm thư viện vẽ biểu đồ của .NET

namespace DoAn1
{
    public partial class adminform : Form
    {
        Connection kn = new Connection();

        public adminform()
        {
            InitializeComponent();

            this.Load += new EventHandler(adminform_Load);
            btnThemNV.Click += new EventHandler(btnThemNV_Click);
            btnSuaNV.Click += new EventHandler(btnSuaNV_Click);
            btnXoaNV.Click += new EventHandler(btnXoaNV_Click);
            btnLamMoiNV.Click += new EventHandler(btnLamMoiNV_Click);
            dgvNhanVien.CellClick += new DataGridViewCellEventHandler(dgvNhanVien_CellClick);
            btnXoaPT.Click += new EventHandler(btnXoaPT_Click);
            btnMoXuatExcel.Click += new EventHandler(btnMoXuatExcel_Click);
            dgvPhieuThu.CellClick += new DataGridViewCellEventHandler(dgvPhieuThu_CellClick);

            // Gắn thêm sự kiện khi người dùng chuyển sang Tab Thống kê thì tự động làm mới biểu đồ
            tabControlAdmin.SelectedIndexChanged += new EventHandler(tabControlAdmin_SelectedIndexChanged);
        }

        private void adminform_Load(object sender, EventArgs e)
        {
            StyleDataGridViews();
            TaiNhanVien();
            TaiPhieuThu();
            VeBieuDoDoiTuong(); // Tự động vẽ biểu đồ khi mở form
        }

        private void tabControlAdmin_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Nếu người dùng click chuyển sang Tab Thống kê (Tab số 2, đếm từ 0)
            if (tabControlAdmin.SelectedIndex == 2)
            {
                VeBieuDoDoiTuong(); // Làm mới lại số liệu biểu đồ theo CSDL thời gian thực
            }
        }

        // --- HÀM TRUY VẤN SQL VÀ DỰNG BIỂU ĐỒ TRÒN THỐNG KÊ ---
        private void VeBieuDoDoiTuong()
        {
            try
            {
                // Câu lệnh SQL gom nhóm đếm số lượng người tham gia theo từng mã đối tượng
                string sqlQuery = @"SELECT 
                                        CASE 
                                            WHEN n.MaLoaiDT = 'DT01' THEN N'Học sinh - Sinh viên'
                                            WHEN n.MaLoaiDT = 'DT02' THEN N'Hộ gia đình'
                                            WHEN n.MaLoaiDT = 'DT03' THEN N'Công chức / Miễn giảm'
                                            ELSE N'Đối tượng khác'
                                        END AS [TenDoiTuong],
                                        COUNT(*) AS [SoLuong]
                                    FROM NguoiThamGia n
                                    GROUP BY n.MaLoaiDT";

                DataTable dt = kn.truyvan(sqlQuery);

                // Xóa sạch dữ liệu cũ vẽ nháp trước đó trên biểu đồ
                chartDoiTuong.Series["DoiTuongSeries"].Points.Clear();
                chartDoiTuong.Titles.Clear();

                // Tạo tiêu đề lớn nằm phía trên biểu đồ
                Title title = chartDoiTuong.Titles.Add("BIỂU ĐỒ TỶ LỆ CÁC NHÓM ĐỐI TƯỢNG THAM GIA BHYT");
                title.Font = new Font("Segoe UI", 13, FontStyle.Bold);
                title.ForeColor = Color.FromArgb(41, 128, 185);

                // Duyệt vòng lặp nạp dữ liệu từ SQL Server vào các miếng bánh của biểu đồ tròn
                foreach (DataRow row in dt.Rows)
                {
                    string tenDoiTuong = row["TenDoiTuong"].ToString();
                    int soLuong = Convert.ToInt32(row["SoLuong"]);

                    // Thêm điểm vẽ dữ liệu
                    chartDoiTuong.Series["DoiTuongSeries"].Points.AddXY(tenDoiTuong, soLuong);
                }

                // Kích hoạt hiệu ứng đổ bóng nổi khối 3D giúp đồ án nhìn rất sang xịn mịn
                chartDoiTuong.ChartAreas["ChartArea1"].Area3DStyle.Enable3D = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load số liệu thống kê biểu đồ: " + ex.Message, "Lỗi đồ thị", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StyleDataGridViews()
        {
            dgvNhanVien.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 247, 252);
            dgvNhanVien.EnableHeadersVisualStyles = false;
            dgvNhanVien.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            dgvNhanVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvNhanVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvNhanVien.RowTemplate.Height = 35;

            dgvPhieuThu.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvPhieuThu.EnableHeadersVisualStyles = false;
            dgvPhieuThu.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(39, 174, 96);
            dgvPhieuThu.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPhieuThu.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvPhieuThu.RowTemplate.Height = 35;
        }

        private void TaiNhanVien()
        {
            string sql = "SELECT MaNV AS [Mã NV], TenNV AS [Họ Tên], SDT AS [SĐT], DiaChi AS [Địa Chỉ], Email AS [Email] FROM NhanVien";
            dgvNhanVien.DataSource = kn.truyvan(sql);
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
                txtMaNV.Text = row.Cells["Mã NV"].Value.ToString();
                txtTenNV.Text = row.Cells["Họ Tên"].Value.ToString();
                txtSDT.Text = row.Cells["SĐT"].Value.ToString();
                txtDiaChi.Text = row.Cells["Địa Chỉ"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
            }
        }

        private void btnThemNV_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNV.Text) || string.IsNullOrEmpty(txtTenNV.Text))
            {
                MessageBox.Show("Mã nhân viên và Họ tên không được bỏ trống!", "Cảnh báo nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sdt = txtSDT.Text.Trim();
            if (sdt.Length != 10 || !long.TryParse(sdt, out _))
            {
                MessageBox.Show("Số điện thoại không hợp lệ! Vui lòng nhập chuẩn xác 10 chữ số.", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string maNV = txtMaNV.Text.Trim();
                string tenNV = txtTenNV.Text.Trim();
                string diaChi = txtDiaChi.Text.Trim();
                string email = txtEmail.Text.Trim();

                string sqlInsertNV = $"INSERT INTO NhanVien (MaNV, MaChucVu, TenNV, NgaySinh, GioiTinh, SDT, DiaChi, Email, TrangThai) VALUES ('{maNV}', 'CV02', N'{tenNV}', '1995-01-01', N'Nam', '{sdt}', N'{diaChi}', '{email}', N'Đang làm việc')";
                kn.truyvan(sqlInsertNV);

                string maTK = "TK" + maNV;
                string tenDangNhap = maNV;
                string matKhau = "123456";

                string sqlInsertTK = $"INSERT INTO TaiKhoan (MaTK, MaNV, TenDangNhap, MatKhau, VaiTro, TrangThai) VALUES ('{maTK}', '{maNV}', '{tenDangNhap}', '{matKhau}', N'Nhân viên quản lý', N'Hoạt động')";
                kn.truyvan(sqlInsertTK);

                MessageBox.Show($"Thêm nhân sự và tự động cấp tài khoản đăng nhập thành công!\n\n- Tài khoản đăng nhập (Mã NV): {tenDangNhap}\n- Mật khẩu mặc định: {matKhau}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                TaiNhanVien();
                btnLamMoiNV_Click(sender, e);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi đồng bộ cơ sở dữ liệu: " + ex.Message); }
        }

        private void btnSuaNV_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = $"UPDATE NhanVien SET TenNV = N'{txtTenNV.Text.Trim()}', SDT = '{txtSDT.Text.Trim()}', DiaChi = N'{txtDiaChi.Text.Trim()}', Email = '{txtEmail.Text.Trim()}' WHERE MaNV = '{txtMaNV.Text}'";
                kn.truyvan(sql);
                MessageBox.Show("Cập nhật thông tin nhân viên thành công!");
                TaiNhanVien();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnXoaNV_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNV.Text)) return;
            DialogResult dr = MessageBox.Show($"Xóa nhân viên {txtMaNV.Text} kèm toàn bộ tài khoản liên quan?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                try
                {
                    kn.truyvan($"DELETE FROM TaiKhoan WHERE MaNV = '{txtMaNV.Text}'");
                    kn.truyvan($"DELETE FROM NhanVien WHERE MaNV = '{txtMaNV.Text}'");
                    MessageBox.Show("Đã gỡ bỏ dữ liệu nhân sự thành công!");
                    TaiNhanVien();
                    btnLamMoiNV_Click(sender, e);
                }
                catch (Exception ex) { MessageBox.Show("Hành động bị chặn (Nhân viên này đã có lịch sử thu tiền phiếu thu): " + ex.Message); }
            }
        }

        private void btnLamMoiNV_Click(object sender, EventArgs e) { txtMaNV.Clear(); txtTenNV.Clear(); txtSDT.Clear(); txtDiaChi.Clear(); txtEmail.Clear(); }

        private void TaiPhieuThu()
        {
            string sql = @"SELECT p.MaPhieuThu AS [Mã Phiếu], p.MaNV AS [Mã NV], p.MaSoBHXH AS [Mã BHXH], 
                                  p.SoThangDong AS [Số Tháng], p.TongTien AS [Tổng Tiền Thu], 
                                  p.TrangThaiThanhToan AS [Trạng Thái], p.NgayLap AS [Ngày Lập]
                           FROM PhieuThu p";
            dgvPhieuThu.DataSource = kn.truyvan(sql);
        }

        private void dgvPhieuThu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPhieuThu.Rows[e.RowIndex];
                txtMaPhieu.Text = row.Cells["Mã Phiếu"].Value.ToString();
                txtMaNV_PT.Text = row.Cells["Mã NV"].Value.ToString();
                txtMaBHXH.Text = row.Cells["Mã BHXH"].Value.ToString();
                txtSoThang.Text = row.Cells["Số Tháng"].Value.ToString();
                txtTongTien.Text = row.Cells["Tổng Tiền Thu"].Value.ToString();
                txtTrangThaiPT.Text = row.Cells["Trạng Thái"].Value.ToString();
            }
        }

        private void btnXoaPT_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaPhieu.Text)) return;
            try
            {
                kn.truyvan($"DELETE FROM PhieuThu WHERE MaPhieuThu = '{txtMaPhieu.Text}'");
                MessageBox.Show("Đã hủy bỏ phiếu thu tài chính!");
                TaiPhieuThu();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi thực thi xóa chứng từ: " + ex.Message); }
        }

        private void btnMoXuatExcel_Click(object sender, EventArgs e)
        {
            frmXuatExcel fXuat = new frmXuatExcel();
            fXuat.ShowDialog();
        }

        private void btnThemNV_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNV.Text) || string.IsNullOrEmpty(txtTenNV.Text))
            {
                MessageBox.Show("Mã nhân viên và Họ tên không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sdt = txtSDT.Text.Trim();
            if (sdt.Length != 10 || !long.TryParse(sdt, out _))
            {
                MessageBox.Show("Số điện thoại phải nhập chính xác đúng 10 chữ số!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string maNV = txtMaNV.Text.Trim();
                string tenNV = txtTenNV.Text.Trim();
                string diaChi = txtDiaChi.Text.Trim();
                string email = txtEmail.Text.Trim();

                string sqlInsertNV = $"INSERT INTO NhanVien (MaNV, MaChucVu, TenNV, NgaySinh, GioiTinh, SDT, DiaChi, Email, TrangThai) VALUES ('{maNV}', 'CV02', N'{tenNV}', '1995-01-01', N'Nam', '{sdt}', N'{diaChi}', '{email}', N'Đang làm việc')";
                kn.truyvan(sqlInsertNV);

                string maTK = "TK" + maNV;
                string tenDangNhap = maNV;
                string matKhau = "123456";

                string sqlInsertTK = $"INSERT INTO TaiKhoan (MaTK, MaNV, TenDangNhap, MatKhau, VaiTro, TrangThai) VALUES ('{maTK}', '{maNV}', '{tenDangNhap}', '{matKhau}', N'Nhân viên quản lý', N'Hoạt động')";
                kn.truyvan(sqlInsertTK);

                MessageBox.Show($"Thêm nhân sự và tự động cấp tài khoản thành công!\n\n- Tài khoản đăng nhập (Mã NV): {tenDangNhap}\n- Mật khẩu mặc định: {matKhau}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                TaiNhanVien();
                btnLamMoiNV_Click(sender, e);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi cấp tài khoản (Mã nhân viên có thể đã tồn tại): " + ex.Message, "Lỗi thực thi"); }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Close();
        }
    }
}