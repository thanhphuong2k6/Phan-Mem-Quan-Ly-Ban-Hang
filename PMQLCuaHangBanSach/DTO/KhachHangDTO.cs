using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace PMQLCuaHangBanSach.DTO
{
    public class KhachHangDTO
    {
        public string MaKhachHang { get; set; }
        public string TenKhachHang { get;set; }
        public string Email { get; set; }
        public string DiaChi {  get; set; } 
        public string DienThoai { get; set; }
        public KhachHangDTO() 
        {
            MaKhachHang = "";
            TenKhachHang = "";
            Email = "";
            DiaChi = "";
            DienThoai="";
        }
    }
}
