using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMQLCuaHangBanSach.DTO
{
    public class ChiTietHoaDonDTO
    {
        public int MaHD { set; get; }
        public string MaSP { set; get; }
        public int SoLuong { set; get; }
        public decimal DonGia { set; get; }
        public decimal ThanhTien { set; get; }
        public decimal KhuyenMai { set; get; }

        public ChiTietHoaDonDTO() 
        {
            MaHD = 0;
            MaSP = "";
            SoLuong = 0;
            DonGia = 0;
            ThanhTien = 0;
            KhuyenMai = 0;
        }
    }
}
