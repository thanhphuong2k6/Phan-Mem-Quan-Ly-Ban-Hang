using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMQLCuaHangBanSach.DTO
{
    public class HoaDonDTO
    {   
        public int MaHoaDon {  get; set; }
        public string NgayBan {  get; set; }
        public string MaKhachHang {  get; set; }
        public string MaNhanVien { get; set; }
        public decimal ThanhTien {  get; set; }
        public HoaDonDTO() 
        {
            MaHoaDon = 0;
            NgayBan = "1900-01-01";
            MaKhachHang = "";
            MaNhanVien = "";
            ThanhTien = 0;
        }
    }
}
