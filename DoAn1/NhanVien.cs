using System;
using System.Data;
using System.Windows.Forms;
using System.Drawing;

namespace DoAn1
{
    public partial class NhanVien : Form
    {
        Connection kn = new Connection();

        public NhanVien()
        {
            InitializeComponent();

            
            this.Load += new EventHandler(NhanVien_Load);
            btnTimKiem.Click += new EventHandler(btnTimKiem_Click);
            btnXem.Click += new EventHandler(btnXem_Click);
            btnCapMoi.Click += new EventHandler(btnCapMoi_Click);
            btnGiaHan.Click += new EventHandler(btnGiaHan_Click);
            btnCapLai.Click += new EventHandler(btnCapLai_Click);
            btnXoa.Click += new EventHandler(btnXoa_Click);
            btnInThe.Click += new EventHandler(btnInThe_Click);
            dgvDanhSachThe.CellClick += new DataGridViewCellEventHandler(dgvDanhSachThe_CellClick);
            txtMaSoBHXH.Leave += new EventHandler(txtMaSoBHXH_Leave);
            btnXemHoaDon.Click += new EventHandler(btnXemHoaDon_Click);
        }

        private void NhanVien_Load(object sender, EventArgs e)
        {
            StyleDataGridView();
            TaiDuLieu("");

            btnXemHoaDon.Enabled = false;
        }

        private void StyleDataGridView()
        {
            dgvDanhSachThe.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 247, 252);
            dgvDanhSachThe.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDanhSachThe.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dgvDanhSachThe.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvDanhSachThe.EnableHeadersVisualStyles = false;
            dgvDanhSachThe.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvDanhSachThe.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            dgvDanhSachThe.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDanhSachThe.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvDanhSachThe.RowTemplate.Height = 40;
        }

