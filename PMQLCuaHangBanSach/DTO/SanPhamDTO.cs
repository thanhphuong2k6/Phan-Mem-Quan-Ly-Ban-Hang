using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMQLCuaHangBanSach.DTO
{
    public class SanPhamDTO
    {
        public string MaSanPham { set; get; }
        public string TenSanPham { set; get; }
        public string MaNhaSanXuat { set; get; }
        public decimal GiaNhap {  set; get; }

        public decimal GiaBan { set; get; }
        public int SoLuong { set; get; }
        public decimal KhuyenMai { set; get; }
        public decimal ThanhTien { get; set; }

        public SanPhamDTO()
        {
            MaSanPham = "";
            TenSanPham = "";
            MaNhaSanXuat = "";
            GiaNhap = 0;
            GiaBan = 0;
            SoLuong = 0;
            KhuyenMai = 0;
        }
    }
}
