using PMQLCuaHangBanSach.BUS;
using PMQLCuaHangBanSach.DTO;
using PMQLCuaHangBanSach.GUI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMQLCuaHangBanSach
{
    public partial class SanPham : Form
    {
        public string MaNVDangNHap = "";
        public SanPham(string maNV)
        {
            InitializeComponent();
            MaNVDangNHap = maNV;
        }
        public void grid()
        {
            SanPhamBUS SPBUS = new SanPhamBUS();
            DataSet ds = SPBUS.DanhSanPham();
            //Hiển thị
            grid_DanhSach.DataSource = ds.Tables[0];
        }

        private void SanPham_Load(object sender, EventArgs e)
        {
            grid();
            HienDSNhaSanXuat();
        }
        public void HienDSNhaSanXuat()
        {
            NhaSanXuatBUS NSXBUS = new NhaSanXuatBUS();
            DataSet ds = NSXBUS.DanhSachNhaSanXuat();

            cb_NSX.DataSource = ds.Tables[0];

            cb_NSX.DisplayMember = "TenNSX";
            cb_NSX.ValueMember = "MaNSX";

        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            SanPhamDTO SPDTO = new SanPhamDTO();
            SPDTO.MaSanPham=txt_MaSP.Text;
            SPDTO.TenSanPham=txt_TenSP.Text;
            SPDTO.MaNhaSanXuat=cb_NSX.SelectedValue.ToString();
            SPDTO.GiaNhap = decimal.Parse(txt_GiaNhap.Text);
            SPDTO.GiaBan = decimal.Parse(txt_GiaBan.Text);
            SPDTO.SoLuong = int.Parse(txt_SoLuong.Text);
            SPDTO.KhuyenMai = decimal.Parse(txt_KhuyenMai.Text);

            SanPhamBUS SPBUS = new SanPhamBUS();
            int kq = SPBUS.ThemSanPham(SPDTO);
            if(kq == 0)
            {
                MessageBox.Show("Thêm sản phẩm thất bại!");
            }
            else
            {
                MessageBox.Show("Thêm sản phẩm thành công.");
                grid();
            }
        }

        private void btn_Tim_Click(object sender, EventArgs e)
        {
            SanPhamDTO SPDTO = new SanPhamDTO();
            
            SPDTO.TenSanPham = txt_Tim.Text;

            SanPhamBUS SPBUS = new SanPhamBUS();
            DataSet ds = SPBUS.TimSanPham(SPDTO);

            grid_DanhSach.DataSource = ds.Tables[0];

        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            SanPhamDTO SPDTO = new SanPhamDTO();
            SPDTO.MaSanPham = txt_MaSP.Text;
            SPDTO.TenSanPham = txt_TenSP.Text;
            SPDTO.MaNhaSanXuat = cb_NSX.SelectedValue.ToString();
            SPDTO.GiaNhap = decimal.Parse(txt_GiaNhap.Text);
            SPDTO.GiaBan = decimal.Parse(txt_GiaBan.Text);
            SPDTO.SoLuong = int.Parse(txt_SoLuong.Text);
            SPDTO.KhuyenMai = decimal.Parse(txt_KhuyenMai.Text);

            SanPhamBUS SPBUS = new SanPhamBUS();
            int kq = SPBUS.SuaSanPham(SPDTO);
            if (kq == 0)
            {
                MessageBox.Show("Cập nhật sản phẩm thất bại!");
            }
            else
            {
                MessageBox.Show("Cập nhật sản phẩm thành công.");
                grid();
            }
        }

        private void grid_DanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string sMaSP, sTenSP, sMaNSX;
            int iSoLuong;
            decimal GiaBan, GiaNhap, KhuyenMai;
            sMaSP = grid_DanhSach.CurrentRow.Cells[0].Value.ToString();
            sTenSP = grid_DanhSach.CurrentRow.Cells[1].Value.ToString();
            sMaNSX = grid_DanhSach.CurrentRow.Cells[2].Value.ToString();
            GiaNhap = (decimal)grid_DanhSach.CurrentRow.Cells[3].Value;
            GiaBan = (decimal)grid_DanhSach.CurrentRow.Cells[4].Value;
            iSoLuong = (int)grid_DanhSach.CurrentRow.Cells[5].Value;
            KhuyenMai = (decimal)grid_DanhSach.CurrentRow.Cells[6].Value;

            txt_MaSP.Text = sMaSP;
            txt_TenSP.Text = sTenSP;
            cb_NSX.Text = sMaNSX;
            txt_GiaNhap.Text = GiaNhap.ToString();
            txt_GiaBan.Text = GiaBan.ToString();
            txt_SoLuong.Value = iSoLuong;
            txt_KhuyenMai.Value = KhuyenMai;
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("Bạn có chắc muốn Xoá không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dlg == DialogResult.Yes)
            {
                SanPhamDTO SPDTO = new SanPhamDTO();
                SPDTO.MaSanPham = txt_MaSP.Text;

                SanPhamBUS SPBUS = new SanPhamBUS();
                int kq = SPBUS.XoaSanPham(SPDTO);
                if (kq == 0)
                {
                    MessageBox.Show("Xoá sản phẩm thất bại!");
                }
                else
                {
                    MessageBox.Show("Xoá sản phẩm thành công.");
                    grid();
                }
            }
        }

        private void btn_LamMoi_Click(object sender, EventArgs e)
        {
            txt_MaSP.Text = "";
            txt_TenSP.Text = "";
            cb_NSX.Text = "";
            txt_GiaNhap.Text = "";
            txt_GiaBan.Text = "";
            txt_SoLuong.Value=0;
            txt_KhuyenMai.Value=0;
            txt_Tim.Text = "";
        }

    

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("Bạn có chắc muốn thoát không!", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dlg == DialogResult.Yes)
            {
                Application.Exit();
            }
            
        }

        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("Bạn có chắc muốn quay lại không!", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dlg == DialogResult.Yes)
            {
                Close();
            }
          
        }

        private void btn_BanHang_Click(object sender, EventArgs e)
        {
            BanHang frm = new BanHang(MaNVDangNHap);
            frm.Show();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
