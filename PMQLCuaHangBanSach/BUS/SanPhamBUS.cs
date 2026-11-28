using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using PMQLCuaHangBanSach.DTO;
using PMQLCuaHangBanSach.DAO;
using System.Data;

namespace PMQLCuaHangBanSach.BUS
{
    public class SanPhamBUS
    {
        public DataSet DanhSanPham()
        {
            DataSet ds = new DataSet();
            SanPhamDAO SPBUS = new SanPhamDAO();
            ds = SPBUS.DanhSanPham();

            return ds;
        }

        public int ThemSanPham(SanPhamDTO SPDTO)
        {
            SanPhamDAO SPDAO = new SanPhamDAO();
            int kq = SPDAO.ThemSanPham(SPDTO);
            return kq;
        }

        public int SuaSanPham(SanPhamDTO SPDTO)
        {
            SanPhamDAO SPDAO = new SanPhamDAO();
            int kq = SPDAO.SuaSanPham(SPDTO);
            return kq;
        }

        public int XoaSanPham(SanPhamDTO SPDTO)
        {
            SanPhamDAO SPDAO = new SanPhamDAO();
            int kq = SPDAO.XoaSanPham(SPDTO);
            return kq;
        }

        public DataSet TimSanPham(SanPhamDTO SPDTO)
        {
            SanPhamDAO SPDAO = new SanPhamDAO();
            DataSet ds = SPDAO.TimSanPham(SPDTO);
            return ds;
        }
        public DataSet ktraSlTheoMaSP(string Ma)
        {
            SanPhamDAO SPDAO = new SanPhamDAO();
            DataSet ds = SPDAO.ktraSlTheoMaSP(Ma);
            return ds;
        }

        public int CapNhatSoLuong(string Ma, int sl)
        {
            SanPhamDAO SPDAO = new SanPhamDAO();
            int kq = SPDAO.CapNhatSoLuong(Ma,sl);
            return kq;
        }
    }
}
