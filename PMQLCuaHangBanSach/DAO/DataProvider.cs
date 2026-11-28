using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMQLCuaHangBanSach.DAO
{
    public class DataProvider
    {
        public static SqlConnection KetNoiCSDL()
        {
            SqlConnection myConnection;
            myConnection = null; //chưa có kết nối CSDL

            try
            {
                string scon = "Data Source=DESKTOP-8F0LUUF\\SQLEXPRESS;Initial Catalog=CuaHangBanSach;Integrated Security=True";

                myConnection = new SqlConnection(scon);

                //mở kết nối CSDL
                myConnection.Open();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL. Chi tiết: " + ex.Message);
            }
            return myConnection;
        }

        public static int ThucThiTruyVan(string sSQL, SqlConnection myConnection)
        {
            int kq;
            kq = 1; //thành công

            //bẩy lỗi
            try
            {

                //sSQL: INSERT, DELETE, UPDATE
                //thực thi truy vấn
                SqlCommand myCommand = new SqlCommand(sSQL, myConnection);
                kq = myCommand.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                kq = 0; //lỗi

                MessageBox.Show("Lỗi thực thi truy vấn. Chi tiết: " + ex.Message);
            }

            return kq;
        }


        //sử dụng cho SELECT
        // SqlConnection, SqlDataAdapter
        public static DataSet XemDanhSach(string sSQL, SqlConnection myConnection)
        {
            DataSet ds = new DataSet();

            //bẩy lỗi
            try
            {

                //bộ tương thích
                SqlDataAdapter da = new SqlDataAdapter(sSQL, myConnection);

                //điền dữ liệu vào DataSet
                da.Fill(ds);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi truy xuất dữ liệu. Chi tiết: " + ex.Message);
                ds = null;
            }

            return ds;
        }


        public string kiemtradangnhap(string sEmail, string sMatKhau)
        {
            using (SqlConnection myConnection = KetNoiCSDL())
            {
                string sql = "SELECT MaNV FROM NhanVien WHERE Email= '" + sEmail + "' AND MatKhau= '" + sMatKhau + "'";
                SqlCommand cmd = new SqlCommand(sql, myConnection);

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    return result.ToString();
                }
                else
                {
                    return "";
                }
            }
        }

        

    }
}
