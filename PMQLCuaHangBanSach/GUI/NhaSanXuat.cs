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
    public partial class NhaSanXuat : Form
    {
        public NhaSanXuat()
        {
            InitializeComponent();
        }
        public void grid()
        {
            NhaSanXuatBUS NSXBUS = new NhaSanXuatBUS();
            DataSet ds = NSXBUS.DanhSachNhaSanXuat();

            grid_DanhSach.DataSource = ds.Tables[0];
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

        private void btn_LamMoi_Click(object sender, EventArgs e)
        {
            txt_MaNSX.Text = "";
            txt_TenNSX.Text = "";
            txt_DiaChi.Text = "";
            txt_DienThoai.Text = "";
            txt_Tim.Text = "";
        }

        private void NhaSanXuat_Load(object sender, EventArgs e)
        {
            grid();
        }

        private void grid_DanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string sMaNSX, sTenNSX, sDiaChi, sDienThoai;
            sMaNSX =grid_DanhSach.CurrentRow.Cells[0].Value.ToString();
            sTenNSX = grid_DanhSach.CurrentRow.Cells[1].Value.ToString();
            sDiaChi = grid_DanhSach.CurrentRow.Cells[2].Value.ToString();
            sDienThoai = grid_DanhSach.CurrentRow.Cells[3].Value.ToString();

            txt_MaNSX.Text = sMaNSX;
            txt_TenNSX.Text = sTenNSX;
            txt_DiaChi.Text = sDiaChi;
            txt_DienThoai.Text = sDienThoai;
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            NhaSanXuatDTO NSXDTO = new NhaSanXuatDTO();

            NSXDTO.MaNhaSanXuat = txt_MaNSX.Text;
            NSXDTO.TenNhaSanXuat = txt_TenNSX.Text;
            NSXDTO.DiaChi = txt_DiaChi.Text;
            NSXDTO.Dienthoai = txt_DienThoai.Text;

            NhaSanXuatBUS NSXBUS = new NhaSanXuatBUS();
            int kq = NSXBUS.ThemNhaSanXuat(NSXDTO);

            if(kq == 0)
            {
                MessageBox.Show("Thêm nhà sản xuất thất bại!");   
            }
            else
            {
                MessageBox.Show("Thêm nhà sản xuất thành công.");
                grid();
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            NhaSanXuatDTO NSXDTO = new NhaSanXuatDTO();

            NSXDTO.MaNhaSanXuat = txt_MaNSX.Text;
            NSXDTO.TenNhaSanXuat = txt_TenNSX.Text;
            NSXDTO.DiaChi = txt_DiaChi.Text;
            NSXDTO.Dienthoai = txt_DienThoai.Text;

            NhaSanXuatBUS NSXBUS = new NhaSanXuatBUS();
            int kq = NSXBUS.SuaNhaSanXuat(NSXDTO);

            if(kq == 0)
            {
                MessageBox.Show("Sửa nhà sản xuất thất bại!");
            } 
            else
            {
                MessageBox.Show("Sửa nhà sản xuất thành công.");
                grid();
            }    
                
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("Bạn có chắc muốn Xoá không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dlg == DialogResult.Yes)
            {
                NhaSanXuatDTO NSXDTO = new NhaSanXuatDTO();

                NSXDTO.MaNhaSanXuat = txt_MaNSX.Text;

                NhaSanXuatBUS NSXBUS = new NhaSanXuatBUS();
                int kq = NSXBUS.XoaNhaSanXuat(NSXDTO);
                if (kq == 0)
                {
                    MessageBox.Show("Xoá nhà sản xuất thất bại!");
                }
                else
                {
                    MessageBox.Show("Xoá nhà sản xuất thành công.");
                    grid();
                }
            }
        }

        private void btn_Tim_Click(object sender, EventArgs e)
        {
            NhaSanXuatDTO NSXDTO = new NhaSanXuatDTO();

            NSXDTO.TenNhaSanXuat = txt_Tim.Text;

            NhaSanXuatBUS NSXBUS = new NhaSanXuatBUS();

            DataSet ds = NSXBUS.TimNhaSanXuat(NSXDTO);

            grid_DanhSach.DataSource = ds.Tables[0];
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}
