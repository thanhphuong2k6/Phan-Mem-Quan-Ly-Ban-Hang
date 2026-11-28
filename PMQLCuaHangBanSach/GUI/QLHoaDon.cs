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
    public partial class QLHoaDon : Form
    {
        public QLHoaDon()
        {
            InitializeComponent();
        }
        public void grid()
        {
            HoaDonBUS HD_BUS = new HoaDonBUS(); 

            DataSet ds = HD_BUS.XemDanhHoaDon();

            grid_DanhSach.DataSource = ds.Tables[0];
        }
        private void QLHoaDon_Load(object sender, EventArgs e)
        {
            grid();
        }
        int MaHoaDon = 0;
        private void grid_DanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            MaHoaDon = (int)grid_DanhSach.CurrentRow.Cells[0].Value;
            ChiTietHoaDonBUS CTHD_BUS = new ChiTietHoaDonBUS();
            DataSet ds = CTHD_BUS.TimCTHD(MaHoaDon);
            grid_CTHD.DataSource = ds.Tables[0];
        }

        private void btn_QuayLai_Click(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("Bạn có chắc muốn quay lại không?", "Thông báo!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dlg == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
