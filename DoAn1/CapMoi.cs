using System;
using System.Data;
using System.Windows.Forms;

namespace DoAn1
{
    public partial class CapMoi : Form
    {
        private Connection kn;
        public bool DaCapMoiThanhCong { get; private set; } = false;

        internal CapMoi(Connection connection)
        {
            InitializeComponent();
            kn = connection;

            // Gắn sự kiện
            this.Load += CapMoi_Load;
            cboLoaiDT.SelectedIndexChanged += cboLoaiDT_SelectedIndexChanged;
            txtCCCD.KeyPress += txtCCCD_KeyPress; // Chỉ cho nhập số
            btnLuu.Click += btnLuu_Click;
            btnHuy.Click += btnHuy_Click;
        }

        private void CapMoi_Load(object sender, EventArgs e)
        {
            // Khởi tạo ngày
            dtpNgayBatDau.Value = DateTime.Now;
            dtpNgayKetThuc.Value = DateTime.Now.AddYears(1);
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);

            // Giới hạn CCCD 12 số
            txtCCCD.MaxLength = 12;

            // Load loại đối tượng
            string queryLoaiDT = "SELECT MaLoaiDT, TenLoaiDT FROM DoiTuong WHERE TrangThai = N'Đang sử dụng'";
            DataTable dtLoai = kn.truyvan(queryLoaiDT);
            cboLoaiDT.DataSource = dtLoai;
            cboLoaiDT.DisplayMember = "TenLoaiDT";
            cboLoaiDT.ValueMember = "MaLoaiDT";

            // Giới tính
            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.AddRange(new string[] { "Nam", "Nữ" });
            cboGioiTinh.SelectedIndex = 0;

            // Sinh mã tự động
            SinhMaSoBHXH();
            CapNhatMaThe();
        }


        private void txtCCCD_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Cho phép phím điều khiển (Backspace, Delete...)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Chặn ký tự không phải số
            }
        }

        private void SinhMaSoBHXH()
        {
            string query = "SELECT MAX(MaSoBHXH) FROM NguoiThamGia WHERE MaSoBHXH LIKE 'BHXH%'";
            object result = kn.truyvan(query).Rows[0][0];
            long nextNum = 1;
            if (result != DBNull.Value && result != null)
            {
                string maxMa = result.ToString();
                string numPart = maxMa.Substring(4); // bỏ "BHXH"
                if (long.TryParse(numPart, out long maxNum))
                    nextNum = maxNum + 1;
            }
            txtMaSoBHXH.Text = "BHXH" + nextNum.ToString().PadLeft(9, '0');
        }

        private void CapNhatMaThe()
        {
            if (cboLoaiDT.SelectedValue == null)
            {
                txtMaThe.Clear();
                return;
            }

            string maLoaiDT = cboLoaiDT.SelectedValue.ToString();
            string prefix;
            switch (maLoaiDT)
            {
                case "DT01": prefix = "HS"; break;
                case "DT02": prefix = "GD"; break;
                case "DT03": prefix = "CC"; break;
                default: prefix = "BH"; break;
            }

            string query = $"SELECT MAX(MaThe) FROM TheBHYT WHERE MaThe LIKE '{prefix}%'";
            object result = kn.truyvan(query).Rows[0][0];
            long nextNum = 1;
            if (result != DBNull.Value && result != null)
            {
                string maxMaThe = result.ToString();
                string numPart = maxMaThe.Substring(prefix.Length);
                if (long.TryParse(numPart, out long maxNum))
                    nextNum = maxNum + 1;
            }
            string newNumber = nextNum.ToString().PadLeft(13, '0');
            txtMaThe.Text = prefix + newNumber;
        }

        private void cboLoaiDT_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatMaThe();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập Họ tên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            string cccd = txtCCCD.Text.Trim();
            if (string.IsNullOrWhiteSpace(cccd))
            {
                MessageBox.Show("Vui lòng nhập CCCD!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCCCD.Focus();
                return;
            }

            // Kiểm tra CCCD đúng 12 chữ số
            if (cccd.Length != 12 || !long.TryParse(cccd, out _))
            {
                MessageBox.Show("CCCD phải đúng 12 chữ số!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCCCD.Focus();
                txtCCCD.SelectAll();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Vui lòng nhập Địa chỉ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiaChi.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtKCB.Text))
            {
                MessageBox.Show("Vui lòng nhập Nơi KCB ban đầu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKCB.Focus();
                return;
            }

            string maBHXH = txtMaSoBHXH.Text.Trim();
            string ngaySinh = dtpNgaySinh.Value.ToString("yyyy-MM-dd");
            string gioiTinh = cboGioiTinh.SelectedItem.ToString();
            string maLoaiDT = cboLoaiDT.SelectedValue.ToString();

            try
            {
                // Kiểm tra CCCD đã tồn tại chưa
                string checkCCCD = $"SELECT COUNT(*) FROM NguoiThamGia WHERE CCCD = '{cccd}'";
                if ((int)kn.truyvan(checkCCCD).Rows[0][0] > 0)
                {
                    MessageBox.Show("CCCD đã tồn tại trong hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Thêm người tham gia
                string insertNguoi = $@"INSERT INTO NguoiThamGia (MaSoBHXH, TenKH, CCCD, NgaySinh, GioiTinh, SDT, DiaChiThuongTru, MaLoaiDT)
                                        VALUES ('{maBHXH}', N'{txtHoTen.Text.Trim()}', '{cccd}', '{ngaySinh}', N'{gioiTinh}', 'Chưa cập nhật', N'{txtDiaChi.Text.Trim()}', '{maLoaiDT}')";
                kn.truyvan(insertNguoi);

                // Thêm thẻ BHYT
                string ngayBD = dtpNgayBatDau.Value.ToString("yyyy-MM-dd");
                string ngayKT = dtpNgayKetThuc.Value.ToString("yyyy-MM-dd");
                string insertThe = $@"INSERT INTO TheBHYT (MaThe, MaSoBHXH, MaNV, NgayCap, NgayBatDau, NgayKetThuc, MaKCB_BanDau, TrangThai)
                                      VALUES ('{txtMaThe.Text.Trim()}', '{maBHXH}', 'NV002', GETDATE(), '{ngayBD}', '{ngayKT}', '{txtKCB.Text.Trim()}', N'Đang hoạt động')";
                kn.truyvan(insertThe);

                MessageBox.Show($"Cấp thẻ thành công!\nMã số BHXH: {maBHXH}\nMã thẻ: {txtMaThe.Text.Trim()}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DaCapMoiThanhCong = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}