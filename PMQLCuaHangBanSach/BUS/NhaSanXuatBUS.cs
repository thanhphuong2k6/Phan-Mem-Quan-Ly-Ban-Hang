using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

using PMQLCuaHangBanSach.DTO;
using PMQLCuaHangBanSach.DAO;
using System.Data.SqlTypes;

namespace PMQLCuaHangBanSach.BUS
{
    public class NhaSanXuatBUS
    {
        public DataSet DanhSachNhaSanXuat()
        {
            DataSet ds = new DataSet();

            NhaSanXuatDAO NSXDAO = new NhaSanXuatDAO();
            ds = NSXDAO.DanhSachNhaSanXuat();

            return ds;
        }

        public int ThemNhaSanXuat(NhaSanXuatDTO NSXDTO)
        {
            int kq;

            NhaSanXuatDAO NSXDAO = new NhaSanXuatDAO();
            kq=NSXDAO.ThemNhaSanXuat(NSXDTO);

            return kq;
        }

        public int SuaNhaSanXuat(NhaSanXuatDTO NSXDTO)
        {
            int kq;

            NhaSanXuatDAO NSXDAO = new NhaSanXuatDAO();
            kq = NSXDAO.SuaNhaSanXuat(NSXDTO);

            return kq;
        }

        public int XoaNhaSanXuat(NhaSanXuatDTO NSXDTO)
        {
            int kq;

            NhaSanXuatDAO NSXDAO = new NhaSanXuatDAO();
            kq = NSXDAO.XoaNhaSanXuat(NSXDTO);

            return kq;
        }

        public DataSet TimNhaSanXuat(NhaSanXuatDTO NSXDTO)
        {
            NhaSanXuatDAO NSXDAO= new NhaSanXuatDAO();
            DataSet ds = NSXDAO.TimNhaSanXuat(NSXDTO);

            return ds;
        }
    }
}
