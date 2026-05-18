using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DoAn1
{
    class Connection
    {
        // Nhớ thay đổi chuỗi kết nối này cho đúng với máy của bạn nếu cần
        public static string chuoiketnoi = @"Data Source=DESKTOP-00HJ776;Initial Catalog=DoAn1;Integrated Security=True;Trust Server Certificate=True";
        SqlConnection con;
        DataTable dt;
        SqlDataAdapter da;
        SqlCommand cmd;

        public SqlConnection open()
        {
            if (con == null)
                con = new SqlConnection(chuoiketnoi);
            if (con.State == ConnectionState.Closed)
                con.Open();
            return con;
        }

        public void close()
        {
            if (con != null && con.State == ConnectionState.Open)
                con.Close();
        }

        public DataTable truyvan(string sql)
        {
            open();
            dt = new DataTable();
            cmd = new SqlCommand(sql, con);
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            close();
            return dt;
        }
    }
}