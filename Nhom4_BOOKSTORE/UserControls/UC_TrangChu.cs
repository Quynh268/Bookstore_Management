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
using System.Windows.Forms.DataVisualization.Charting;

namespace Nhom4_BOOKSTORE.UserControls
{
    public partial class UC_TrangChu : UserControl
    {
        public UC_TrangChu()
        {
            InitializeComponent();
        }

        BLL_HoaDon bLL_HoaDon = new BLL_HoaDon();
        BLL_Loai bLL_Loai = new BLL_Loai();
        BLL_ChiTietHD bLL_ChiTietHD = new BLL_ChiTietHD();
        private void loadChartDoanhThu(DateTime nam)
        {
            chart_doanhThu.Series["dt_theoTime"].Points.Clear();
            chart_doanhThu.Titles["Title1"].Text = "DOANH THU TRONG NĂM " + nam.Year.ToString();
            List<DTO_HoaDon> doanhThuNamNay = bLL_HoaDon.layDoanhThuNam(nam.Year);
            for (int i = 1; i<=12; i++)
            {
                // Kiểm tra xem tháng hiện tại có trong danh sách doanh thu không
                var doanhThuThang = doanhThuNamNay.FirstOrDefault(dt => dt.NgayLapHD.Month == i);

                if (doanhThuThang != null)
                {
                    chart_doanhThu.Series["dt_theoTime"].Points.AddXY("Tháng " + i, doanhThuThang.PhaiTra);
                }
                else
                {
                    chart_doanhThu.Series["dt_theoTime"].Points.AddXY("Tháng " + i, 0);
                }

            }
        }
        
        private void loadLabelKH(DateTime homNay)
        {
            int tongKH_homNay = bLL_HoaDon.layTongSoKhachTheoNgay(homNay);
            lbl_hienTongKH.Text = tongKH_homNay.ToString();
        }

        private void loadLabelDT(DateTime homNay)
        {
            double doanhThu_homNay = bLL_HoaDon.layDoanhThuTheoNgay(homNay);
            if(doanhThu_homNay > 0)
            {
                doanhThu_homNay /= 1000; //Tính theo KVND để số đỡ dài
                lbl_hienDoanhThu.Text = doanhThu_homNay.ToString() + "K";
            }
            else
            {
                lbl_hienDoanhThu.Text = doanhThu_homNay.ToString();
            }    
            
        }

        private void loadLabelSP(DateTime homNay)
        {
            int luongSP_homNay = bLL_HoaDon.laySoLuongSanPhamDaBanTheoNgay(homNay);
            lbl_hienSPDaBan.Text = luongSP_homNay.ToString();
        }

        private void loadChartDT()
        {
            List<DTO_Loai> lst = bLL_Loai.layDoanhThuTheoLoai();
            foreach (var item in lst)
            {
                chart_dtTheoTL.Series["dt_theoLoai"].Points.AddXY(item.TenLoai, item.doanhThu);
            }    
        }

        private void loadChartTopSP()
        {
            List<DTO_ChiTietHD> lst = bLL_ChiTietHD.layDanhSachSanPhamBanChay().OrderBy(item => item.SLMua).ToList();
            foreach (var item in lst)
            {
                chart_topSP.Series["topSLSP"].Points.AddXY(item.tenSP, item.SLMua);
            }
        }
        private void load_cbNam()
        {
            List<DTO_HoaDon> lst = bLL_HoaDon.layNamCoDoanhThu().OrderByDescending(item => item.NgayLapHD.Year).ToList();
            cb_nam.Items.Clear();
            foreach (var item in lst)
            {
                cb_nam.Items.Add(item.NgayLapHD.Year);
            }
            if (cb_nam.Items.Count > 0)
            {
                cb_nam.SelectedIndex = 0; 
            }
        }
        private void UC_TrangChu_Load(object sender, EventArgs e)
        {
            DateTime homNay = DateTime.Now;
            loadChartDoanhThu(homNay);
            loadLabelKH(homNay);
            loadLabelDT(homNay);
            loadLabelSP(homNay);
            loadChartDT();
            loadChartTopSP();
            load_cbNam();
        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cb_nam_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_nam.SelectedItem != null)
            {
                string selectedYear = cb_nam.SelectedItem.ToString();
                DateTime nam = new DateTime(Convert.ToInt32(selectedYear), 1, 1);
                loadChartDoanhThu(nam);
            }
        }
    }
}
