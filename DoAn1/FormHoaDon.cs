using System;
using System.Data;
using System.Windows.Forms;

namespace DoAn1
{
    public partial class FormHoaDon : Form
    {
        Connection kn = new Connection();
        private string maTheNhanDuoc;

        public FormHoaDon(string maThe)
        {
            InitializeComponent();
            this.maTheNhanDuoc = maThe;
            this.Load += new EventHandler(FormHoaDon_Load);
            btnDong.Click += new EventHandler(btnDong_Click);
        }

        private void FormHoaDon_Load(object sender, EventArgs e)
        {
            HienThiChiTietHoaDon();
        }

        private void HienThiChiTietHoaDon()
        {
            try
            {
                string query = $@"SELECT p.MaPhieuThu, k.TenKH, p.NgayLap, p.SoThangDong, p.TongTien, nv.TenNV
                                  FROM PhieuThu p
                                  JOIN NguoiThamGia k ON p.MaSoBHXH = k.MaSoBHXH
                                  JOIN NhanVien nv ON p.MaNV = nv.MaNV
                                  WHERE p.MaThe = '{maTheNhanDuoc}'";

                DataTable dt = kn.truyvan(query);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    lblMaPhieu.Text = "MÃ HÓA ĐƠN: " + row["MaPhieuThu"].ToString();
                    lblTenKhachHang.Text = "Khách hàng: " + row["TenKH"].ToString();
                    lblNgayLap.Text = "Ngày thu tiền: " + Convert.ToDateTime(row["NgayLap"]).ToString("dd/MM/yyyy");
                    lblSoThang.Text = "Số tháng đóng bảo hiểm: " + row["SoThangDong"].ToString() + " tháng";
                    lblTongTien.Text = "Tổng tiền thực thu: " + string.Format("{0:N0}", row["TongTien"]) + " VNĐ";
                    lblNhanVien.Text = "Nhân viên lập phiếu: " + row["TenNV"].ToString();
                    lblMaThe.Text = "Áp dụng cho thẻ: " + maTheNhanDuoc;
                }
                else
                {
                    MessageBox.Show("Thẻ này hiện tại chưa được liên kết với thông tin hóa đơn phiếu thu nào trong hệ thống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy dữ liệu hóa đơn từ hệ thống: " + ex.Message, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}