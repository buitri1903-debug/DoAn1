using System;
using System.Data;
using System.Windows.Forms;

namespace DoAn1
{
    public partial class Form1 : Form
    {
        // Khởi tạo lớp kết nối dữ liệu của bạn
        Connection kn = new Connection();

        public Form1()
        {
            InitializeComponent();

            // Gắn sự kiện cho các nút điều khiển trực tiếp bằng code
            btnDangNhap.Click += new EventHandler(btnDangNhap_Click);
            btnThoat.Click += new EventHandler(btnThoat_Click);
            this.KeyDown += new KeyEventHandler(Form1_KeyDown);
        }

        // Xử lý sự kiện nhấn nút Đăng Nhập
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string taiKhoan = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(taiKhoan) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin tài khoản mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Truy vấn kiểm tra quyền hạn và trạng thái tài khoản
                string sql = $"SELECT VaiTro, TrangThai FROM TaiKhoan WHERE TenDangNhap = '{taiKhoan}' AND MatKhau = '{matKhau}'";
                DataTable dt = kn.truyvan(sql);

                if (dt.Rows.Count > 0)
                {
                    string trangThai = dt.Rows[0]["TrangThai"].ToString();
                    if (trangThai != "Hoạt động")
                    {
                        MessageBox.Show("Tài khoản này hiện đang bị khóa hoặc tạm dừng!", "Lỗi truy cập", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    string vaiTro = dt.Rows[0]["VaiTro"].ToString();

                    if (vaiTro == "Quản trị viên")
                    {
                        MessageBox.Show("Đăng nhập thành công với quyền QUẢN TRỊ VIÊN!", "Thành công");
                        adminform fAdmin = new adminform();
                        fAdmin.Show();
                        this.Hide(); 
                    }
                    else if (vaiTro == "Nhân viên quản lý")
                    {
                        MessageBox.Show("Đăng nhập thành công với quyền NHÂN VIÊN NGHIỆP VỤ!", "Thành công");
                        NhanVien fNhanVien = new NhanVien();
                        fNhanVien.Show();
                        this.Hide();
                    }
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác!", "Lỗi xác thực", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap_Click(sender, e);
            }
        }

        private void btnDangNhap_Click_1(object sender, EventArgs e)
        {

        }
    }
}