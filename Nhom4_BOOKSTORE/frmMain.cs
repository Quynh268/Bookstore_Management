using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DAL;
using Nhom4_BOOKSTORE.UserControls;
namespace Nhom4_BOOKSTORE
{
    public partial class frmMain : Form
    {
        public frmMain(string role, string username)
        {
            InitializeComponent();
            if (role.Equals("Admin"))
            {
                UC_TrangChu uc = new UC_TrangChu();
                addUC(uc);
                lblTitle.Text = "Trang Chủ";
                lblNguoiDung.Text = "Hi, Admin";
            }
            else
            {
                UC_TrangChu uc = new UC_TrangChu();
                addUC(uc);
                lblTitle.Text = "Trang Chủ";
                lblNguoiDung.Text = "Hi, " + GetEmpName(username);
                btnNhanVien.Visible = false;
                btnKhuyenMai.Visible = false;
                btnPhieuNhap.Visible = false;
                btnThongKe.Visible = false;
            }
        }
        public string GetEmpName(string username)
        {
            string empName = " ";
            using (SqlConnection con = new SqlConnection(DBConnect.conn))
            {
                string selectStr = "Select TENNV From NHANVIEN Where TENDN = @Username";
                SqlCommand cmd = new SqlCommand(selectStr, con);
                cmd.Parameters.AddWithValue("@Username", username);

                con.Open();

                SqlDataReader read = cmd.ExecuteReader();
                if (read.Read())
                    empName = read["TENNV"].ToString();
            }
            return empName;
        }
        private void addUC(UserControl uc)
        {
            uc.Dock = DockStyle.Fill;
            pnlMain.Controls.Clear();
            pnlMain.Controls.Add(uc);
            uc.BringToFront();
        }
        bool isLogout = false;
        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            isLogout = true;
            this.Hide();
            frmDangNhap frmdn = new frmDangNhap();
            frmdn.ShowDialog();
            this.Show();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult r = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.No)
            {
                if (!isLogout)
                    e.Cancel = true;
            }
            else
                Application.ExitThread();
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            UC_SanPham uc = new UC_SanPham();
            addUC(uc);
            lblTitle.Text = "Sản Phẩm";
        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            UC_KhachHang uc = new UC_KhachHang();
            addUC(uc);
            lblTitle.Text = "Khách Hàng";
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            UC_NhanVien uc = new UC_NhanVien();
            addUC(uc);
            lblTitle.Text = "Nhân Viên";
        }
        private void btnKhuyenMai_Click(object sender, EventArgs e)
        {
            UC_KhuyenMai uc = new UC_KhuyenMai();
            addUC(uc);
            lblTitle.Text = "Khuyến Mãi";
        }
        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            UC_HoaDon uc = new UC_HoaDon();
            addUC(uc);
            lblTitle.Text = "Hóa Đơn";
        }

        private void btnPhieuNhap_Click(object sender, EventArgs e)
        {
            UC_PhieuNhap uc = new UC_PhieuNhap();
            addUC(uc);
            lblTitle.Text = "Phiếu Nhập";
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            UC_ThongKe uc = new UC_ThongKe();
            addUC(uc);
            lblTitle.Text = "Thống Kê";
        }

        private void ptbAvt_Click(object sender, EventArgs e)
        {
            UC_TrangChu uc = new UC_TrangChu();
            addUC(uc);
            lblTitle.Text = "Trang Chủ";
        }
    }
}
