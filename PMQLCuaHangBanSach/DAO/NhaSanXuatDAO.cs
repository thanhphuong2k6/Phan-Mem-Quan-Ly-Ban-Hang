using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

using PMQLCuaHangBanSach.DTO;

namespace PMQLCuaHangBanSach.DAO
{
    public class NhaSanXuatDAO
    {
        public DataSet DanhSachNhaSanXuat()
        {
            DataSet ds;

            string sSQL = "SELECT * FROM NhaSanXuat";
            SqlConnection myConnection = DataProvider.KetNoiCSDL();
            
            if (myConnection == null )
            {
                ds = null;
            }
            else
            {
                ds = DataProvider.XemDanhSach(sSQL, myConnection);  
                
                myConnection.Close();
            }
            return ds;
        }

        public int ThemNhaSanXuat(NhaSanXuatDTO NSXDTO)
        {
            int kq = 1;

            string sSQL = "INSERT INTO NhaSanXuat VALUES ('"+NSXDTO.MaNhaSanXuat+"', N'"+ NSXDTO.TenNhaSanXuat+"', N'"+ NSXDTO.DiaChi+"', '"+ NSXDTO.Dienthoai+"')";

            try
            {
                SqlConnection myConnection = DataProvider.KetNoiCSDL();

                if(myConnection == null)
                {
                    kq = 0;
                }
                else
                {
                    kq = DataProvider.ThucThiTruyVan(sSQL, myConnection);
                    myConnection.Close();
                } 
                    
                    
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi! Thêm nhà sản xuất. Chi Tiết: " + ex.Message);
            } 
            
            return kq;
        }

        public int SuaNhaSanXuat(NhaSanXuatDTO NSXDTO)
        {
            int kq = 1;

            string sSQL = "UPDATE NhaSanXuat SET TenNSX = N'"+NSXDTO.TenNhaSanXuat+"', DiaChi = N'"+NSXDTO.DiaChi+"', DienThoai = '"+NSXDTO.Dienthoai+"' WHERE MaNSX = '"+NSXDTO.MaNhaSanXuat+"'";

            try
            {
                SqlConnection myConnection = DataProvider.KetNoiCSDL();

                if(myConnection == null)
                {
                   kq = 0;
                }    
                else
                {
                    kq = DataProvider.ThucThiTruyVan(sSQL,myConnection);
                    myConnection.Close();
                }    
            }
            catch(Exception ex)
            {
                MessageBox.Show("Lỗi! Không Sửa nhà sản xuất. Chi Tiết: " + ex.Message);
            }

            return kq;
        }

        public int XoaNhaSanXuat(NhaSanXuatDTO NSXDTO)
        {
            int kq = 1;

            string sSQL = "DELETE FROM NhaSanXuat WHERE MaNSX = '"+NSXDTO.MaNhaSanXuat+"'";
            try
            {
                SqlConnection myConnection = DataProvider.KetNoiCSDL();
                if (myConnection == null)
                {
                    kq = 0;
                }    
                else
                {
                    kq = DataProvider.ThucThiTruyVan(sSQL, myConnection);
                    myConnection.Close();
                }    
            }
            catch(Exception ex)
            {
                MessageBox.Show("Lỗi! Không thể Xoá nhà sản xuất. Chi tiết: "+ex.Message);
            }

            return kq;
        }

        public DataSet TimNhaSanXuat(NhaSanXuatDTO NSXDTO)
        {
            DataSet ds;

            string sSQL = "SELECT * FROM NhaSanXuat WHERE TenNSX Like  N'%"+NSXDTO.TenNhaSanXuat+"%'";
            SqlConnection myConnection = DataProvider.KetNoiCSDL();
            if (myConnection == null)
            {
                ds = null;
            }    
            else
            {
                ds = DataProvider.XemDanhSach(sSQL, myConnection);
                myConnection.Close();
            }   
            
            return ds;
        }
    }
}
