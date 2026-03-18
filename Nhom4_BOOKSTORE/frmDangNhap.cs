using BLL;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nhom4_BOOKSTORE
{
    public partial class frmDangNhap : Form
    {
        BLL_TaiKhoan tkBLL = new BLL_TaiKhoan();
        BLL_NhanVien nvBLL = new BLL_NhanVien();

        public frmDangNhap()
        {
            InitializeComponent();
            txtTenDN.Focus();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDN = txtTenDN.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            DTO_TaiKhoan tk = tkBLL.Login(tenDN, matKhau);

            if (txtTenDN.Text.Length == 0 || txtMatKhau.Text.Length == 0)
                MessageBox.Show("Không được bỏ trống bất kỳ trường nào!", "Thông báo");
            else if (tk != null)
            {
                DTO_NhanVien nv = nvBLL.layTheoTenDN(tenDN);
                if (tk.VaiTro.Equals("Admin"))
                {
                    this.Hide();
                    frmMain frmMain = new frmMain(tk.VaiTro, tenDN);
                    frmMain.ShowDialog();
                }
                else if (nv.TrangThai.Equals("Đã nghỉ"))
                    MessageBox.Show("Nhân viên đã nghỉ không thể đăng nhập!", "Thông báo");
                else
                {
                    this.Hide();
                    frmMain frmMain = new frmMain(tk.VaiTro, tenDN);
                    frmMain.ShowDialog();
                }
            }
            else
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng", "Thông báo");
        }

        private void chkHienThiMK_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHienThiMK.Checked)
            {
                txtMatKhau.PasswordChar = '\0';
            }
            else
                txtMatKhau.PasswordChar = '*';
        }

        private void frmDangNhap_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult r = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.No)
                e.Cancel = true;
            else
                Application.ExitThread();
        }
    }
}
