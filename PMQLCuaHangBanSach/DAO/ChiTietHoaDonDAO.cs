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
    public class ChiTietHoaDonDAO
    {
        public DataSet XemDSChiTietHoaDon()
        {
            DataSet ds;
            SqlConnection myConnecction = DataProvider.KetNoiCSDL();
            string sSQL = "SELECT ct.MaSP, TenSP, ct.SoLuong, DonGia, ThanhTien, ct.KhuyenMai FROM ChiTietHoaDon ct JOIN SanPham ON ct.MaSP = SanPham.MaSP";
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

        public int ThemCTHD(ChiTietHoaDonDTO CTHD_DTO)
        {
            int kq;
            string sSQL;

            kq = 1;

            sSQL = $"INSERT INTO ChiTietHoaDon VALUES('{CTHD_DTO.MaHD}','{CTHD_DTO.MaSP}',{CTHD_DTO.SoLuong},{CTHD_DTO.DonGia},{CTHD_DTO.ThanhTien},{CTHD_DTO.KhuyenMai})";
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
                MessageBox.Show("Lỗi thêm Chi tiết hoá đơn. Chi tiết: " + ex.Message);
            }

            return kq;
        }

        public DataSet TimCTHD(int Ma)
        {
            DataSet ds = new DataSet();

            string sSQL = $"  SELECT * FROM ChiTietHoaDon WHERE MaHD = {Ma}";

            SqlConnection myConnection = DataProvider.KetNoiCSDL();

            ds = DataProvider.XemDanhSach(sSQL, myConnection);

            myConnection.Close();

            return ds;
        }


    }
}
