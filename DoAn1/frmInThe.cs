using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace DoAn1
{
    public partial class frmInThe : Form
    {
        Connection kn = new Connection();
        private string maTheCanIn = "";

        // Constructor nhận mã thẻ từ Form NhanVien
        public frmInThe(string maThe)
        {
            InitializeComponent();
            this.maTheCanIn = maThe;

            this.Load += new EventHandler(frmInThe_Load);
            btnInThe.Click += new EventHandler(btnInThe_Click);
        }

        private void frmInThe_Load(object sender, EventArgs e)
        {
            try
            {
                string query = $@"SELECT t.MaThe, n.TenKH, n.NgaySinh, n.GioiTinh, n.DiaChiThuongTru, t.MaKCB_BanDau, t.NgayBatDau, t.NgayKetThuc 
                                 FROM TheBHYT t JOIN NguoiThamGia n ON t.MaSoBHXH = n.MaSoBHXH 
                                 WHERE t.MaThe = '{maTheCanIn}'";

                DataTable dt = kn.truyvan(query);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    lblMaTheValue.Text = row["MaThe"].ToString();
                    lblHoTenValue.Text = row["TenKH"].ToString().ToUpper();
                    lblNgaySinhValue.Text = Convert.ToDateTime(row["NgaySinh"]).ToString("dd/MM/yyyy");
                    lblGioiTinhValue.Text = row["GioiTinh"].ToString();
                    lblDiaChiValue.Text = row["DiaChiThuongTru"].ToString();
                    lblKCBValue.Text = row["MaKCB_BanDau"].ToString();

                    string tuNgay = Convert.ToDateTime(row["NgayBatDau"]).ToString("dd/MM/yyyy");
                    string denNgay = Convert.ToDateTime(row["NgayKetThuc"]).ToString("dd/MM/yyyy");
                    lblHanSDValue.Text = $"Từ {tuNgay} đến {denNgay}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin in: " + ex.Message);
            }
        }

        private void btnInThe_Click(object sender, EventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();
            PrintDocument printDoc = new PrintDocument();

            printDoc.PrintPage += new PrintPageEventHandler(VeHinhTheLenGiay);
            printDialog.Document = printDoc;

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                printDoc.Print();
            }
        }

        private void VeHinhTheLenGiay(object sender, PrintPageEventArgs e)
        {
            Bitmap bmp = new Bitmap(pnlCard.Width, pnlCard.Height);
            pnlCard.DrawToBitmap(bmp, new Rectangle(0, 0, pnlCard.Width, pnlCard.Height));
            e.Graphics.DrawImage(bmp, 0, 0);
        }
    }
}