using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMQLCuaHangBanSach.DTO
{
    public class NhanVienDTO
    {
        public string MaNhanVien { set; get; }
        public string TenNhanVien { set; get; }
        public string GioiTinh { set; get; }
        public DateTime NgaySinh { set; get; }
        public string Email { set; get; }
        public string DienThoai { set; get; }
        public string MatKhau {  set; get; }


        public NhanVienDTO()
        {
            MaNhanVien = "";
            TenNhanVien = "";
            GioiTinh = "";
            NgaySinh = new DateTime(1900, 1, 1);
            Email = "";
            DienThoai = "";
            MatKhau = "";
        }
    }
}
