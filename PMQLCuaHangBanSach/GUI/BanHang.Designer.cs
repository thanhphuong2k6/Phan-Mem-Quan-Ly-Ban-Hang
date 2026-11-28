namespace PMQLCuaHangBanSach.GUI
{
    partial class BanHang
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
            this.txt_DonGia = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txt_TongTien = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.dud_SoLuong = new System.Windows.Forms.NumericUpDown();
            this.txt_TenSP = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.grid_DanhSach = new System.Windows.Forms.DataGridView();
            this.MaSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TongTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KhuyenMai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_InHoaDon = new System.Windows.Forms.Button();
            this.btn_KhachHang = new System.Windows.Forms.Button();
            this.btn_LamMoi = new System.Windows.Forms.Button();
            this.btn_Xoa = new System.Windows.Forms.Button();
            this.btn_Thoat = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_TenKH = new System.Windows.Forms.TextBox();
            this.txt_MaKH = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.txt_TienKhachDua = new System.Windows.Forms.TextBox();
            this.txt_DienThoai = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.txt_TienThua = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.btn_TinhTien = new System.Windows.Forms.Button();
            this.txt_ThanhTien = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.grid_dsSP = new System.Windows.Forms.DataGridView();
            this.label21 = new System.Windows.Forms.Label();
            this.cbb_TimMaSP = new System.Windows.Forms.ComboBox();
            this.btn_Tim = new System.Windows.Forms.Button();
            this.txt_MaSP = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_KhuyenMai = new System.Windows.Forms.TextBox();
            this.btn_Luu = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            btn_QuayLai = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dud_SoLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_DanhSach)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_dsSP)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_QuayLai
            // 
            btn_QuayLai.BackgroundImage = global::PMQLCuaHangBanSach.Properties.Resources.QuayLai;
            btn_QuayLai.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            btn_QuayLai.Location = new System.Drawing.Point(938, 34);
            btn_QuayLai.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            btn_QuayLai.Name = "btn_QuayLai";
            btn_QuayLai.Size = new System.Drawing.Size(64, 57);
            btn_QuayLai.TabIndex = 99;
            btn_QuayLai.UseVisualStyleBackColor = true;
            btn_QuayLai.Click += new System.EventHandler(this.btn_QuayLai_Click);
            // 
            // txt_DonGia
            // 
            this.txt_DonGia.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_DonGia.Location = new System.Drawing.Point(261, 266);
            this.txt_DonGia.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_DonGia.Name = "txt_DonGia";
            this.txt_DonGia.ReadOnly = true;
            this.txt_DonGia.Size = new System.Drawing.Size(231, 30);
            this.txt_DonGia.TabIndex = 93;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(336, 239);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(83, 25);
            this.label15.TabIndex = 92;
            this.label15.Text = "Đơn Giá";
            // 
            // txt_TongTien
            // 
            this.txt_TongTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_TongTien.Location = new System.Drawing.Point(509, 266);
            this.txt_TongTien.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_TongTien.Name = "txt_TongTien";
            this.txt_TongTien.ReadOnly = true;
            this.txt_TongTien.Size = new System.Drawing.Size(239, 30);
            this.txt_TongTien.TabIndex = 91;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(572, 239);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(102, 25);
            this.label10.TabIndex = 90;
            this.label10.Text = "Tổng Tiền";
            // 
            // dud_SoLuong
            // 
            this.dud_SoLuong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dud_SoLuong.Location = new System.Drawing.Point(975, 185);
            this.dud_SoLuong.Margin = new System.Windows.Forms.Padding(4);
            this.dud_SoLuong.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.dud_SoLuong.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.dud_SoLuong.Name = "dud_SoLuong";
            this.dud_SoLuong.Size = new System.Drawing.Size(97, 30);
            this.dud_SoLuong.TabIndex = 87;
            this.dud_SoLuong.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.dud_SoLuong.Click += new System.EventHandler(this.dud_SoLuong_Click);
            // 
            // txt_TenSP
            // 
            this.txt_TenSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_TenSP.Location = new System.Drawing.Point(715, 184);
            this.txt_TenSP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_TenSP.Name = "txt_TenSP";
            this.txt_TenSP.ReadOnly = true;
            this.txt_TenSP.Size = new System.Drawing.Size(239, 30);
            this.txt_TenSP.TabIndex = 86;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(780, 238);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(117, 25);
            this.label13.TabIndex = 84;
            this.label13.Text = "Khuyến Mãi";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(975, 157);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(97, 25);
            this.label12.TabIndex = 83;
            this.label12.Text = "Số Lượng";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(756, 157);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(144, 25);
            this.label8.TabIndex = 81;
            this.label8.Text = "Tên Sản Phẩm";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(516, 157);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(137, 25);
            this.label7.TabIndex = 80;
            this.label7.Text = "Mã Sản Phẩm";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(938, 303);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(83, 37);
            this.button1.TabIndex = 95;
            this.button1.Text = "Ghi";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(7, 316);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(247, 25);
            this.label1.TabIndex = 96;
            this.label1.Text = "Danh Sách Sản Phẩm Bán";
            // 
            // grid_DanhSach
            // 
            this.grid_DanhSach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid_DanhSach.BackgroundColor = System.Drawing.Color.LightGoldenrodYellow;
            this.grid_DanhSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid_DanhSach.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaSP,
            this.TenSP,
            this.SoLuong,
            this.DonGia,
            this.TongTien,
            this.KhuyenMai});
            this.grid_DanhSach.GridColor = System.Drawing.Color.LightGoldenrodYellow;
            this.grid_DanhSach.Location = new System.Drawing.Point(12, 344);
            this.grid_DanhSach.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grid_DanhSach.MultiSelect = false;
            this.grid_DanhSach.Name = "grid_DanhSach";
            this.grid_DanhSach.ReadOnly = true;
            this.grid_DanhSach.RowHeadersWidth = 51;
            this.grid_DanhSach.RowTemplate.Height = 24;
            this.grid_DanhSach.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid_DanhSach.Size = new System.Drawing.Size(1012, 303);
            this.grid_DanhSach.TabIndex = 97;
            this.grid_DanhSach.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_DanhSach_CellContentClick);
            // 
            // MaSP
            // 
            this.MaSP.HeaderText = "Mã Sản Phẩm";
            this.MaSP.MinimumWidth = 6;
            this.MaSP.Name = "MaSP";
            this.MaSP.ReadOnly = true;
            // 
            // TenSP
            // 
            this.TenSP.HeaderText = "Tên Sản Phẩm";
            this.TenSP.MinimumWidth = 6;
            this.TenSP.Name = "TenSP";
            this.TenSP.ReadOnly = true;
            // 
            // SoLuong
            // 
            this.SoLuong.HeaderText = "Số Lượng";
            this.SoLuong.MinimumWidth = 6;
            this.SoLuong.Name = "SoLuong";
            this.SoLuong.ReadOnly = true;
            // 
            // DonGia
            // 
            this.DonGia.HeaderText = "Đơn Giá";
            this.DonGia.MinimumWidth = 6;
            this.DonGia.Name = "DonGia";
            this.DonGia.ReadOnly = true;
            // 
            // TongTien
            // 
            this.TongTien.HeaderText = "Tổng Tiền";
            this.TongTien.MinimumWidth = 6;
            this.TongTien.Name = "TongTien";
            this.TongTien.ReadOnly = true;
            // 
            // KhuyenMai
            // 
            this.KhuyenMai.HeaderText = "Khuyến Mãi";
            this.KhuyenMai.MinimumWidth = 6;
            this.KhuyenMai.Name = "KhuyenMai";
            this.KhuyenMai.ReadOnly = true;
            // 
            // btn_InHoaDon
            // 
            this.btn_InHoaDon.BackgroundImage = global::PMQLCuaHangBanSach.Properties.Resources.print;
            this.btn_InHoaDon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_InHoaDon.ForeColor = System.Drawing.SystemColors.Control;
            this.btn_InHoaDon.Location = new System.Drawing.Point(1112, 36);
            this.btn_InHoaDon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_InHoaDon.Name = "btn_InHoaDon";
            this.btn_InHoaDon.Size = new System.Drawing.Size(56, 54);
            this.btn_InHoaDon.TabIndex = 104;
            this.btn_InHoaDon.UseVisualStyleBackColor = true;
            this.btn_InHoaDon.Click += new System.EventHandler(this.btn_InHoaDon_Click);
            // 
            // btn_KhachHang
            // 
            this.btn_KhachHang.BackgroundImage = global::PMQLCuaHangBanSach.Properties.Resources.Them;
            this.btn_KhachHang.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_KhachHang.Location = new System.Drawing.Point(1027, 36);
            this.btn_KhachHang.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_KhachHang.Name = "btn_KhachHang";
            this.btn_KhachHang.Size = new System.Drawing.Size(56, 54);
            this.btn_KhachHang.TabIndex = 102;
            this.btn_KhachHang.UseVisualStyleBackColor = true;
            this.btn_KhachHang.Click += new System.EventHandler(this.btn_KhachHang_Click);
            // 
            // btn_LamMoi
            // 
            this.btn_LamMoi.BackgroundImage = global::PMQLCuaHangBanSach.Properties.Resources.LamMoi;
            this.btn_LamMoi.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_LamMoi.Location = new System.Drawing.Point(1275, 35);
            this.btn_LamMoi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_LamMoi.Name = "btn_LamMoi";
            this.btn_LamMoi.Size = new System.Drawing.Size(56, 57);
            this.btn_LamMoi.TabIndex = 101;
            this.btn_LamMoi.UseVisualStyleBackColor = true;
            this.btn_LamMoi.Click += new System.EventHandler(this.btn_LamMoi_Click);
            // 
            // btn_Xoa
            // 
            this.btn_Xoa.BackColor = System.Drawing.SystemColors.Control;
            this.btn_Xoa.BackgroundImage = global::PMQLCuaHangBanSach.Properties.Resources.Xoa;
            this.btn_Xoa.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Xoa.Location = new System.Drawing.Point(1353, 33);
            this.btn_Xoa.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Xoa.Name = "btn_Xoa";
            this.btn_Xoa.Size = new System.Drawing.Size(59, 57);
            this.btn_Xoa.TabIndex = 100;
            this.btn_Xoa.Text = " ";
            this.btn_Xoa.UseVisualStyleBackColor = false;
            this.btn_Xoa.Click += new System.EventHandler(this.btn_Xoa_Click);
            // 
            // btn_Thoat
            // 
            this.btn_Thoat.BackgroundImage = global::PMQLCuaHangBanSach.Properties.Resources.Thoat;
            this.btn_Thoat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Thoat.Location = new System.Drawing.Point(1433, 36);
            this.btn_Thoat.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Thoat.Name = "btn_Thoat";
            this.btn_Thoat.Size = new System.Drawing.Size(61, 57);
            this.btn_Thoat.TabIndex = 98;
            this.btn_Thoat.UseVisualStyleBackColor = true;
            this.btn_Thoat.Click += new System.EventHandler(this.btn_Thoat_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Location = new System.Drawing.Point(1368, 95);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 16);
            this.label3.TabIndex = 106;
            this.label3.Text = "Xoá";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Location = new System.Drawing.Point(942, 94);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 16);
            this.label6.TabIndex = 107;
            this.label6.Text = "Quay Lại";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Location = new System.Drawing.Point(1441, 96);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(42, 16);
            this.label5.TabIndex = 108;
            this.label5.Text = "Thoát";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Location = new System.Drawing.Point(1273, 94);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 16);
            this.label4.TabIndex = 109;
            this.label4.Text = "Làm Mới";
            // 
            // txt_TenKH
            // 
            this.txt_TenKH.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_TenKH.Location = new System.Drawing.Point(1244, 295);
            this.txt_TenKH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_TenKH.Name = "txt_TenKH";
            this.txt_TenKH.Size = new System.Drawing.Size(239, 30);
            this.txt_TenKH.TabIndex = 115;
            // 
            // txt_MaKH
            // 
            this.txt_MaKH.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_MaKH.Location = new System.Drawing.Point(1244, 247);
            this.txt_MaKH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_MaKH.Name = "txt_MaKH";
            this.txt_MaKH.Size = new System.Drawing.Size(239, 30);
            this.txt_MaKH.TabIndex = 114;
            this.txt_MaKH.TextChanged += new System.EventHandler(this.txt_MaKH_TextChanged);
            this.txt_MaKH.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_MaKH_KeyDown);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(1071, 295);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(167, 25);
            this.label14.TabIndex = 113;
            this.label14.Text = "Tên Khách Hàng:";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(1071, 249);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(160, 25);
            this.label16.TabIndex = 112;
            this.label16.Text = "Mã Khách Hàng:";
            this.label16.Click += new System.EventHandler(this.label16_Click);
            // 
            // txt_TienKhachDua
            // 
            this.txt_TienKhachDua.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_TienKhachDua.Location = new System.Drawing.Point(1244, 391);
            this.txt_TienKhachDua.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_TienKhachDua.Name = "txt_TienKhachDua";
            this.txt_TienKhachDua.Size = new System.Drawing.Size(239, 30);
            this.txt_TienKhachDua.TabIndex = 119;
            this.txt_TienKhachDua.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_TienKhachDua_KeyDown);
            // 
            // txt_DienThoai
            // 
            this.txt_DienThoai.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_DienThoai.Location = new System.Drawing.Point(1244, 344);
            this.txt_DienThoai.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_DienThoai.Name = "txt_DienThoai";
            this.txt_DienThoai.Size = new System.Drawing.Size(239, 30);
            this.txt_DienThoai.TabIndex = 118;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.BackColor = System.Drawing.Color.Transparent;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(1075, 392);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(160, 25);
            this.label17.TabIndex = 117;
            this.label17.Text = "Tiền Khách Đưa:";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.BackColor = System.Drawing.Color.Transparent;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(1120, 344);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(113, 25);
            this.label18.TabIndex = 116;
            this.label18.Text = "Điện Thoại:";
            // 
            // txt_TienThua
            // 
            this.txt_TienThua.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_TienThua.Location = new System.Drawing.Point(1244, 441);
            this.txt_TienThua.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_TienThua.Name = "txt_TienThua";
            this.txt_TienThua.ReadOnly = true;
            this.txt_TienThua.Size = new System.Drawing.Size(239, 30);
            this.txt_TienThua.TabIndex = 121;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.BackColor = System.Drawing.Color.Transparent;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(1127, 446);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(108, 25);
            this.label19.TabIndex = 120;
            this.label19.Text = "Tiền Thừa:";
            // 
            // btn_TinhTien
            // 
            this.btn_TinhTien.BackColor = System.Drawing.Color.Gold;
            this.btn_TinhTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TinhTien.Location = new System.Drawing.Point(1304, 489);
            this.btn_TinhTien.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_TinhTien.Name = "btn_TinhTien";
            this.btn_TinhTien.Size = new System.Drawing.Size(135, 49);
            this.btn_TinhTien.TabIndex = 122;
            this.btn_TinhTien.Text = "Tính Tiền";
            this.btn_TinhTien.UseVisualStyleBackColor = false;
            this.btn_TinhTien.Click += new System.EventHandler(this.btn_TinhTien_Click);
            // 
            // txt_ThanhTien
            // 
            this.txt_ThanhTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_ThanhTien.Location = new System.Drawing.Point(1103, 551);
            this.txt_ThanhTien.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_ThanhTien.Multiline = true;
            this.txt_ThanhTien.Name = "txt_ThanhTien";
            this.txt_ThanhTien.ReadOnly = true;
            this.txt_ThanhTien.Size = new System.Drawing.Size(380, 95);
            this.txt_ThanhTien.TabIndex = 123;
            this.txt_ThanhTien.TextChanged += new System.EventHandler(this.txt_ThanhTien_TextChanged);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.BackColor = System.Drawing.Color.Transparent;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(1097, 519);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(113, 25);
            this.label20.TabIndex = 124;
            this.label20.Text = "Thành Tiền";
            // 
            // grid_dsSP
            // 
            this.grid_dsSP.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid_dsSP.BackgroundColor = System.Drawing.Color.LightGoldenrodYellow;
            this.grid_dsSP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid_dsSP.GridColor = System.Drawing.Color.LightGoldenrodYellow;
            this.grid_dsSP.Location = new System.Drawing.Point(12, 692);
            this.grid_dsSP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grid_dsSP.MultiSelect = false;
            this.grid_dsSP.Name = "grid_dsSP";
            this.grid_dsSP.ReadOnly = true;
            this.grid_dsSP.RowHeadersWidth = 51;
            this.grid_dsSP.RowTemplate.Height = 24;
            this.grid_dsSP.Size = new System.Drawing.Size(1012, 220);
            this.grid_dsSP.TabIndex = 131;
            this.grid_dsSP.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_dsSP_CellClick);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.BackColor = System.Drawing.Color.Transparent;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(14, 664);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(207, 25);
            this.label21.TabIndex = 130;
            this.label21.Text = "Danh Sách Sản Phẩm";
            // 
            // cbb_TimMaSP
            // 
            this.cbb_TimMaSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbb_TimMaSP.FormattingEnabled = true;
            this.cbb_TimMaSP.Location = new System.Drawing.Point(1162, 801);
            this.cbb_TimMaSP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbb_TimMaSP.Name = "cbb_TimMaSP";
            this.cbb_TimMaSP.Size = new System.Drawing.Size(231, 33);
            this.cbb_TimMaSP.TabIndex = 132;
            // 
            // btn_Tim
            // 
            this.btn_Tim.BackColor = System.Drawing.Color.Khaki;
            this.btn_Tim.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Tim.Location = new System.Drawing.Point(1214, 840);
            this.btn_Tim.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Tim.Name = "btn_Tim";
            this.btn_Tim.Size = new System.Drawing.Size(135, 49);
            this.btn_Tim.TabIndex = 133;
            this.btn_Tim.Text = "Tìm";
            this.btn_Tim.UseVisualStyleBackColor = false;
            this.btn_Tim.Click += new System.EventHandler(this.btn_Tim_Click);
            // 
            // txt_MaSP
            // 
            this.txt_MaSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_MaSP.Location = new System.Drawing.Point(467, 185);
            this.txt_MaSP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_MaSP.Name = "txt_MaSP";
            this.txt_MaSP.ReadOnly = true;
            this.txt_MaSP.Size = new System.Drawing.Size(231, 30);
            this.txt_MaSP.TabIndex = 134;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1157, 774);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(144, 25);
            this.label2.TabIndex = 135;
            this.label2.Text = "Tên Sản Phẩm";
            // 
            // txt_KhuyenMai
            // 
            this.txt_KhuyenMai.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_KhuyenMai.Location = new System.Drawing.Point(764, 265);
            this.txt_KhuyenMai.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_KhuyenMai.Name = "txt_KhuyenMai";
            this.txt_KhuyenMai.ReadOnly = true;
            this.txt_KhuyenMai.Size = new System.Drawing.Size(145, 30);
            this.txt_KhuyenMai.TabIndex = 136;
            // 
            // btn_Luu
            // 
            this.btn_Luu.BackgroundImage = global::PMQLCuaHangBanSach.Properties.Resources.Luu;
            this.btn_Luu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Luu.Location = new System.Drawing.Point(1195, 39);
            this.btn_Luu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Luu.Name = "btn_Luu";
            this.btn_Luu.Size = new System.Drawing.Size(56, 54);
            this.btn_Luu.TabIndex = 137;
            this.btn_Luu.UseVisualStyleBackColor = true;
            this.btn_Luu.Click += new System.EventHandler(this.btn_Luu_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Location = new System.Drawing.Point(1013, 95);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(80, 16);
            this.label9.TabIndex = 138;
            this.label9.Text = "Khách Hàng";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Location = new System.Drawing.Point(1105, 95);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(73, 16);
            this.label11.TabIndex = 139;
            this.label11.Text = "In Hoá Đơn";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.BackColor = System.Drawing.Color.Transparent;
            this.label22.Location = new System.Drawing.Point(1211, 96);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(28, 16);
            this.label22.TabIndex = 140;
            this.label22.Text = "Lưu";
            // 
            // BanHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackgroundImage = global::PMQLCuaHangBanSach.Properties.Resources.nền;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1506, 926);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.btn_Luu);
            this.Controls.Add(this.txt_KhuyenMai);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_MaSP);
            this.Controls.Add(this.btn_Tim);
            this.Controls.Add(this.cbb_TimMaSP);
            this.Controls.Add(this.grid_dsSP);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.txt_ThanhTien);
            this.Controls.Add(this.btn_TinhTien);
            this.Controls.Add(this.txt_TienThua);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.txt_TienKhachDua);
            this.Controls.Add(this.txt_DienThoai);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.txt_TenKH);
            this.Controls.Add(this.txt_MaKH);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btn_InHoaDon);
            this.Controls.Add(this.btn_KhachHang);
            this.Controls.Add(this.btn_LamMoi);
            this.Controls.Add(this.btn_Xoa);
            this.Controls.Add(btn_QuayLai);
            this.Controls.Add(this.btn_Thoat);
            this.Controls.Add(this.grid_DanhSach);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txt_DonGia);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.txt_TongTien);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.dud_SoLuong);
            this.Controls.Add(this.txt_TenSP);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "BanHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BanHang";
            this.Load += new System.EventHandler(this.BanHang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dud_SoLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_DanhSach)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_dsSP)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_DonGia;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txt_TongTien;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.NumericUpDown dud_SoLuong;
        private System.Windows.Forms.TextBox txt_TenSP;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView grid_DanhSach;
        private System.Windows.Forms.Button btn_Thoat;
        private System.Windows.Forms.Button btn_Xoa;
        private System.Windows.Forms.Button btn_LamMoi;
        private System.Windows.Forms.Button btn_KhachHang;
        private System.Windows.Forms.Button btn_InHoaDon;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_TenKH;
        private System.Windows.Forms.TextBox txt_MaKH;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txt_TienKhachDua;
        private System.Windows.Forms.TextBox txt_DienThoai;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txt_TienThua;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Button btn_TinhTien;
        private System.Windows.Forms.TextBox txt_ThanhTien;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.DataGridView grid_dsSP;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.ComboBox cbb_TimMaSP;
        private System.Windows.Forms.Button btn_Tim;
        private System.Windows.Forms.TextBox txt_MaSP;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_KhuyenMai;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaSP;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenSP;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn DonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn TongTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn KhuyenMai;
        private System.Windows.Forms.Button btn_Luu;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label22;
    }
}