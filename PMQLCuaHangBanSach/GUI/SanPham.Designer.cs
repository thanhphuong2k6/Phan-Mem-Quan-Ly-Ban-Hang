namespace PMQLCuaHangBanSach
{
    partial class SanPham
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.Button btn_QuayLai;
            this.txt_TenSP = new System.Windows.Forms.TextBox();
            this.txt_MaSP = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_SoLuong = new System.Windows.Forms.NumericUpDown();
            this.txt_KhuyenMai = new System.Windows.Forms.NumericUpDown();
            this.cb_NSX = new System.Windows.Forms.ComboBox();
            this.txt_Tim = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.btn_BanHang = new System.Windows.Forms.Button();
            this.btn_Thoat = new System.Windows.Forms.Button();
            this.btn_LamMoi = new System.Windows.Forms.Button();
            this.btn_Xoa = new System.Windows.Forms.Button();
            this.btn_Sua = new System.Windows.Forms.Button();
            this.btn_Them = new System.Windows.Forms.Button();
            this.txt_GiaNhap = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txt_GiaBan = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.btn_Tim = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.grid_DanhSach = new System.Windows.Forms.DataGridView();
            this.label14 = new System.Windows.Forms.Label();
            btn_QuayLai = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.txt_SoLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_KhuyenMai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_DanhSach)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_QuayLai
            // 
            btn_QuayLai.BackgroundImage = global::PMQLCuaHangBanSach.Properties.Resources.QuayLai;
            btn_QuayLai.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            btn_QuayLai.Location = new System.Drawing.Point(1130, 14);
            btn_QuayLai.Name = "btn_QuayLai";
            btn_QuayLai.Size = new System.Drawing.Size(64, 57);
            btn_QuayLai.TabIndex = 71;
            btn_QuayLai.UseVisualStyleBackColor = true;
            btn_QuayLai.Click += new System.EventHandler(this.btn_QuayLai_Click);
            // 
            // txt_TenSP
            // 
            this.txt_TenSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_TenSP.Location = new System.Drawing.Point(385, 207);
            this.txt_TenSP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_TenSP.Name = "txt_TenSP";
            this.txt_TenSP.Size = new System.Drawing.Size(239, 30);
            this.txt_TenSP.TabIndex = 52;
            // 
            // txt_MaSP
            // 
            this.txt_MaSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_MaSP.Location = new System.Drawing.Point(386, 159);
            this.txt_MaSP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_MaSP.Name = "txt_MaSP";
            this.txt_MaSP.Size = new System.Drawing.Size(239, 30);
            this.txt_MaSP.TabIndex = 51;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(686, 218);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(123, 25);
            this.label13.TabIndex = 50;
            this.label13.Text = "Khuyến Mãi:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(944, 221);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(103, 25);
            this.label12.TabIndex = 49;
            this.label12.Text = "Số Lượng:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(256, 262);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(181, 25);
            this.label11.TabIndex = 48;
            this.label11.Text = "Tên Nhà Sản Xuất:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(230, 207);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(150, 25);
            this.label8.TabIndex = 45;
            this.label8.Text = "Tên Sản Phẩm:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(237, 159);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(143, 25);
            this.label7.TabIndex = 44;
            this.label7.Text = "Mã Sản Phẩm:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Location = new System.Drawing.Point(1134, 71);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 16);
            this.label6.TabIndex = 43;
            this.label6.Text = "Quay Lại";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Location = new System.Drawing.Point(894, 70);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 16);
            this.label4.TabIndex = 39;
            this.label4.Text = "Làm Mới";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Location = new System.Drawing.Point(833, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 16);
            this.label3.TabIndex = 37;
            this.label3.Text = "Xoá";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(746, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 16);
            this.label2.TabIndex = 35;
            this.label2.Text = "Sửa";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(648, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 16);
            this.label1.TabIndex = 33;
            this.label1.Text = "Thêm";
            // 
            // txt_SoLuong
            // 
            this.txt_SoLuong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_SoLuong.Location = new System.Drawing.Point(1062, 219);
            this.txt_SoLuong.Margin = new System.Windows.Forms.Padding(4);
            this.txt_SoLuong.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txt_SoLuong.Name = "txt_SoLuong";
            this.txt_SoLuong.Size = new System.Drawing.Size(97, 30);
            this.txt_SoLuong.TabIndex = 63;
            // 
            // txt_KhuyenMai
            // 
            this.txt_KhuyenMai.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_KhuyenMai.Location = new System.Drawing.Point(818, 218);
            this.txt_KhuyenMai.Margin = new System.Windows.Forms.Padding(4);
            this.txt_KhuyenMai.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txt_KhuyenMai.Name = "txt_KhuyenMai";
            this.txt_KhuyenMai.Size = new System.Drawing.Size(95, 30);
            this.txt_KhuyenMai.TabIndex = 64;
            // 
            // cb_NSX
            // 
            this.cb_NSX.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_NSX.FormattingEnabled = true;
            this.cb_NSX.Location = new System.Drawing.Point(454, 259);
            this.cb_NSX.Margin = new System.Windows.Forms.Padding(4);
            this.cb_NSX.Name = "cb_NSX";
            this.cb_NSX.Size = new System.Drawing.Size(239, 33);
            this.cb_NSX.TabIndex = 65;
            // 
            // txt_Tim
            // 
            this.txt_Tim.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Tim.Location = new System.Drawing.Point(925, 262);
            this.txt_Tim.Name = "txt_Tim";
            this.txt_Tim.Size = new System.Drawing.Size(209, 30);
            this.txt_Tim.TabIndex = 72;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Location = new System.Drawing.Point(975, 70);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(67, 16);
            this.label9.TabIndex = 74;
            this.label9.Text = "Bán Hàng";
            // 
            // btn_BanHang
            // 
            this.btn_BanHang.BackgroundImage = global::PMQLCuaHangBanSach.Properties.Resources.banhang;
            this.btn_BanHang.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_BanHang.Location = new System.Drawing.Point(980, 12);
            this.btn_BanHang.Name = "btn_BanHang";
            this.btn_BanHang.Size = new System.Drawing.Size(56, 57);
            this.btn_BanHang.TabIndex = 75;
            this.btn_BanHang.UseVisualStyleBackColor = true;
            this.btn_BanHang.Click += new System.EventHandler(this.btn_BanHang_Click);
            // 
            // btn_Thoat
            // 
            this.btn_Thoat.BackgroundImage = global::PMQLCuaHangBanSach.Properties.Resources.Thoat;
            this.btn_Thoat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Thoat.Location = new System.Drawing.Point(1052, 12);
            this.btn_Thoat.Name = "btn_Thoat";
            this.btn_Thoat.Size = new System.Drawing.Size(61, 57);
            this.btn_Thoat.TabIndex = 70;
            this.btn_Thoat.UseVisualStyleBackColor = true;
            this.btn_Thoat.Click += new System.EventHandler(this.btn_Thoat_Click);
            // 
            // btn_LamMoi
            // 
            this.btn_LamMoi.BackgroundImage = global::PMQLCuaHangBanSach.Properties.Resources.LamMoi;
            this.btn_LamMoi.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_LamMoi.Location = new System.Drawing.Point(893, 12);
            this.btn_LamMoi.Name = "btn_LamMoi";
            this.btn_LamMoi.Size = new System.Drawing.Size(56, 57);
            this.btn_LamMoi.TabIndex = 69;
            this.btn_LamMoi.UseVisualStyleBackColor = true;
            this.btn_LamMoi.Click += new System.EventHandler(this.btn_LamMoi_Click);
            // 
            // btn_Xoa
            // 
            this.btn_Xoa.BackColor = System.Drawing.SystemColors.Control;
            this.btn_Xoa.BackgroundImage = global::PMQLCuaHangBanSach.Properties.Resources.Xoa;
            this.btn_Xoa.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Xoa.Location = new System.Drawing.Point(818, 12);
            this.btn_Xoa.Name = "btn_Xoa";
            this.btn_Xoa.Size = new System.Drawing.Size(59, 57);
            this.btn_Xoa.TabIndex = 68;
            this.btn_Xoa.Text = " ";
            this.btn_Xoa.UseVisualStyleBackColor = false;
            this.btn_Xoa.Click += new System.EventHandler(this.btn_Xoa_Click);
            // 
            // btn_Sua
            // 
            this.btn_Sua.BackgroundImage = global::PMQLCuaHangBanSach.Properties.Resources.Sua;
            this.btn_Sua.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Sua.Location = new System.Drawing.Point(726, 12);
            this.btn_Sua.Name = "btn_Sua";
            this.btn_Sua.Size = new System.Drawing.Size(78, 57);
            this.btn_Sua.TabIndex = 67;
            this.btn_Sua.UseVisualStyleBackColor = true;
            this.btn_Sua.Click += new System.EventHandler(this.btn_Sua_Click);
            // 
            // btn_Them
            // 
            this.btn_Them.BackColor = System.Drawing.Color.Transparent;
            this.btn_Them.BackgroundImage = global::PMQLCuaHangBanSach.Properties.Resources.themsp;
            this.btn_Them.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Them.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Them.Location = new System.Drawing.Point(631, 12);
            this.btn_Them.Name = "btn_Them";
            this.btn_Them.Size = new System.Drawing.Size(78, 57);
            this.btn_Them.TabIndex = 66;
            this.btn_Them.UseVisualStyleBackColor = false;
            this.btn_Them.Click += new System.EventHandler(this.btn_Them_Click);
            // 
            // txt_GiaNhap
            // 
            this.txt_GiaNhap.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_GiaNhap.Location = new System.Drawing.Point(739, 117);
            this.txt_GiaNhap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_GiaNhap.Name = "txt_GiaNhap";
            this.txt_GiaNhap.Size = new System.Drawing.Size(203, 30);
            this.txt_GiaNhap.TabIndex = 77;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(633, 120);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(100, 25);
            this.label10.TabIndex = 76;
            this.label10.Text = "Giá Nhập:";
            // 
            // txt_GiaBan
            // 
            this.txt_GiaBan.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_GiaBan.Location = new System.Drawing.Point(739, 166);
            this.txt_GiaBan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_GiaBan.Name = "txt_GiaBan";
            this.txt_GiaBan.Size = new System.Drawing.Size(203, 30);
            this.txt_GiaBan.TabIndex = 79;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(644, 167);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(88, 25);
            this.label15.TabIndex = 78;
            this.label15.Text = "Giá Bán:";
            // 
            // btn_Tim
            // 
            this.btn_Tim.BackgroundImage = global::PMQLCuaHangBanSach.Properties.Resources.search;
            this.btn_Tim.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Tim.Location = new System.Drawing.Point(1136, 258);
            this.btn_Tim.Name = "btn_Tim";
            this.btn_Tim.Size = new System.Drawing.Size(56, 39);
            this.btn_Tim.TabIndex = 113;
            this.btn_Tim.UseVisualStyleBackColor = true;
            this.btn_Tim.Click += new System.EventHandler(this.btn_Tim_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Location = new System.Drawing.Point(1062, 72);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(42, 16);
            this.label5.TabIndex = 114;
            this.label5.Text = "Thoát";
            // 
            // grid_DanhSach
            // 
            this.grid_DanhSach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid_DanhSach.BackgroundColor = System.Drawing.Color.LightGoldenrodYellow;
            this.grid_DanhSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid_DanhSach.Location = new System.Drawing.Point(15, 310);
            this.grid_DanhSach.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grid_DanhSach.MultiSelect = false;
            this.grid_DanhSach.Name = "grid_DanhSach";
            this.grid_DanhSach.ReadOnly = true;
            this.grid_DanhSach.RowHeadersWidth = 51;
            this.grid_DanhSach.RowTemplate.Height = 24;
            this.grid_DanhSach.Size = new System.Drawing.Size(1179, 298);
            this.grid_DanhSach.TabIndex = 61;
            this.grid_DanhSach.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_DanhSach_CellClick);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(12, 281);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(207, 25);
            this.label14.TabIndex = 62;
            this.label14.Text = "Danh Sách Sản Phẩm";
            // 
            // SanPham
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::PMQLCuaHangBanSach.Properties.Resources.nền;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1206, 619);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btn_Tim);
            this.Controls.Add(this.txt_GiaBan);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.txt_GiaNhap);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.btn_BanHang);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txt_Tim);
            this.Controls.Add(btn_QuayLai);
            this.Controls.Add(this.btn_Thoat);
            this.Controls.Add(this.btn_LamMoi);
            this.Controls.Add(this.btn_Xoa);
            this.Controls.Add(this.btn_Sua);
            this.Controls.Add(this.btn_Them);
            this.Controls.Add(this.cb_NSX);
            this.Controls.Add(this.txt_KhuyenMai);
            this.Controls.Add(this.txt_SoLuong);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.grid_DanhSach);
            this.Controls.Add(this.txt_TenSP);
            this.Controls.Add(this.txt_MaSP);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "SanPham";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SanPham";
            this.Load += new System.EventHandler(this.SanPham_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txt_SoLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_KhuyenMai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_DanhSach)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txt_TenSP;
        private System.Windows.Forms.TextBox txt_MaSP;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown txt_SoLuong;
        private System.Windows.Forms.NumericUpDown txt_KhuyenMai;
        private System.Windows.Forms.ComboBox cb_NSX;
        private System.Windows.Forms.Button btn_Thoat;
        private System.Windows.Forms.Button btn_LamMoi;
        private System.Windows.Forms.Button btn_Xoa;
        private System.Windows.Forms.Button btn_Sua;
        private System.Windows.Forms.Button btn_Them;
        private System.Windows.Forms.TextBox txt_Tim;
        private System.Windows.Forms.Button btn_BanHang;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txt_GiaNhap;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txt_GiaBan;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Button btn_Tim;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView grid_DanhSach;
        private System.Windows.Forms.Label label14;
    }
}