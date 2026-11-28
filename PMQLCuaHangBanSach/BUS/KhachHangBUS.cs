
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using PMQLCuaHangBanSach.DAO;
using PMQLCuaHangBanSach.DTO;

namespace PMQLCuaHangBanSach.BUS
{
    public class KhachHangBUS
    {
        public DataSet XemDanhSachKhachHang()//Xem Danh sách tất cả khách hàng
        {
            KhachHangDAO KHDAO = new KhachHangDAO();
            DataSet ds = KHDAO.XemDanhSachKhachHang();

            return ds;
        }

        public int ThemKhachHang(KhachHangDTO KHDTO)//Thêm khách hàng
        {
            KhachHangDAO KHDAO = new KhachHangDAO();
            int kq = KHDAO.ThemKhachHang(KHDTO);
            return kq;
        }

        public int CapNhatKhachHang(KhachHangDTO KHDTO)//Sửa thông tin khách hàng
        {
            KhachHangDAO KHDAO = new KhachHangDAO();
            return KHDAO.CapNhatKhachHang(KHDTO);
        }

        public int XoaKhachHang(KhachHangDTO KHDTO)
        {
            KhachHangDAO KHDAO = new KhachHangDAO();
            return KHDAO.XoaKhachHang(KHDTO);
        }

        public DataSet TimKhachHang(KhachHangDTO KHDTO)
        {
            KhachHangDAO KHDAO = new KhachHangDAO();
            DataSet ds = KHDAO.TimKhachHang(KHDTO);
            return ds;
        }
        public DataSet TimKhachHangTheoMaKH(KhachHangDTO KHDTO)
        {
            KhachHangDAO KHDAO = new KhachHangDAO();
            DataSet ds = KHDAO.TimKhachHangTheoMaKH(KHDTO);
            return ds;
        }
    }
}
