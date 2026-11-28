using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using PMQLCuaHangBanSach.DTO;
using PMQLCuaHangBanSach.DAO;

namespace PMQLCuaHangBanSach.BUS
{
    public class NhanVienBUS
    {
        public DataSet DanhSachNhanVien()
        {
            DataSet ds;
            NhanVienDAO NVDAO = new NhanVienDAO();
            ds = NVDAO.DanhSachNhanVien();

            return ds;
        }

        public int ThemNhanVien(NhanVienDTO NVDTO)
        {
            int kq;

            NhanVienDAO NVDAO = new NhanVienDAO();
            kq=NVDAO.ThemNhanVien(NVDTO);

            return kq;
        }

        public int SuaNhanVien(NhanVienDTO NVDTO)
        {
            int kq;

            NhanVienDAO NVDAO = new NhanVienDAO();
            kq = NVDAO.SuaNhanVien(NVDTO); 

            return kq;
        }

        public int XoaNhanVien(NhanVienDTO NVDTO)
        {
            int kq;

            NhanVienDAO NVDAO = new NhanVienDAO();
            kq = NVDAO.XoaNhanVien(NVDTO);

            return kq;
        }

        public DataSet TimNhanVien(NhanVienDTO NVDTO)
        {
            DataSet ds = new DataSet();

            NhanVienDAO NVDAO = new NhanVienDAO();

            ds = NVDAO.TimNhanVien(NVDTO);

            return ds;
        }
        public DataSet KtraAdmin(string Ma)
        {
            DataSet ds = new DataSet();

            NhanVienDAO NVDAO = new NhanVienDAO();

            ds = NVDAO.KtraAdmin(Ma);

            return ds;
        }
    }
}
