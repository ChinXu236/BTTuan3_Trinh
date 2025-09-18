using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BAITAP_BUOI3
{
    public partial class frmBTB3 : Form
    {
        public frmBTB3()
        {
            InitializeComponent();
        }

        private void btnDatHang_Click(object sender, EventArgs e)
        {
            string KH = txtKhachHang.Text;
            string SDT = txtSĐT.Text;

            StringBuilder sp = new StringBuilder();
            foreach (var item in lstDS.SelectedItems)
            {
                sp.AppendLine("- " + item.ToString());
            }

            string thanhtoan = cboThanhToan.SelectedItem.ToString();

            txtTTDonHang.Text = "Thông tin đặt hàng" + Environment.NewLine +
                                "Khách hàng: " + KH + Environment.NewLine +
                                "Điện thoại: " + SDT + Environment.NewLine +
                                "Sản phẩm đặt mua: " + Environment.NewLine + sp.ToString() + 
                                "Cách thanh toán: " + thanhtoan;

        }
    }
}
