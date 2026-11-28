using PMQLCuaHangBanSach.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMQLCuaHangBanSach.DAO
{
    public class HoaDonDAO
    {

        public DataSet XemDanhHoaDon()
        {
            DataSet ds;
            SqlConnection myConnecction = DataProvider.KetNoiCSDL();
            string sSQL = "SELECT * FROM HoaDon";
            if (myConnecction == null)
            {
                ds = null;
            }
            else
            {
                ds = DataProvider.XemDanhSach(sSQL, myConnecction);
                myConnecction.Close();
            }
            return ds;
        }
        public int ThemHoaDon(HoaDonDTO HD_DTO)
        {
            int maHoaDonMoi = 0; // Biến để chứa mã tự tăng
            SqlConnection myConnection = DataProvider.KetNoiCSDL();

            if (myConnection == null) return 0;

            try
            {
                // Lệnh Insert kèm lấy mã (SCOPE_IDENTITY)
                string sql = "INSERT INTO HoaDon VALUES(GETDATE(), '" + HD_DTO.MaKhachHang + "','" + HD_DTO.MaNhanVien + "', " + HD_DTO.ThanhTien + "); SELECT SCOPE_IDENTITY();";

                SqlCommand cmd = new SqlCommand(sql, myConnection);

                // ExecuteScalar sẽ chạy lệnh trên và trả về cái mã vừa được tạo
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    maHoaDonMoi = Convert.ToInt32(result);
                }

                myConnection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu hóa đơn: " + ex.Message);
            }

            return maHoaDonMoi; // Trả về cái mã đó (nếu = 0 nghĩa là lỗi)
        }

        public DataSet NamLapHoaDon()
        {
            DataSet ds = new DataSet();
            
            SqlConnection myConnecction = DataProvider.KetNoiCSDL();

            string sSQL = "SELECT DISTINCT YEAR(NgayBan) AS NamBan FROM HoaDon";

            if (myConnecction == null)
            {
                ds = null;
            }
            else
            {
                ds = DataProvider.XemDanhSach(sSQL, myConnecction);
                myConnecction.Close();
            }
            return ds;
        }
        public DataSet ThangLapHoaDon(int nam)
        {
            DataSet ds = new DataSet();

            SqlConnection myConnecction = DataProvider.KetNoiCSDL();

            string sSQL = $"SELECT DISTINCT MONTH(NgayBan) AS ThangBan FROM HoaDon WHERE YEAR(NgayBan) = {nam} GROUP BY MONTH(NgayBan)";

            if (myConnecction == null)
            {
                ds = null;
            }
            else
            {
                ds = DataProvider.XemDanhSach(sSQL, myConnecction);
                myConnecction.Close();
            }
            return ds;
        }
        public DataSet ChiPhi(int thang, int nam)
        {
            DataSet ds = new DataSet();

            SqlConnection myConnecction = DataProvider.KetNoiCSDL();

            string sSQL = $"SELECT SUM(CT.SoLuong*SP.GiaNhap) AS ChiPhi FROM HoaDon HD JOIN ChiTietHoaDon CT ON HD.MaHD=CT.MaHD JOIN SanPham SP ON SP.MaSP=CT.MaSP WHERE MONTH(NgayBan)={thang} AND YEAR(NgayBan)={nam}";

            if (myConnecction == null)
            {
                ds = null;
            }
            else
            {
                ds = DataProvider.XemDanhSach(sSQL, myConnecction);
                myConnecction.Close();
            }
            return ds;
        }
        public DataSet DoanhThu(int thang, int nam)
        {
            DataSet ds = new DataSet();

            SqlConnection myConnecction = DataProvider.KetNoiCSDL();

            string sSQL = $"SELECT SUM(ThanhTien) AS TongThanhTien FROM HoaDon WHERE MONTH(NgayBan)={thang} AND YEAR(NgayBan)={nam}";

            if (myConnecction == null)
            {
                ds = null;
            }
            else
            {
                ds = DataProvider.XemDanhSach(sSQL, myConnecction);
                myConnecction.Close();
            }
            return ds;
        }

        public DataSet SoLuongHoaDon(int thang, int nam)
        {
            DataSet ds = new DataSet();

            SqlConnection myConnecction = DataProvider.KetNoiCSDL();

            string sSQL = $"SELECT COUNT(*) AS SoHoaDon FROM HoaDon WHERE MONTH(NgayBan)={thang} AND YEAR(NgayBan)={nam}";

            if (myConnecction == null)
            {
                ds = null;
            }
            else
            {
                ds = DataProvider.XemDanhSach(sSQL, myConnecction);
                myConnecction.Close();
            }
            return ds;
        }
    }
}
