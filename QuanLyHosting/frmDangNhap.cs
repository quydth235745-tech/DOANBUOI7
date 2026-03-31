using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyHosting
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }



        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap_Click(sender, e);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmDangNhap.ActiveForm.Close();
        }

        private void checkMK_CheckedChanged(object sender, EventArgs e)
        {
            // Nếu người dùng đánh dấu tích vào ô Xem Mật Khẩu
            if (checkMK.Checked)
            {
                txtMatKhau.UseSystemPasswordChar = false; // Hiện chữ ra bình thường
            }
            else
            {
                txtMatKhau.UseSystemPasswordChar = true;  // Giấu thành các dấu chấm đen
            }
        }
    }
}
