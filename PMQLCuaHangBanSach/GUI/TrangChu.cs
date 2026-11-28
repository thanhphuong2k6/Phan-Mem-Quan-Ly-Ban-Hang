using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMQLCuaHangBanSach.GUI
{
    public partial class TrangChu : Form
    {
        public string MaNVDangNHap = "";
        public TrangChu(string manv)
        {
            InitializeComponent();
            MaNVDangNHap = manv;
        }
       
        private void btn_NhanVien_Click(object sender, EventArgs e)
        {
            NhanVien frm = new NhanVien();
            frm.Show();
        }

        private void btn_DangXuat_Click(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("Bạn có chắc muốn đăng xuất!","Thông báo!",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);
            if(dlg==DialogResult.Yes)
            {
                Close();
            }    
            
            
        }

        private void btn_KhachHang_Click(object sender, EventArgs e)
        {
            KhachHang frm = new KhachHang();
            frm.Show();
        }

        private void btn_NhaCungCap_Click(object sender, EventArgs e)
        {
            NhaSanXuat frm = new NhaSanXuat();
            frm.Show();
        }

        private void btn_KhoHang_Click(object sender, EventArgs e)
        {
            SanPham frm = new SanPham(MaNVDangNHap);
            frm.Show();
        }

        private void btn_DoanhThu_Click(object sender, EventArgs e)
        {
            DoanhThu frm = new DoanhThu();
            frm.Show();
        }

        private void btn_HoaDon_Click(object sender, EventArgs e)
        {
            QLHoaDon frm = new QLHoaDon();
            frm.Show();
        }
    }
}
