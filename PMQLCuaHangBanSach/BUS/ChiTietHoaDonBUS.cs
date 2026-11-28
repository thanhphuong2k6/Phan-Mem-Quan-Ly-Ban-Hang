using PMQLCuaHangBanSach.DAO;
using PMQLCuaHangBanSach.DTO;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMQLCuaHangBanSach.BUS
{
    public class ChiTietHoaDonBUS
    {
        public DataSet XemDSChiTietHoaDon()//Xem Danh sách tất cả khách hàng
        {
            ChiTietHoaDonDAO CTHDDAO = new ChiTietHoaDonDAO();
            DataSet ds = CTHDDAO.XemDSChiTietHoaDon();

            return ds;
        }
        public int ThemCTHD(ChiTietHoaDonDTO CTHD_DTO)
        {
            ChiTietHoaDonDAO CTHD_DAO =new ChiTietHoaDonDAO();
            int kq = CTHD_DAO.ThemCTHD(CTHD_DTO);
            return kq;
        }
        public DataSet TimCTHD(int Ma)
        {
            ChiTietHoaDonDAO CTHDDAO = new ChiTietHoaDonDAO();
            DataSet ds = CTHDDAO.TimCTHD(Ma);

            return ds;
        }
    }
}
