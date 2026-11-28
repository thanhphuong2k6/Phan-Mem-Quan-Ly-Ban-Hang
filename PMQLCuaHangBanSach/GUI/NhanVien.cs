using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using PMQLCuaHangBanSach.BUS;
using PMQLCuaHangBanSach.DTO;

namespace PMQLCuaHangBanSach.GUI
{
    public partial class NhanVien : Form
    {
        public NhanVien()
        {
            InitializeComponent();
        }

        public void grid()
        {
            NhanVienBUS SPBUS = new NhanVienBUS();
            DataSet ds = SPBUS.DanhSachNhanVien();
            //Hiển thị
            grid_DanhSach.DataSource = ds.Tables[0];
        }

        private void NhanVien_Load(object sender, EventArgs e)
        {
            dt_NgaySinh.Text = "1900/01/01";
            grid();
        }

        private void grid_DanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string sMaNV, sTenNV, SGioiTinh, sNgaySinh, sEmail, sDienThoai, sMatKhau;

            sMaNV = grid_DanhSach.CurrentRow.Cells[0].Value.ToString();
            sTenNV = grid_DanhSach.CurrentRow.Cells[1].Value.ToString();
            SGioiTinh = grid_DanhSach.CurrentRow.Cells[2].Value.ToString();
            sNgaySinh = grid_DanhSach.CurrentRow.Cells[3].Value.ToString();
            sEmail = grid_DanhSach.CurrentRow.Cells[4].Value.ToString();
            sDienThoai = grid_DanhSach.CurrentRow.Cells[5].Value.ToString();
            sMatKhau = grid_DanhSach.CurrentRow.Cells[6].Value.ToString();

            txt_MaNV.Text = sMaNV;
            txt_TenNV.Text = sTenNV;
            txt_Email.Text = sEmail;
            txt_MatKhau.Text = sMatKhau;

            if(SGioiTinh== "Nam")
            {
                rad_Nam.Checked = true;
            }
            else
            {
                rad_Nu.Checked = true;
            }

            txt_DienThoai.Text = sDienThoai;
            dt_NgaySinh.Text = sNgaySinh;
        }

        private void btn_Tim_Click(object sender, EventArgs e)
        {
            NhanVienDTO NVDTO = new NhanVienDTO();

            NVDTO.TenNhanVien = txt_Tim.Text;

            NhanVienBUS NVBUS = new NhanVienBUS();

            DataSet ds = NVBUS.TimNhanVien(NVDTO);

            grid_DanhSach.DataSource = ds.Tables[0];
        }


        private void btn_QuayLai_Click_1(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("Bạn có chắc muốn quay không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dlg == DialogResult.Yes)
            {
                Close();
            }
        }

        private void btn_Thoat_Click_1(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("Bạn có chắc muốn thoát không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dlg == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btn_Them_Click_1(object sender, EventArgs e)
        {
            NhanVienDTO NVDTO = new NhanVienDTO();

            NVDTO.MaNhanVien = txt_MaNV.Text;
            NVDTO.TenNhanVien = txt_TenNV.Text;

            if (rad_Nam.Checked == true)
            {
                NVDTO.GioiTinh = "Nam";
            }
            else
            {
                NVDTO.GioiTinh = "Nữ";
            }

            NVDTO.NgaySinh = dt_NgaySinh.Value;
            NVDTO.Email = txt_Email.Text;
            NVDTO.DienThoai = txt_DienThoai.Text;
            NVDTO.MatKhau = txt_MatKhau.Text;

            NhanVienBUS NVBUS = new NhanVienBUS();
            int kq = NVBUS.ThemNhanVien(NVDTO);

            if (kq == 0)
            {
                MessageBox.Show("Thêm Nhân Viên Thất Bại!");
            }
            else
            {
                MessageBox.Show("Thêm Nhân Viên Thành Công.");
                grid();
            }
        }

        private void btn_Sua_Click_1(object sender, EventArgs e)
        {
            NhanVienDTO NVDTO = new NhanVienDTO();
            NVDTO.MaNhanVien = txt_MaNV.Text;
            NVDTO.TenNhanVien = txt_TenNV.Text;

            if (rad_Nam.Checked == true)
            {
                NVDTO.GioiTinh = "Nam";
            }
            else
            {
                NVDTO.GioiTinh = "Nữ";
            }

            NVDTO.NgaySinh = dt_NgaySinh.Value;
            NVDTO.Email = txt_Email.Text;
            NVDTO.DienThoai = txt_DienThoai.Text;
            NVDTO.MatKhau = txt_MatKhau.Text;

            NhanVienBUS NVBUS = new NhanVienBUS();

            int kq = NVBUS.SuaNhanVien(NVDTO);

            if (kq == 0)
            {
                MessageBox.Show("Sửa nhân viên thất bại!");
            }
            else
            {
                MessageBox.Show("Sửa Nhân viên thành công.");
                grid();
            }

        }

        private void btn_Xoa_Click_1(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("Bạn có chắc muốn xoá không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dlg == DialogResult.Yes)
            {

                NhanVienDTO NVDTO = new NhanVienDTO();

                NVDTO.MaNhanVien = txt_MaNV.Text;

                NhanVienBUS NVBUS = new NhanVienBUS();

                int kq = NVBUS.XoaNhanVien(NVDTO);

                if (kq == 0)
                {
                    MessageBox.Show("Xoá Nhân Viên Thất Bại!");
                }
                else
                {
                    MessageBox.Show("Xoá nhân viên thành công.");
                    grid();
                }
            }
        }

        private void btn_LamMoi_Click_1(object sender, EventArgs e)
        {
            txt_MaNV.Text = "";
            txt_TenNV.Text = "";
            txt_MatKhau.Text = "";
            rad_Nam.Checked = false;
            rad_Nu.Checked = false;
            txt_Email.Text = "";
            txt_DienThoai.Text = "";
            dt_NgaySinh.Text = "1900/01/01";
            txt_Tim.Text = "";
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void txt_MatKhau_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
