using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMQLCuaHangBanSach.DTO
{
    public class NhaSanXuatDTO
    {
        public string MaNhaSanXuat {  get; set; }
        public string TenNhaSanXuat { get; set; }
        public string DiaChi { get; set; }
        public string Dienthoai {  get; set; }
        public NhaSanXuatDTO()
        {
            MaNhaSanXuat = "";
            TenNhaSanXuat = "";
            DiaChi = "";
            Dienthoai = "";
        }
    }
}
