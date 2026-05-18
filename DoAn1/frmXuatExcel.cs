using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace DoAn1
{
    public partial class frmXuatExcel : Form
    {
        // Gọi class kết nối của bạn
        Connection kn = new Connection();

        public frmXuatExcel()
        {
            InitializeComponent();

            // Ép cấu trúc gắn kết sự kiện động bảo mật hệ thống
            this.Load += new EventHandler(frmXuatExcel_Load);
            cboLuaChonData.SelectedIndexChanged += new EventHandler(cboLuaChonData_SelectedIndexChanged);
            btnThucHienXuat.Click += new EventHandler(btnThucHienXuat_Click);
        }

        // 1. Khởi gán nạp danh mục dữ liệu báo cáo tài chính
        private void frmXuatExcel_Load(object sender, EventArgs e)
        {
            StyleDataGridView();
            cboLuaChonData.Items.Add("Báo cáo danh sách Phiếu thu Tiền BHYT");
            cboLuaChonData.Items.Add("Báo cáo danh sách Hồ sơ Nhân viên");
            cboLuaChonData.SelectedIndex = 0; // Tự động chọn phiếu thu tiền trước tiên
        }

        // Hàm làm đẹp bảng Preview
        private void StyleDataGridView()
        {
            dgvPreview.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 244, 248);
            dgvPreview.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPreview.DefaultCellStyle.SelectionBackColor = Color.FromArgb(46, 204, 113);
            dgvPreview.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvPreview.EnableHeadersVisualStyles = false;
            dgvPreview.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvPreview.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(43, 58, 66);
            dgvPreview.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPreview.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvPreview.RowTemplate.Height = 35;
        }

        // 2. Sự kiện rẽ nhánh nạp dữ liệu lên DataGridView khi thay đổi ComboBox
        private void cboLuaChonData_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cboLuaChonData.SelectedIndex == 0)
                {
                    // Lấy toàn bộ dòng tiền từ bảng Phiếu Thu tập trung quản lý tiền
                    string sqlPT = @"SELECT MaPhieuThu AS [Mã Phiếu Thu], MaNV AS [Mã NV Lập], 
                                            MaSoBHXH AS [Mã Số BHXH], SoThangDong AS [Số Tháng Đóng], 
                                            TongTien AS [Tổng Tiền Thu (VND)], TrangThaiThanhToan AS [Trạng Thái], 
                                            NgayLap AS [Ngày Lập Phiếu] 
                                     FROM PhieuThu";
                    dgvPreview.DataSource = kn.truyvan(sqlPT);
                }
                else
                {
                    // Lấy danh sách nhân sự
                    string sqlNV = @"SELECT MaNV AS [Mã NV], TenNV AS [Họ Tên Nhân Viên], 
                                            SDT AS [Số Điện Thoại], DiaChi AS [Địa Chỉ Cư Trú], 
                                            Email AS [Tài Khoản Email] 
                                     FROM NhanVien";
                    dgvPreview.DataSource = kn.truyvan(sqlNV);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp dữ liệu xem trước: " + ex.Message, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 3. Thuật toán kết xuất mảng dữ liệu Grid thẳng ra tệp tin Excel
        private void btnThucHienXuat_Click(object sender, EventArgs e)
        {
            if (dgvPreview.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu hiển thị để thực hiện kết xuất file!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel Files (*.xls)|*.xls"; // Định dạng file bảng tính chuẩn
            saveFileDialog.FileName = "BaoCao_HeThong_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Sử dụng StringBuilder để dựng luồng văn bản tab-delimited mã hóa nhanh, không lo treo RAM
                    StringBuilder stringBuilder = new StringBuilder();

                    // Bước 3.1: Ghi hàng tiêu đề cột (Header)
                    for (int i = 0; i < dgvPreview.Columns.Count; i++)
                    {
                        stringBuilder.Append(dgvPreview.Columns[i].HeaderText + "\t");
                    }
                    stringBuilder.Append("\n");

                    // Bước 3.2: Duyệt vòng lặp ghi từng dòng dữ liệu tài chính/con người
                    for (int i = 0; i < dgvPreview.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgvPreview.Columns.Count; j++)
                        {
                            if (dgvPreview.Rows[i].Cells[j].Value != null)
                            {
                                // Lấy giá trị chuỗi ô nạp vào luồng dữ liệu
                                string val = dgvPreview.Rows[i].Cells[j].Value.ToString();
                                // Xử lý loại bỏ xuống dòng trong ô nếu có để tránh vỡ cấu trúc bảng Excel
                                val = val.Replace("\r", "").Replace("\n", " ");
                                stringBuilder.Append(val + "\t");
                            }
                            else
                            {
                                stringBuilder.Append("" + "\t");
                            }
                        }
                        stringBuilder.Append("\n");
                    }

                    // Xuất tệp tin ghi xuống ổ cứng bằng bảng mã UTF-8 bảo toàn tiếng Việt có dấu
                    File.WriteAllText(saveFileDialog.FileName, stringBuilder.ToString(), Encoding.UTF8);

                    MessageBox.Show("Kết xuất tệp tin báo cáo Excel thành công !", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // Đóng form popup xuất dữ liệu
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Thao tác xuất tệp tin thất bại! Chi tiết lỗi: " + ex.Message, "Lỗi thực thi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}