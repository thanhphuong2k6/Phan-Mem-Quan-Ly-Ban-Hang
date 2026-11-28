using PMQLCuaHangBanSach.BUS;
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
    public partial class DoanhThu : Form
    {
        public DoanhThu()
        {
            InitializeComponent();
        }

     

        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("Bạn có chắc muốn quay không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dlg == DialogResult.Yes)
            {
                Close();
            }
        }

        private void DoanhThu_Load(object sender, EventArgs e)
        {
            HoaDonBUS HD_BUS = new HoaDonBUS();
            DataSet ds = HD_BUS.NamLapHoaDon();
            cbb_Nam.DisplayMember = "NamBan";
            cbb_Nam.ValueMember = "NamBan";
            cbb_Nam.DataSource = ds.Tables[0];
            
        }

        private void cbb_Nam_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbb_Nam.SelectedIndex !=-1)
            {
                int nam = (int)cbb_Nam.SelectedValue;
                HoaDonBUS HD_BUS = new HoaDonBUS();
                DataSet ds = HD_BUS.ThangLapHoaDon(nam);
                cbb_Thang.DisplayMember = "ThangBan";
                cbb_Thang.ValueMember = "ThangBan";
                cbb_Thang.DataSource = ds.Tables[0];
            }    
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int thang = int.Parse(cbb_Thang.Text);
            int nam = int.Parse(cbb_Nam.Text);
            HoaDonBUS HD_BUS = new HoaDonBUS();
            DataSet ds = HD_BUS.ChiPhi(thang, nam);
            txt_ChiPhi.Text = ds.Tables[0].Rows[0]["ChiPhi"].ToString();

            ds=HD_BUS.DoanhThu(thang, nam);
            txt_DoanhThu.Text= ds.Tables[0].Rows[0][0].ToString();

            ds = HD_BUS.SoLuongHoaDon(thang,nam);
            txt_SoDonHang.Text= ds.Tables[0].Rows[0][0].ToString();


            decimal LoiNhuan = decimal.Parse(txt_DoanhThu.Text) - decimal.Parse(txt_ChiPhi.Text);
            txt_LoiNhuan.Text = LoiNhuan.ToString();
        }
    }
}
