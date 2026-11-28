using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PMQLCuaHangBanSach.DTO;

namespace PMQLCuaHangBanSach.DAO
{
    public class KhachHangDAO
    {
        public DataSet XemDanhSachKhachHang()
        {
            DataSet ds;
            SqlConnection myConnecction = DataProvider.KetNoiCSDL();
            string sSQL = "SELECT * FROM KhachHang";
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


        public int ThemKhachHang(KhachHangDTO KHDTO)
        { 
            int kq;
            string sSQL;

            kq = 1;

            sSQL = "INSERT INTO KhachHang VALUES ('"+KHDTO.MaKhachHang+"', N'"+ KHDTO.TenKhachHang+ "', '"+ KHDTO.Email+ "', N'"+KHDTO.DiaChi+"', '"+KHDTO.DienThoai+"')";

            try
            {
                SqlConnection myConnection = DataProvider.KetNoiCSDL();

                if (myConnection == null) //ko thể kết nối CSDL
                {
                    kq = 0; //lỗi kết nối
                }
                else
                {
                    //thực thi câu truy vấn
                    kq = DataProvider.ThucThiTruyVan(sSQL, myConnection);

                    myConnection.Close();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm sản phẩm. Chi tiết: " + ex.Message);
            }

            return kq;
        }


        public int CapNhatKhachHang(KhachHangDTO KHDTO)
        {
            int kq;
            string sSQL;

            kq = 1;

            sSQL = "UPDATE KhachHang SET TenKH = N'"+ KHDTO.TenKhachHang+ "', Email = '"+ KHDTO.Email + "', DiaChi = N'"+ KHDTO.DiaChi + "', DienThoai = '"+KHDTO.DienThoai+"' WHERE MaKH = '"+KHDTO.MaKhachHang+"'";

            try
            {
                SqlConnection myConnection = DataProvider.KetNoiCSDL();

                if (myConnection == null) //ko thể kết nối CSDL
                {
                    kq = 0; //lỗi kết nối
                }
                else
                {
                    //thực thi câu truy vấn
                    kq = DataProvider.ThucThiTruyVan(sSQL, myConnection);

                    myConnection.Close();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm sản phẩm. Chi tiết: " + ex.Message);
            }

            return kq;
        }

        public int XoaKhachHang(KhachHangDTO KHDTO)
        {
            int kq;
            string sSQL;

            kq = 1;

            sSQL = "DELETE FROM KhachHang WHERE MaKH = '"+ KHDTO.MaKhachHang+"'";

            try
            {
                SqlConnection myConnection = DataProvider.KetNoiCSDL();

                if (myConnection == null) //ko thể kết nối CSDL
                {
                    kq = 0; //lỗi kết nối
                }
                else
                {
                    //thực thi câu truy vấn
                    kq = DataProvider.ThucThiTruyVan(sSQL, myConnection);

                    myConnection.Close();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm sản phẩm. Chi tiết: " + ex.Message);
            }

            return kq;
        }

        public DataSet TimKhachHang(KhachHangDTO KHDTO)
        {
            DataSet ds = new DataSet();

            string sSQL = "SELECT * FROM KhachHang WHERE TenKH LIKE N'%" + KHDTO.TenKhachHang + "%'";

            SqlConnection myConnection = DataProvider.KetNoiCSDL();

            ds = DataProvider.XemDanhSach(sSQL, myConnection);

            myConnection.Close();

            return ds;
        }

        public DataSet TimKhachHangTheoMaKH(KhachHangDTO KHDTO)
        {
            DataSet ds = new DataSet();

            string sSQL = "SELECT * FROM KhachHang WHERE MaKH = '" + KHDTO.MaKhachHang + "'";

            SqlConnection myConnection = DataProvider.KetNoiCSDL();

            ds = DataProvider.XemDanhSach(sSQL, myConnection);

            myConnection.Close();

            return ds;
        }
    }
}
