using PMQLCuaHangBanSach.BUS;
using PMQLCuaHangBanSach.DAO;
using PMQLCuaHangBanSach.DTO;
using System;
using System.Collections;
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
    public partial class BanHang : Form
    {
        public string MaNVDangNHap = "";
        public BanHang(string MaNV)
        {
            InitializeComponent();
            MaNVDangNHap=MaNV;
        }
       
        private void label8_Click(object sender, EventArgs e)
        {

        }
        public void HienDSSanPham()
        {
            SanPhamBUS SPBUS = new SanPhamBUS();
            DataSet ds = SPBUS.DanhSanPham();

            cbb_TimMaSP.DataSource = ds.Tables[0];

            cbb_TimMaSP.DisplayMember = "TenSP";
            cbb_TimMaSP.ValueMember = "MaSP";

        }
        public void grid()
        {
            SanPhamBUS SPBUS = new SanPhamBUS();
            DataSet ds = SPBUS.DanhSanPham();
            //Hiển thị
            grid_dsSP.DataSource = ds.Tables[0];
        }
        private void BanHang_Load(object sender, EventArgs e)
        {
            grid();
            HienDSSanPham();  
           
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
        private void btn_KhachHang_Click(object sender, EventArgs e)
        {
            KhachHang frm = new KhachHang();
            frm.Show();
        }

        private void txt_ThanhTien_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)//thêm dữ liệu vào datagridview
        {
            string MaSp, TenSp;
            int SoLuong;
            decimal DonGia, TongTien, KhuyenMai;
            MaSp = txt_MaSP.Text;
            TenSp = txt_TenSP.Text;
            SoLuong = int.Parse(dud_SoLuong.Value.ToString());
            DonGia = decimal.Parse(txt_DonGia.Text);
            TongTien = decimal.Parse(txt_TongTien.Text);
            KhuyenMai = decimal.Parse(txt_KhuyenMai.Text);


            SanPhamBUS SP_BUS = new SanPhamBUS();
            DataSet ds = SP_BUS.ktraSlTheoMaSP(MaSp);
            int sl = int.Parse(ds.Tables[0].Rows[0][0].ToString());

            if (sl >= SoLuong)
            {
                grid_DanhSach.Rows.Add(MaSp, TenSp, SoLuong, DonGia, TongTien, KhuyenMai);
            }
            else
            {
                MessageBox.Show("Lỗi. Số lượng sản phẩm trong kho ko đủ!");
            }
        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void grid_dsSP_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string sMaSP, sTenSP;
            decimal iGiaBan, iThanhTien, iKhuyenMai;
            
            sMaSP = grid_dsSP.CurrentRow.Cells[0].Value.ToString();
            sTenSP = grid_dsSP.CurrentRow.Cells[1].Value.ToString();
            
            iGiaBan = (decimal)grid_dsSP.CurrentRow.Cells[4].Value;
            iKhuyenMai = (decimal)grid_dsSP.CurrentRow.Cells[6].Value;

            iThanhTien = iGiaBan - iKhuyenMai;
            txt_MaSP.Text = sMaSP;
            txt_TenSP.Text = sTenSP;
            
            txt_DonGia.Text = iGiaBan.ToString();
            txt_TongTien.Text = iThanhTien.ToString();
            txt_KhuyenMai.Text = iKhuyenMai.ToString();
        }

        private void btn_Tim_Click(object sender, EventArgs e)
        {
            SanPhamDTO SPDTO = new SanPhamDTO();

            SPDTO.TenSanPham = cbb_TimMaSP.Text;

            SanPhamBUS SPBUS = new SanPhamBUS();
            DataSet ds = SPBUS.TimSanPham(SPDTO);

            grid_dsSP.DataSource = ds.Tables[0];
        }

        private void dud_SoLuong_Click(object sender, EventArgs e)
        {
            int sl;
            decimal dongia;
            decimal khuyenmai = decimal.Parse(txt_KhuyenMai.Text);
            dongia = decimal.Parse(txt_DonGia.Text);
            sl = int.Parse(dud_SoLuong.Value.ToString());
            decimal TongTien = dongia * sl;
            TongTien = TongTien - khuyenmai * sl;
            txt_TongTien.Text = TongTien.ToString();
        }

        private void txt_MaKH_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                KhachHangDTO KHDTO = new KhachHangDTO();
                KHDTO.MaKhachHang = txt_MaKH.Text;

                KhachHangBUS KHBUS = new KhachHangBUS();

                DataSet ds = KHBUS.TimKhachHangTheoMaKH(KHDTO);
                txt_TenKH.Text = ds.Tables[0].Rows[0][1].ToString();
                txt_DienThoai.Text = ds.Tables[0].Rows[0][4].ToString();
            }
            
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("Bạn có chắc muốn xoá sản phẩm này?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dlg == DialogResult.Yes)
            {
                grid_DanhSach.Rows.RemoveAt(grid_DanhSach.SelectedRows[0].Index);
                MessageBox.Show("Dã Xoá sản phẩm khỏi danh sách hoá đơn thành công.");
            }
        }

        private void btn_LamMoi_Click(object sender, EventArgs e)
        {
            grid_DanhSach.Rows.Clear();
            txt_MaKH.Text = "";
            txt_TenKH.Text = "";
            txt_DienThoai.Text = "";
            txt_TienKhachDua.Text = "";
            txt_TienThua.Text = "";
            txt_ThanhTien.Text = "";

            txt_MaSP.Text = "";
            txt_TenSP.Text = "";
            dud_SoLuong.Value = 1;
            txt_DonGia.Text = "";
            txt_TongTien.Text = "";
            txt_KhuyenMai.Text = "";
        }

        private void txt_MaKH_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_TienKhachDua_KeyDown(object sender, KeyEventArgs e)
        {
            
        
        }

        private void btn_TinhTien_Click(object sender, EventArgs e)
        {
            decimal dThanhTien=0;
            foreach (DataGridViewRow row in grid_DanhSach.Rows)
            {
                if(!row.IsNewRow)
                {
                    dThanhTien+=decimal.Parse(row.Cells[4].Value?.ToString() ?? "0");
                }    
            }  
            txt_ThanhTien.Text = dThanhTien.ToString();

           //Tiền thừa
                decimal TienKhachDua, TienThua;
            try
            {
                
                TienKhachDua = decimal.Parse(txt_TienKhachDua.Text);
                
                TienThua = TienKhachDua - dThanhTien;
                if (TienThua > 0)
                {
                    txt_TienThua.Text = TienThua.ToString();
                }
                else
                {
                    MessageBox.Show("Tiền Khách đưa không đủ!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi. Chi tiết: "+ex.Message);
            } 
            
            
        }

        private void grid_DanhSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

       

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            HoaDonDTO HD_DTO = new HoaDonDTO();
            HD_DTO.MaKhachHang = txt_MaKH.Text;
            HD_DTO.MaNhanVien = MaNVDangNHap;
            HD_DTO.ThanhTien = decimal.Parse(txt_ThanhTien.Text);
            HoaDonBUS HD_BUS = new HoaDonBUS();
            int kq = HD_BUS.ThemHoaDon(HD_DTO);
            if (kq == 0)
            {
                MessageBox.Show("Lưu hoá đơn thất bại!");
            }
            else
            {
                
                
                foreach (DataGridViewRow row in grid_DanhSach.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        ChiTietHoaDonDTO CTHD_DTO = new ChiTietHoaDonDTO();
                        CTHD_DTO.MaHD = kq;
                        CTHD_DTO.MaSP = row.Cells[0].Value.ToString();
                        CTHD_DTO.SoLuong = int.Parse(row.Cells[2].Value.ToString());
                        CTHD_DTO.DonGia = decimal.Parse(row.Cells[3].Value.ToString());
                        CTHD_DTO.ThanhTien= decimal.Parse(row.Cells[4].Value.ToString());
                        CTHD_DTO.KhuyenMai= decimal.Parse(row.Cells[5].Value.ToString());
                        
                        ChiTietHoaDonBUS CTHD_BUS = new ChiTietHoaDonBUS();
                        int d = CTHD_BUS.ThemCTHD(CTHD_DTO);
                        SanPhamBUS SP_BUS = new SanPhamBUS();
                        int a = SP_BUS.CapNhatSoLuong(CTHD_DTO.MaSP,CTHD_DTO.SoLuong);
                        if(d==0)
                        {
                            MessageBox.Show("Lỗi Lưu chi tiết hoá đơn!");
                        }
                        else
                        {
                            grid();
                        }
                    }
                }
                MessageBox.Show("Lưu hoá đơn thành công.");
            }
            
        }

        private void btn_InHoaDon_Click(object sender, EventArgs e)
        {
            string s;
            s = "                                        PHIẾU THANH TOÁN                                        ";
            s += "\n\n-------------------------------------------------------------------------------------------\n";
            foreach (DataGridViewRow row in grid_DanhSach.Rows)
            {
                if (!row.IsNewRow)
                {
                    ChiTietHoaDonDTO CTHD_DTO = new ChiTietHoaDonDTO();
                    
                    string TenSP = row.Cells[1].Value.ToString();
                    int SoLuong = int.Parse(row.Cells[2].Value.ToString());
                    decimal DonGia = decimal.Parse(row.Cells[3].Value.ToString());
                    decimal ThanhTien = decimal.Parse(row.Cells[4].Value.ToString());
                    decimal KhuyenMai = decimal.Parse(row.Cells[5].Value.ToString());

                    s += $"\nTên sản phẩm: {TenSP}                 Số Lượng: {SoLuong}";

                    s += $"\nĐơn giá: {DonGia} | Khuyến Mãi: {KhuyenMai} | Thanh Tiền: {ThanhTien}\n";

                }
            }
            s += "\n-------------------------------------------------------------------------------------------\n";
            s += $"\nSố tiền cần phải thanh toán:                                    {txt_ThanhTien.Text}";
            s += "\n\n-----------------------------------------------------------------------------------------\n";
            s += $"\nTiền khách đưa:                                               {txt_TienKhachDua.Text}";
            s += $"\nTiền thối lại:                                                {txt_TienThua.Text}";

            MessageBox.Show(s);
        }
    }
}
