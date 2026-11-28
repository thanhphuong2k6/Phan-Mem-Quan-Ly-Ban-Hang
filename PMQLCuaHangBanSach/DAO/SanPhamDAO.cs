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
    public class SanPhamDAO
    {
        public DataSet DanhSanPham()
        {
            DataSet ds = new DataSet();
            string sSQL = "SELECT MaSP, TenSP, TenNSX, GiaNhap, GiaBan, SoLuong, KhuyenMai FROM SanPham JOIN NhaSanXuat ON SanPham.MaNSX = NhaSanXuat.MaNSX";
            SqlConnection myConnection = DataProvider.KetNoiCSDL();
            if (myConnection == null)
            {
                ds = null;
            }
            else
            {
                ds = DataProvider.XemDanhSach(sSQL, myConnection);
                myConnection.Close();
            }

            return ds;
        }


        public int ThemSanPham(SanPhamDTO SPDTO)
        {
            int kq;
            string sSQL;

            kq = 1; //giả sử THÊM thành công

            sSQL = "INSERT INTO SanPham VALUES('"+SPDTO.MaSanPham+"',N'"+SPDTO.TenSanPham+"','"+SPDTO.MaNhaSanXuat+"',"+SPDTO.GiaNhap+","+SPDTO.GiaBan+","+SPDTO.SoLuong+","+SPDTO.KhuyenMai+")";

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


        public int SuaSanPham(SanPhamDTO SPDTO)
        {
            int kq = 1;

            string sSQL = "UPDATE SanPham SET TenSP = N'"+SPDTO.TenSanPham+"', MaNSX = '"+SPDTO.MaNhaSanXuat+"', GiaNhap = "+SPDTO.GiaNhap+", GiaBan = "+SPDTO.GiaBan+", SoLuong = "+SPDTO.SoLuong+", KhuyenMai = "+SPDTO.KhuyenMai+" WHERE MaSP = '"+SPDTO.MaSanPham+"'";
            try
            {
                SqlConnection myConnection = DataProvider.KetNoiCSDL();
                if (myConnection == null)
                {
                    kq = 0;
                }
                else
                {
                    kq = DataProvider.ThucThiTruyVan(sSQL, myConnection);

                    myConnection.Close();//Đóng kết nối
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi SỬA nhân viên. Chi Tiết: " + ex.Message);
            }

            return kq;
        }

        public int XoaSanPham(SanPhamDTO SPDTO)
        {
            int kq = 1;

            string sSQL = "DELETE FROM SanPham WHERE MaSP = '" + SPDTO.MaSanPham + "'";

            SqlConnection myConnection = DataProvider.KetNoiCSDL();

            try
            {
                if (myConnection == null)
                {
                    kq = 0;
                }
                else
                {
                    kq = DataProvider.ThucThiTruyVan(sSQL, myConnection);

                    myConnection.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi! Xoá nhân viên. Chi tiết: " + ex.Message);
            }

            return kq;
        }

        public DataSet TimSanPham(SanPhamDTO SPDTO)
        {
            DataSet ds;

            string sSQL = "SELECT * FROM SanPham WHERE TenSP LIKE N'%" + SPDTO.TenSanPham + "%'";

            SqlConnection myConnection = DataProvider.KetNoiCSDL();

            ds = DataProvider.XemDanhSach(sSQL, myConnection);

            myConnection.Close();

            return ds;
        }

        public DataSet ktraSlTheoMaSP(string Ma)
        {
            DataSet ds = new DataSet();
            string sSQL = $"SELECT SoLuong FROM SanPham where MaSP = '{Ma}'";
            SqlConnection myConnection = DataProvider.KetNoiCSDL();
            if (myConnection == null)
            {
                ds = null;
            }
            else
            {
                ds = DataProvider.XemDanhSach(sSQL, myConnection);
                myConnection.Close();
            }

            return ds;
        }
        public int CapNhatSoLuong(string Ma, int sl)
        {
            int kq = 1;

            string sSQL = $"UPDATE SanPham SET SoLuong = SoLuong - {sl} WHERE MaSP = '{Ma}'";
            try
            {
                SqlConnection myConnection = DataProvider.KetNoiCSDL();
                if (myConnection == null)
                {
                    kq = 0;
                }
                else
                {
                    kq = DataProvider.ThucThiTruyVan(sSQL, myConnection);

                    myConnection.Close();//Đóng kết nối
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi SỬA nhân viên. Chi Tiết: " + ex.Message);
            }

            return kq;
        }
    }
}
