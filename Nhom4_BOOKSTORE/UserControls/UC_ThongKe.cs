using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DAL;
using Nhom4_BOOKSTORE.Reports;

namespace Nhom4_BOOKSTORE.UserControls
{
    public partial class UC_ThongKe : UserControl
    {
        BLL_SanPham bLL_SanPham = new BLL_SanPham();
        BLL_HoaDon bLL_HoaDon = new BLL_HoaDon();
        BLL_PhieuNhap bLL_PhieuNhap = new BLL_PhieuNhap();
        public UC_ThongKe()
        {
            InitializeComponent();
        }

        string trangThai_baoCao = "";
        private void button1_Click(object sender, EventArgs e)
        {
            trangThai_baoCao = "Tồn Kho";
            lbl_titleTK.Text = "Báo Cáo "+trangThai_baoCao;
            panel2.Visible = true;     
            lbl_tuNgay.Visible = false;
            lbl_denNgay.Visible = false;
            mtxt_tuNgay.Visible = false;
            mtxt_denNgay.Visible = false;
            btn_tonKho.BackColor = Color.Gainsboro;
            btn_hoaDon.BackColor = Color.Transparent;
            btn_phieuNhap.BackColor = Color.Transparent;
        }

        private void btn_inBaoCao_Click(object sender, EventArgs e)
        {
            switch (trangThai_baoCao)
            {
                case "Tồn Kho":
                    {
                        DataTable dt = bLL_SanPham.layThongTinSanPham();
                        RP_TonKho rp = new RP_TonKho();
                        rp.SetDataSource(dt);
                        crystalReports_BaoCao.ReportSource = rp;
                        break;
                    }
                case "Hóa Đơn":
                    {
                        DateTime tuNgay, denNgay;
                        if (mtxt_tuNgay.Text == "")
                        {
                            tuNgay = DateTime.Now;
                            MessageBox.Show("Không được để trống Ngày bắt đầu!", "Thông Báo");
                            return;
                        }
                        else
                        {
                            if (!DateTime.TryParseExact(mtxt_tuNgay.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out tuNgay))
                            {
                                MessageBox.Show("Ngày bắt đầu không đúng định dạng (dd/MM/yyyy)!", "Thông Báo");
                                return;
                            }
                        }

                        if (mtxt_denNgay.Text == "")
                        {
                            denNgay = DateTime.Now;  // Nếu không có ngày kết thúc, lấy ngày hiện tại
                        }
                        else
                        {
                            if (!DateTime.TryParseExact(mtxt_denNgay.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out denNgay))
                            {
                                MessageBox.Show("Ngày kết thúc không đúng định dạng (dd/MM/yyyy)!", "Thông Báo");
                                return;
                            }
                        }

                        DataTable dt = bLL_HoaDon.layHoaDonTheoNgay(tuNgay, denNgay);
                        RP_HoaDon rp = new RP_HoaDon();
                        rp.SetDataSource(dt);
                        rp.SetParameterValue("param_tuNgay", tuNgay.ToString("dd/MM/yyyy"));
                        rp.SetParameterValue("param_denNgay", denNgay.ToString("dd/MM/yyyy"));
                        crystalReports_BaoCao.ReportSource = rp;
                        break;
                    }
                case "Phiếu Nhập":
                    {
                        DateTime tuNgay, denNgay;
                        if (mtxt_tuNgay.Text == "") //Không biết kiểm tra độ dài chuỗi maskedtextbox :>
                        {
                            tuNgay = DateTime.Now;
                            MessageBox.Show("Không được để trống Ngày bắt đầu!", "Thông Báo");
                            return;
                        }
                        else
                        {
                            if (!DateTime.TryParseExact(mtxt_tuNgay.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out tuNgay))
                            {
                                MessageBox.Show("Ngày bắt đầu không đúng định dạng (dd/MM/yyyy)!", "Thông Báo");
                                return;
                            }
                        }

                        if (mtxt_denNgay.Text == "")
                        {
                            denNgay = DateTime.Now;  
                        }
                        else
                        {
                            if (!DateTime.TryParseExact(mtxt_denNgay.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out denNgay))
                            {
                                MessageBox.Show("Ngày kết thúc không đúng định dạng (dd/MM/yyyy)!", "Thông Báo");
                                return;
                            }
                        }

                        DataTable dt = bLL_PhieuNhap.layPhieuNhapTheoNgay(tuNgay, denNgay);
                        RP_PhieuNhap rp = new RP_PhieuNhap();
                        rp.SetDataSource(dt);
                        rp.SetParameterValue("param_tuNgay", tuNgay.ToString("dd/MM/yyyy"));
                        rp.SetParameterValue("param_denNgay", denNgay.ToString("dd/MM/yyyy"));
                        crystalReports_BaoCao.ReportSource = rp;
                        break;
                    }
                default:
                    {
                        MessageBox.Show("Không có trạng thái báo cáo");
                        break;
                    }
            }
        }

        private void btn_hoaDon_Click(object sender, EventArgs e)
        {
            trangThai_baoCao = "Hóa Đơn";
            lbl_titleTK.Text = "Báo Cáo " + trangThai_baoCao;
            panel2.Visible = true;
            lbl_tuNgay.Visible = true;
            lbl_denNgay.Visible = true;
            mtxt_tuNgay.Visible = true;
            mtxt_denNgay.Visible = true;
            btn_hoaDon.BackColor = Color.Gainsboro;
            btn_tonKho.BackColor = Color.Transparent;
            btn_phieuNhap.BackColor = Color.Transparent;
        }

        private void btn_phieuNhap_Click(object sender, EventArgs e)
        {
            trangThai_baoCao = "Phiếu Nhập";
            lbl_titleTK.Text = "Báo Cáo " + trangThai_baoCao;
            panel2.Visible = true;
            lbl_tuNgay.Visible = true;
            lbl_denNgay.Visible = true;
            mtxt_tuNgay.Visible = true;
            mtxt_denNgay.Visible = true;
            btn_phieuNhap.BackColor = Color.Gainsboro;
            btn_tonKho.BackColor = Color.Transparent;
            btn_hoaDon.BackColor = Color.Transparent;
        }
    }
}
