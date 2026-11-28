namespace PMQLCuaHangBanSach.GUI
{
    partial class QLHoaDon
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
            this.label14 = new System.Windows.Forms.Label();
            this.grid_DanhSach = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.grid_CTHD = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            btn_QuayLai = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grid_DanhSach)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_CTHD)).BeginInit();
            this.SuspendLayout();
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label14.Location = new System.Drawing.Point(9, 93);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(192, 25);
            this.label14.TabIndex = 64;
            this.label14.Text = "Danh Sách Hoá Đơn";
            // 
            // grid_DanhSach
            // 
            this.grid_DanhSach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid_DanhSach.BackgroundColor = System.Drawing.Color.PaleTurquoise;
            this.grid_DanhSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid_DanhSach.Location = new System.Drawing.Point(12, 122);
            this.grid_DanhSach.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grid_DanhSach.MultiSelect = false;
            this.grid_DanhSach.Name = "grid_DanhSach";
            this.grid_DanhSach.ReadOnly = true;
            this.grid_DanhSach.RowHeadersWidth = 51;
            this.grid_DanhSach.RowTemplate.Height = 24;
            this.grid_DanhSach.Size = new System.Drawing.Size(1179, 298);
            this.grid_DanhSach.TabIndex = 63;
            this.grid_DanhSach.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_DanhSach_CellClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(11, 435);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(162, 25);
            this.label1.TabIndex = 66;
            this.label1.Text = "Chi Tiết Hoá Đơn";
            // 
            // grid_CTHD
            // 
            this.grid_CTHD.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid_CTHD.BackgroundColor = System.Drawing.Color.PaleTurquoise;
            this.grid_CTHD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid_CTHD.Location = new System.Drawing.Point(14, 464);
            this.grid_CTHD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grid_CTHD.MultiSelect = false;
            this.grid_CTHD.Name = "grid_CTHD";
            this.grid_CTHD.ReadOnly = true;
            this.grid_CTHD.RowHeadersWidth = 51;
            this.grid_CTHD.RowTemplate.Height = 24;
            this.grid_CTHD.Size = new System.Drawing.Size(1179, 218);
            this.grid_CTHD.TabIndex = 65;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label2.Location = new System.Drawing.Point(406, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(339, 48);
            this.label2.TabIndex = 67;
            this.label2.Text = "Quản lý hoá đơn";
            // 
            // btn_QuayLai
            // 
            btn_QuayLai.BackgroundImage = global::PMQLCuaHangBanSach.Properties.Resources.QuayLai;
            btn_QuayLai.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            btn_QuayLai.Location = new System.Drawing.Point(12, 12);
            btn_QuayLai.Name = "btn_QuayLai";
            btn_QuayLai.Size = new System.Drawing.Size(64, 57);
            btn_QuayLai.TabIndex = 84;
            btn_QuayLai.UseVisualStyleBackColor = true;
            btn_QuayLai.Click += new System.EventHandler(this.btn_QuayLai_Click);
            // 
            // QLHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MediumTurquoise;
            this.ClientSize = new System.Drawing.Size(1212, 698);
            this.Controls.Add(btn_QuayLai);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.grid_CTHD);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.grid_DanhSach);
            this.Name = "QLHoaDon";
            this.Text = "QLHoaDon";
            this.Load += new System.EventHandler(this.QLHoaDon_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grid_DanhSach)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_CTHD)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.DataGridView grid_DanhSach;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView grid_CTHD;
        private System.Windows.Forms.Label label2;
    }
}