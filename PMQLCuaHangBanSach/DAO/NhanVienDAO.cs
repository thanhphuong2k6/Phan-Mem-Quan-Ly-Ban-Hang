using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using PMQLCuaHangBanSach.DTO;
using System.Windows.Forms;

namespace PMQLCuaHangBanSach.DAO
{
    public class NhanVienDAO
    {
        public DataSet DanhSachNhanVien()
        {
            DataSet ds;
            string sSQL;

            sSQL = "SELECT MaNV, HoTen, GioiTinh, NgaySinh, Email, SDT, MatKhau FROM NhanVien where MaNV <> '1'";

            SqlConnection myConnection;
            myConnection = DataProvider.KetNoiCSDL();

            //kết nối CSDL ko thành công (lỗi)
            if (myConnection == null)
            {
                ds = null;
            }
            else
            {
                ds = DataProvider.XemDanhSach(sSQL, myConnection);

                //đóng kết nối CSDL
                myConnection.Close();
            }

            return ds;
        }


        public int ThemNhanVien(NhanVienDTO NVDTO)
        {
            int kq;
            string sSQL;

            kq = 1; //giả sử THÊM thành công

            sSQL = "INSERT INTO NhanVien (MaNV, HoTen, GioiTinh, NgaySinh, Email, SDT, MatKhau) VALUES('" + NVDTO.MaNhanVien + "',N'" + NVDTO.TenNhanVien + "',N'" + NVDTO.GioiTinh + "','" + NVDTO.NgaySinh + "','" + NVDTO.Email + "','" + NVDTO.DienThoai + "','" + NVDTO.MatKhau + "')";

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

        public int SuaNhanVien(NhanVienDTO NVDTO)
        {
            int kq = 1;
            
            string sSQL= "UPDATE NhanVien SET HoTen = N'"+NVDTO.TenNhanVien+"', GioiTinh = N'"+NVDTO.GioiTinh+"', NgaySinh = '"+NVDTO.NgaySinh+"', Email = '"+NVDTO.Email+"', SDT = '"+NVDTO.DienThoai+"', MatKhau = '"+NVDTO.MatKhau+"' WHERE MaNV = '"+NVDTO.MaNhanVien+"'"; 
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
            catch(Exception ex)
            {
                MessageBox.Show("Lỗi SỬA nhân viên. Chi Tiết: "+ex.Message);
            }

            return kq;
        }

        public int XoaNhanVien(NhanVienDTO NVDTO)
        {
            int kq = 1;

            string sSQL = "DELETE FROM NhanVien WHERE MaNV = '"+NVDTO.MaNhanVien+"'";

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
            catch(Exception ex)
            {
                MessageBox.Show("Lỗi! Xoá nhân viên. Chi tiết: "+ ex.Message);
            }

            return kq;
        }

        public DataSet TimNhanVien(NhanVienDTO NVDTO)
        {
            DataSet ds = new DataSet();

            string sSQL = "SELECT MaNV, HoTen, GioiTinh, NgaySinh, Email, SDT, MatKhau FROM NhanVien WHERE HoTen LIKE N'%" + NVDTO.TenNhanVien+ "%'";

            SqlConnection myConnection = DataProvider.KetNoiCSDL();

            ds = DataProvider.XemDanhSach(sSQL, myConnection);

            myConnection.Close();

            return ds;
        }

        public DataSet KtraAdmin(string Ma)
        {
            DataSet ds = new DataSet();

            SqlConnection myConnecction = DataProvider.KetNoiCSDL();

            string sSQL = $"SELECT VaiTro FROM NhanVien WHERE MaNV = '{Ma}'";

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
