namespace BAITAP_BUOI3
{
    partial class frmBTB3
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.lblSĐT = new System.Windows.Forms.Label();
            this.lblTTDonHang = new System.Windows.Forms.Label();
            this.lblDSSanPham = new System.Windows.Forms.Label();
            this.lblThanhToan = new System.Windows.Forms.Label();
            this.txtKhachHang = new System.Windows.Forms.TextBox();
            this.txtSĐT = new System.Windows.Forms.TextBox();
            this.txtTTDonHang = new System.Windows.Forms.TextBox();
            this.lstDS = new System.Windows.Forms.ListBox();
            this.cboThanhToan = new System.Windows.Forms.ComboBox();
            this.btnDatHang = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTieuDe.Location = new System.Drawing.Point(63, 39);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(168, 29);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Form đặt hàng";
            // 
            // lblKhachHang
            // 
            this.lblKhachHang.AutoSize = true;
            this.lblKhachHang.Location = new System.Drawing.Point(63, 98);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(77, 16);
            this.lblKhachHang.TabIndex = 0;
            this.lblKhachHang.Text = "Khách hàng";
            // 
            // lblSĐT
            // 
            this.lblSĐT.AutoSize = true;
            this.lblSĐT.Location = new System.Drawing.Point(63, 139);
            this.lblSĐT.Name = "lblSĐT";
            this.lblSĐT.Size = new System.Drawing.Size(66, 16);
            this.lblSĐT.TabIndex = 0;
            this.lblSĐT.Text = "Điện thoại";
            // 
            // lblTTDonHang
            // 
            this.lblTTDonHang.AutoSize = true;
            this.lblTTDonHang.Location = new System.Drawing.Point(347, 98);
            this.lblTTDonHang.Name = "lblTTDonHang";
            this.lblTTDonHang.Size = new System.Drawing.Size(121, 16);
            this.lblTTDonHang.TabIndex = 0;
            this.lblTTDonHang.Text = "Thông tin đơn hàng";
            // 
            // lblDSSanPham
            // 
            this.lblDSSanPham.AutoSize = true;
            this.lblDSSanPham.Location = new System.Drawing.Point(63, 180);
            this.lblDSSanPham.Name = "lblDSSanPham";
            this.lblDSSanPham.Size = new System.Drawing.Size(133, 16);
            this.lblDSSanPham.TabIndex = 0;
            this.lblDSSanPham.Text = "Danh sách sản phẩm";
            // 
            // lblThanhToan
            // 
            this.lblThanhToan.AutoSize = true;
            this.lblThanhToan.Location = new System.Drawing.Point(63, 320);
            this.lblThanhToan.Name = "lblThanhToan";
            this.lblThanhToan.Size = new System.Drawing.Size(74, 16);
            this.lblThanhToan.TabIndex = 0;
            this.lblThanhToan.Text = "Thanh toán";
            // 
            // txtKhachHang
            // 
            this.txtKhachHang.Location = new System.Drawing.Point(150, 91);
            this.txtKhachHang.Name = "txtKhachHang";
            this.txtKhachHang.Size = new System.Drawing.Size(167, 22);
            this.txtKhachHang.TabIndex = 1;
            // 
            // txtSĐT
            // 
            this.txtSĐT.Location = new System.Drawing.Point(150, 133);
            this.txtSĐT.Name = "txtSĐT";
            this.txtSĐT.Size = new System.Drawing.Size(167, 22);
            this.txtSĐT.TabIndex = 1;
            // 
            // txtTTDonHang
            // 
            this.txtTTDonHang.Location = new System.Drawing.Point(350, 133);
            this.txtTTDonHang.Multiline = true;
            this.txtTTDonHang.Name = "txtTTDonHang";
            this.txtTTDonHang.Size = new System.Drawing.Size(216, 288);
            this.txtTTDonHang.TabIndex = 1;
            this.txtTTDonHang.Text = "Thông tin đặt hàng";
            // 
            // lstDS
            // 
            this.lstDS.FormattingEnabled = true;
            this.lstDS.ItemHeight = 16;
            this.lstDS.Items.AddRange(new object[] {
            "Doraemon",
            "Kính Vạn Hoa",
            "Harry Potter"});
            this.lstDS.Location = new System.Drawing.Point(66, 204);
            this.lstDS.Name = "lstDS";
            this.lstDS.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.lstDS.Size = new System.Drawing.Size(251, 100);
            this.lstDS.TabIndex = 2;
            // 
            // cboThanhToan
            // 
            this.cboThanhToan.FormattingEnabled = true;
            this.cboThanhToan.Items.AddRange(new object[] {
            "ATM"});
            this.cboThanhToan.Location = new System.Drawing.Point(66, 344);
            this.cboThanhToan.Name = "cboThanhToan";
            this.cboThanhToan.Size = new System.Drawing.Size(251, 24);
            this.cboThanhToan.TabIndex = 3;
            this.cboThanhToan.Text = "ATM";
            // 
            // btnDatHang
            // 
            this.btnDatHang.Location = new System.Drawing.Point(66, 388);
            this.btnDatHang.Name = "btnDatHang";
            this.btnDatHang.Size = new System.Drawing.Size(85, 33);
            this.btnDatHang.TabIndex = 4;
            this.btnDatHang.Text = "Đặt hàng";
            this.btnDatHang.UseVisualStyleBackColor = true;
            this.btnDatHang.Click += new System.EventHandler(this.btnDatHang_Click);
            // 
            // frmBTB3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(602, 452);
            this.Controls.Add(this.btnDatHang);
            this.Controls.Add(this.cboThanhToan);
            this.Controls.Add(this.lstDS);
            this.Controls.Add(this.txtTTDonHang);
            this.Controls.Add(this.txtSĐT);
            this.Controls.Add(this.txtKhachHang);
            this.Controls.Add(this.lblThanhToan);
            this.Controls.Add(this.lblDSSanPham);
            this.Controls.Add(this.lblTTDonHang);
            this.Controls.Add(this.lblSĐT);
            this.Controls.Add(this.lblKhachHang);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "frmBTB3";
            this.Text = "Chuong trinh dat hang";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.Label lblSĐT;
        private System.Windows.Forms.Label lblTTDonHang;
        private System.Windows.Forms.Label lblDSSanPham;
        private System.Windows.Forms.Label lblThanhToan;
        private System.Windows.Forms.TextBox txtKhachHang;
        private System.Windows.Forms.TextBox txtSĐT;
        private System.Windows.Forms.TextBox txtTTDonHang;
        private System.Windows.Forms.ListBox lstDS;
        private System.Windows.Forms.ComboBox cboThanhToan;
        private System.Windows.Forms.Button btnDatHang;
    }
}

