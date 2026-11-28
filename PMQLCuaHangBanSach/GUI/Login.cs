using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PMQLCuaHangBanSach.BUS;
using PMQLCuaHangBanSach.DAO; 

namespace PMQLCuaHangBanSach.GUI
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btn_DangNhap_Click(object sender, EventArgs e)
        {
            string sEmail, sMatKhau;
            sEmail = txt_Email.Text;
            sMatKhau = txt_MatKhau.Text;

            



            DataProvider dp = new DataProvider();
            string kq = dp.kiemtradangnhap(sEmail, sMatKhau);

            if (kq == "")
            {
                MessageBox.Show("Sai email hoặc mật khẩu!");
            }
            else
            {
                NhanVienBUS NV_BUS = new NhanVienBUS();
                DataSet ds = NV_BUS.KtraAdmin(kq);
                string kt = ds.Tables[0].Rows[0][0].ToString();
                
                if (kt == "")
                {
                    MessageBox.Show("Đăng Nhập thành công!");
                    BanHang bh = new BanHang(kq);
                    bh.Show();
                }
                else
                {
                    MessageBox.Show("Đăng Nhập thành công!");
                    TrangChu frm = new TrangChu(kq);
                    frm.Show();
                }
            }
        }


        private void Login_Load(object sender, EventArgs e)
        {
            txt_MatKhau.UseSystemPasswordChar = true;
        }

        private void chk_HienMatkhau_CheckedChanged_1(object sender, EventArgs e)
        {
            if (chk_HienMatkhau.Checked == true)
            {
                txt_MatKhau.UseSystemPasswordChar = false;
            }
            else
                txt_MatKhau.UseSystemPasswordChar = true;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