        private void TaiDuLieu(string tuKhoa)
        {
            try
            {
                string query = @"SELECT t.MaThe AS [Mã Thẻ], t.MaSoBHXH AS [Mã BHXH], n.TenKH AS [Họ Tên], 
                                      t.MaKCB_BanDau AS [Nơi KCB], t.NgayBatDau AS [Ngày Bắt Đầu], 
                                      t.NgayKetThuc AS [Ngày Kết Thúc], t.TrangThai AS [Trạng Thái]
                               FROM TheBHYT t
                               JOIN NguoiThamGia n ON t.MaSoBHXH = n.MaSoBHXH";

                if (!string.IsNullOrEmpty(tuKhoa))
                {
                    query += $" WHERE n.TenKH LIKE N'%{tuKhoa}%' OR t.MaThe LIKE '%{tuKhoa}%' OR t.MaSoBHXH LIKE '%{tuKhoa}%'";
                }

                DataTable dt = kn.truyvan(query);
                dgvDanhSachThe.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtMaSoBHXH_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtMaSoBHXH.Text))
            {
                string query = $"SELECT TenKH FROM NguoiThamGia WHERE MaSoBHXH = '{txtMaSoBHXH.Text.Trim()}'";
                DataTable dt = kn.truyvan(query);
                if (dt.Rows.Count > 0)
                {
                    txtHoTen.Text = dt.Rows[0]["TenKH"].ToString();
                }
                else
                {
                    txtHoTen.Text = "Không tìm thấy Chủ thẻ!";
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e) { TaiDuLieu(txtTimKiem.Text.Trim()); }
        private void btnXem_Click(object sender, EventArgs e) { txtTimKiem.Clear(); TaiDuLieu(""); XoaTrangCacO(); }

        private void dgvDanhSachThe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvDanhSachThe.Columns.Contains("Mã Thẻ"))
            {
                DataGridViewRow row = dgvDanhSachThe.Rows[e.RowIndex];
                txtMaThe.Text = row.Cells["Mã Thẻ"].Value.ToString();
                txtMaSoBHXH.Text = row.Cells["Mã BHXH"].Value.ToString();
                txtHoTen.Text = row.Cells["Họ Tên"].Value.ToString();
                txtKCB.Text = row.Cells["Nơi KCB"].Value.ToString();
                dtpNgayBatDau.Value = Convert.ToDateTime(row.Cells["Ngày Bắt Đầu"].Value);
                dtpNgayKetThuc.Value = Convert.ToDateTime(row.Cells["Ngày Kết Thúc"].Value);
                btnXemHoaDon.Enabled = true;
                btnXemHoaDon.Tag = row.Cells["Mã Thẻ"].Value.ToString();
            }
        }

        private void btnXemHoaDon_Click(object sender, EventArgs e)
        {
            if (btnXemHoaDon.Tag != null)
            {
                string maTheSelected = btnXemHoaDon.Tag.ToString();
                FormHoaDon frmHoaDon = new FormHoaDon(maTheSelected);
                frmHoaDon.ShowDialog();
            }
        }
        // --- CẤP MỚI THẺ: SỬ DỤNG MẸO SQL TRẢ VỀ LỖI ĐỂ TRÁNH BỊ "NUỐT" LỖI ---
        private void btnCapMoi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaThe.Text) || string.IsNullOrEmpty(txtMaSoBHXH.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã thẻ và Mã số BHXH!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string ngayBD = dtpNgayBatDau.Value.ToString("yyyy-MM-dd");
                string ngayKT = dtpNgayKetThuc.Value.ToString("yyyy-MM-dd");
                string maThe = txtMaThe.Text.Trim();
                string maSoBHXH = txtMaSoBHXH.Text.Trim();
                string maKCB = txtKCB.Text.Trim();

                // CHUỖI SQL THÔNG MINH: Nếu lỗi, nó sẽ Rollback và trả về dòng chữ ERROR kèm nguyên nhân
                string sqlGop = $@"
            BEGIN TRY
                BEGIN TRANSACTION;

                -- 1. Thêm Thẻ BHYT
                INSERT INTO TheBHYT (MaThe, MaSoBHXH, MaNV, NgayCap, NgayBatDau, NgayKetThuc, MaKCB_BanDau, TrangThai)
                VALUES ('{maThe}', '{maSoBHXH}', 'NV002', GETDATE(), '{ngayBD}', '{ngayKT}', N'{maKCB}', N'Đang hoạt động');

                -- 2. Tính toán số tháng và tiền
                DECLARE @SoThang INT = DATEDIFF(MONTH, '{ngayBD}', '{ngayKT}');
                IF @SoThang <= 0 SET @SoThang = 12;

                DECLARE @MaLoaiDT VARCHAR(20);
                SELECT @MaLoaiDT = MaLoaiDT FROM NguoiThamGia WHERE MaSoBHXH = '{maSoBHXH}';

                DECLARE @TongTien DECIMAL(18,2) = dbo.fn_TinhTienDongBHYT(@SoThang, @MaLoaiDT);
                IF @TongTien IS NULL SET @TongTien = 800000; 

                -- 3. Tạo phiếu thu
                DECLARE @MaPhieu VARCHAR(20) = 'PT' + FORMAT(GETDATE(), 'yyyyMMddHHmmss');
                
                INSERT INTO PhieuThu (MaPhieuThu, MaNV, MaSoBHXH, MaThe, NgayLap, ThangThamGia, NamThamGia, SoThangDong, TongTienThucDong, NganSachHoTro, TongTien, TrangThaiThanhToan, GhiChu)
                VALUES (@MaPhieu, 'NV002', '{maSoBHXH}', '{maThe}', GETDATE(), MONTH('{ngayBD}'), YEAR('{ngayBD}'), @SoThang, @TongTien, 0, @TongTien, N'Đã thanh toán', N'Phiếu thu tự động sinh');

                COMMIT TRANSACTION;
                
                -- Nếu mọi thứ chạy trơn tru, SQL sẽ trả về bảng báo SUCCESS
                SELECT 'SUCCESS' AS Status, N'Thêm thẻ và hóa đơn thành công' AS Message;
            END TRY
            BEGIN CATCH
                IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
                
                -- Nếu có MỘT lỗi dù là nhỏ nhất, SQL sẽ hủy toàn bộ và trả về bảng báo ERROR kèm lý do
                SELECT 'ERROR' AS Status, ERROR_MESSAGE() AS Message;
            END CATCH
        ";

                // Sử dụng hàm truyvan để hứng cái bảng kết quả (Status, Message) trả về từ SQL
                DataTable dtResult = kn.truyvan(sqlGop);

                if (dtResult != null && dtResult.Rows.Count > 0)
                {
                    string status = dtResult.Rows[0]["Status"].ToString();
                    string msg = dtResult.Rows[0]["Message"].ToString();

                    if (status == "ERROR")
                    {
                        // Lúc này lỗi thật sự của CSDL sẽ bị lôi ra ánh sáng!
                        MessageBox.Show("SQL SERVER BÁO LỖI:\n\n" + msg, "Tìm ra thủ phạm làm mất hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("Cấp phát thẻ và tự động sinh phiếu thu thành công 100%!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        XoaTrangCacO();
                        TaiDuLieu("");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi C# cục bộ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- GIA HẠN ---
        private void btnGiaHan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaThe.Text)) return;
            try
            {
                string ngayBD = dtpNgayBatDau.Value.ToString("yyyy-MM-dd");
                string ngayKT = dtpNgayKetThuc.Value.ToString("yyyy-MM-dd");
                string maThe = txtMaThe.Text;

                string sqlUpdateThe = $"UPDATE TheBHYT SET NgayBatDau = '{ngayBD}', NgayKetThuc = '{ngayKT}', TrangThai = N'Đang hoạt động' WHERE MaThe = '{maThe}'";
                kn.truyvan(sqlUpdateThe);

                MessageBox.Show("Gia hạn thẻ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDuLieu(txtTimKiem.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gia hạn: " + ex.Message);
            }
        }

        // --- CẤP LẠI / ĐỔI NƠI KCB ---
        private void btnCapLai_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaThe.Text)) return;
            DialogResult dr = MessageBox.Show($"Thực hiện Đổi nơi KCB / Cấp lại cho thẻ {txtMaThe.Text}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                try
                {
                    string sqlDoiKCB = $"UPDATE TheBHYT SET MaKCB_BanDau = '{txtKCB.Text}', NgayCap = GETDATE() WHERE MaThe = '{txtMaThe.Text}'";
                    kn.truyvan(sqlDoiKCB);

                    string maBienDong = "BD" + DateTime.Now.ToString("HHmmss");
                    string sqlBienDong = $"INSERT INTO BienDongThe (MaBienDong, MaNV, MaThe, NgayYeuCau, LoaiBienDong, LyDo, TinhTrangXuLy) " +
                                         $"VALUES ('{maBienDong}', 'NV002', '{txtMaThe.Text}', GETDATE(), N'Đổi thông tin/Cấp lại', N'Yêu cầu thay đổi', N'Đã xử lý')";
                    kn.truyvan(sqlBienDong);

                    MessageBox.Show("Cập nhật & Ghi nhận Cấp lại thành công!");
                    TaiDuLieu(txtTimKiem.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi cấp lại: " + ex.Message);
                }
            }
        }

        // --- XÓA ---
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaThe.Text)) return;
            DialogResult dr = MessageBox.Show($"Xóa thẻ {txtMaThe.Text}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                try
                {
                    string maThe = txtMaThe.Text;
                    kn.truyvan($"DELETE FROM PhieuThu WHERE MaThe = '{maThe}'");
                    kn.truyvan($"DELETE FROM BienDongThe WHERE MaThe = '{maThe}'");
                    kn.truyvan($"DELETE FROM TheBHYT WHERE MaThe = '{maThe}'");

                    MessageBox.Show("Xóa thành công!");
                    XoaTrangCacO();
                    TaiDuLieu(txtTimKiem.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa: " + ex.Message);
                }
            }
        }

        // --- GỌI FORM IN THẺ ---
        private void btnInThe_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaThe.Text))
            {
                MessageBox.Show("Vui lòng chọn 1 thẻ để In!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            frmInThe fIn = new frmInThe(txtMaThe.Text);
            fIn.ShowDialog();
        }

        private void XoaTrangCacO()
        {
            txtMaThe.Clear();
            txtMaSoBHXH.Clear();
            txtHoTen.Clear();
            txtKCB.Clear();
            dtpNgayBatDau.Value = DateTime.Now;
            dtpNgayKetThuc.Value = DateTime.Now.AddYears(1);

            // Khi xóa trắng các ô nhớ, vô hiệu hóa luôn nút hóa đơn và xóa Tag
            btnXemHoaDon.Enabled = false;
            btnXemHoaDon.Tag = null;
        }

        private void btnCapMoi_Click_1(object sender, EventArgs e)
        {
            using (CapMoi frm = new CapMoi(kn))
            {
                frm.ShowDialog();
                // Nếu form con báo đã lưu thành công thì tải lại danh sách
                if (frm.DaCapMoiThanhCong)
                {
                    TaiDuLieu(""); // Hoặc giữ lại từ khóa tìm kiếm nếu cần: TaiDuLieu(txtTimKiem.Text);
                }
            }
        }

        private void btnreturn_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }
    }
}