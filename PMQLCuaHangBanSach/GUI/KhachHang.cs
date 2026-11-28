using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using PMQLCuaHangBanSach.DTO;
using PMQLCuaHangBanSach.BUS;

namespace PMQLCuaHangBanSach.GUI
{
    public partial class KhachHang : Form
    {
        public KhachHang()
        {
            InitializeComponent();
        }
        public void Grid()
        {
            KhachHangBUS KHBUS = new KhachHangBUS();
            DataSet ds = KHBUS.XemDanhSachKhachHang();

            grid_DanhSach.DataSource = ds.Tables[0];
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            KhachHangDTO KHDTO = new KhachHangDTO();
            KHDTO.MaKhachHang = txt_Makh.Text;
            KHDTO.TenKhachHang = txt_TenKH.Text;
            KHDTO.Email = txt_Email.Text;
            KHDTO.DiaChi = txt_DiaChi.Text;
            KHDTO.DienThoai = txt_DienThoai.Text;

            KhachHangBUS KHBUS = new KhachHangBUS();
            int kq = KHBUS.ThemKhachHang(KHDTO);

            if(kq == 0)
            {
                MessageBox.Show("Thêm khách hàng thất bại!");
            }
            else
            {
                MessageBox.Show("Thêm khách hàng thành công.");
                Grid();
            }
        }

        private void KhachHang_Load(object sender, EventArgs e)
        {
            Grid();
        }

        private void grid_DanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            String sMaKH, sTenKH, sEmail, sDiaChi, sDienThoai;

            sMaKH = grid_DanhSach.CurrentRow.Cells[0].Value.ToString();
            sTenKH = grid_DanhSach.CurrentRow.Cells[1].Value.ToString();
            sEmail = grid_DanhSach.CurrentRow.Cells[2].Value.ToString();
            sDiaChi = grid_DanhSach.CurrentRow.Cells[3].Value.ToString();
            sDienThoai = grid_DanhSach.CurrentRow.Cells[4].Value.ToString();

            txt_Makh.Text = sMaKH;
            txt_TenKH.Text = sTenKH;
            txt_Email.Text = sEmail;
            txt_DiaChi.Text = sDiaChi;
            txt_DienThoai.Text = sDienThoai;
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            KhachHangDTO KHDTO = new KhachHangDTO();
            KHDTO.MaKhachHang = txt_Makh.Text;
            KHDTO.TenKhachHang = txt_TenKH.Text;
            KHDTO.Email = txt_Email.Text;
            KHDTO.DiaChi = txt_DiaChi.Text;
            KHDTO.DienThoai = txt_DienThoai.Text;

            KhachHangBUS KHBUS = new KhachHangBUS();
            int kq = KHBUS.CapNhatKhachHang(KHDTO);

            if(kq==0)
            {
                MessageBox.Show("Cập nhật khách hàng thất bại!");
            }
            else
            {
                MessageBox.Show("Cập nhật khách hàng thành công.");
                Grid();
            } 
                
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("Bạn có chắc muốn Xoá không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dlg == DialogResult.Yes)
            {

                KhachHangDTO KHDTO = new KhachHangDTO();
                KHDTO.MaKhachHang = txt_Makh.Text;

                KhachHangBUS KHBUS = new KhachHangBUS();
                int kq = KHBUS.XoaKhachHang(KHDTO);

                if (kq == 0)
                {
                    MessageBox.Show("Xoá khách hàng thất bại!");
                }
                else
                {
                    MessageBox.Show("Xoá khách hàng thành công.");
                    Grid();
                }
            }
        }

        private void btn_LamMoi_Click(object sender, EventArgs e)
        {
            txt_Makh.Text = "";
            txt_TenKH.Text = "";
            txt_Email.Text = "";
            txt_DiaChi.Text = "";
            txt_DienThoai.Text = "";
            txt_Tim.Text = "";
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("Bạn có chắc muốn thoát không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dlg == DialogResult.Yes)
            {
                Application.Exit();
            }
            
        }

        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("Bạn có chắc muốn quay lại không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dlg == DialogResult.Yes)
            {
                Close();
            }
        }

        private void btn_Tim_Click(object sender, EventArgs e)
        {
            KhachHangDTO KHDTO = new KhachHangDTO();

            KHDTO.TenKhachHang = txt_Tim.Text;

            KhachHangBUS KHBUS = new KhachHangBUS();

            DataSet ds = KHBUS.TimKhachHang(KHDTO);

            grid_DanhSach.DataSource = ds.Tables[0];
        }
    }
}
