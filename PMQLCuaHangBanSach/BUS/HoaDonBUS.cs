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
    public class HoaDonBUS
    {
        public DataSet XemDanhHoaDon()
        {
            HoaDonDAO HD_DAO = new HoaDonDAO();
            DataSet ds = HD_DAO.XemDanhHoaDon();
            return ds;
        }
        public int ThemHoaDon(HoaDonDTO HD_DTO)
        {
            HoaDonDAO HD_DAO = new HoaDonDAO();
            int kq = HD_DAO.ThemHoaDon(HD_DTO);
            return kq;
        }
        public DataSet NamLapHoaDon()
        {
            HoaDonDAO HD_DAO = new HoaDonDAO();
            DataSet ds = HD_DAO.NamLapHoaDon();
            return ds;
        }
        public DataSet ThangLapHoaDon(int nam)
        {
            HoaDonDAO HD_DAO = new HoaDonDAO();
            DataSet ds = HD_DAO.ThangLapHoaDon(nam);
            return ds;
        }
        public DataSet ChiPhi(int thang, int nam)
        {
            HoaDonDAO HD_DAO = new HoaDonDAO();
            DataSet ds = HD_DAO.ChiPhi(thang,nam);
            return ds;
        }
        public DataSet DoanhThu(int thang, int nam)
        {
            HoaDonDAO HD_DAO = new HoaDonDAO();
            DataSet ds = HD_DAO.DoanhThu(thang, nam);
            return ds;
        }
        public DataSet SoLuongHoaDon(int thang, int nam)
        {
            HoaDonDAO HD_DAO = new HoaDonDAO();
            DataSet ds = HD_DAO.SoLuongHoaDon(thang, nam);
            return ds;
        }
    }
}
