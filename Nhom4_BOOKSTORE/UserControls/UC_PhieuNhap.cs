using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Globalization;
using DTO;
using BLL;

namespace Nhom4_BOOKSTORE.UserControls
{
    public partial class UC_PhieuNhap : UserControl
    {
        private BLL_PhieuNhap bllpn = new BLL_PhieuNhap();
        private BLL_SanPham bllsp = new BLL_SanPham();
        public UC_PhieuNhap()
        {
            InitializeComponent();
            btnXacNhan.Enabled = false;
            btnHuyPN.Enabled = false;
            btnXoaSP.Enabled = false;
            btnNhapLai.Enabled = false;
            btnLuuPN.Enabled = false;
            txtDonGia.Enabled = false;
            txtMaPN.Enabled = txtTongDat.Enabled = dtpNgayDat.Enabled = txtMaSP.Enabled = btnThemSP.Enabled = false;
            cboNCC.Enabled = cboTenSP.Enabled = txtSoLuong.Enabled = false;
        }

        private void UC_PhieuNhap_Load(object sender, EventArgs e)
        {
            LoadPN();
            LoadPNChoXN();
            LoadNCC();
            CanDeuCot(lstvPNHT);
            CanDeuCot(lstvPNChoXacNhan);
            CanDeuCot(lstvCTPN);
            UpdateCboTenSP();
            UpdateCboNCC();
        }

        private void CanDeuCot(ListView lstV)
        {
            foreach (ColumnHeader column in lstV.Columns)
            {
                column.Width = lstV.Width / lstV.Columns.Count;
            }
        }

        public void LoadPN()
        {
            var dsPN = bllpn.getAllPN();
            lstvPNHT.Items.Clear();
            foreach (var item in dsPN)
            {
                lstvPNHT.Items.Add(item.MaPN).SubItems.AddRange(new[]
                {
                    item.NgayDat.ToString("dd/MM/yyyy"),
                    item.TongDat.ToString("N0", new CultureInfo("vi-VN")) +" VND"
                });
            }
        }

        public void LoadPNChoXN()
        {
            var dsPNChoXN = bllpn.getAllPNChoXN();
            lstvPNChoXacNhan.Items.Clear();
            foreach (var item in dsPNChoXN)
            {
                lstvPNChoXacNhan.Items.Add(item.MaPN).SubItems.AddRange(new[]
                {
                    item.NgayDat.ToString("dd/MM/yyyy"),
                    item.TongDat.ToString("N0", new CultureInfo("vi-VN")) + " VND"
                });
            }
        }

        public void LoadNCC()
        {
            var dsNCC = bllpn.getAllNCC();
            cboNCC.DataSource = dsNCC;
            cboNCC.DisplayMember = "TENNNC";
            cboNCC.ValueMember = "MANCC";
            if (cboNCC.Items.Count > 0)
            {
                cboNCC.SelectedIndex = 0;
            }
        }

        public void LoadSP()
        {
            cboTenSP.DataSource = bllsp.getALLSP();
            cboTenSP.DisplayMember = "TENSP";
            cboTenSP.ValueMember = "TENSP";
            if (cboTenSP.Items.Count > 0)
            {
                cboTenSP.SelectedIndex = 0;
            }
        }
        private void UpdateCboTenSP()
        {
            List<DTO_SanPham> danhSachSP = bllsp.getALLSP();

            List<string> danhSachTenSP = new List<string> { "Chọn sản phẩm" };

            danhSachTenSP.AddRange(danhSachSP.Select(sp => sp.TenSP));

            cboTenSP.DataSource = danhSachTenSP;

            cboTenSP.SelectedIndex = 0;
        }

        private void UpdateCboNCC()
        {
            List<DTO_NCC> dsNCC = bllpn.getAllNCC();
            List<string> dsTenNCC = new List<string> { "Chọn nhà cung cấp" };
            dsTenNCC.AddRange(dsNCC.Select(ncc => ncc.TenNCC));
            cboNCC.DataSource = dsTenNCC;
            cboNCC.SelectedIndex = 0;
        }

        private void lstvPNHT_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstvPNHT.SelectedItems.Count > 0)
            {
                lstvPNChoXacNhan.SelectedItems.Clear();
                lstvCTPN.Items.Clear();
                string mapn = lstvPNHT.SelectedItems[0].Text.Trim();
                var dt = bllpn.LayPNBangID(mapn);
                var cthds = bllpn.LayCTPNBangID(mapn);
                CapNhatPN(dt);
                CapNhatCTPN(cthds);
            }
        }

        private void lstvPNChoXacNhan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstvPNChoXacNhan.SelectedItems.Count > 0)
            {
                lstvPNHT.SelectedItems.Clear();
                lstvCTPN.Items.Clear();
                string mapn = lstvPNChoXacNhan.SelectedItems[0].Text.Trim();
                var dt = bllpn.LayPNBangID(mapn);
                var ctpns = bllpn.LayCTPNBangID(mapn);
                CapNhatPN(dt);
                CapNhatCTPN(ctpns);

                btnXacNhan.Enabled = btnHuyPN.Enabled = true;
            }
            else
                btnXacNhan.Enabled = btnHuyPN.Enabled = false;
        }

        private void lstvCTPN_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstvCTPN.SelectedItems.Count > 0)
            {
                string tensp = lstvCTPN.SelectedItems[0].Text.Trim();
                cboTenSP.SelectedValue = tensp;
            }
        }

        private void CapNhatPN(DataTable dt)
        {
            if (dt.Rows.Count > 0)
            {
                txtMaPN.Text = dt.Rows[0][0].ToString();
                dtpNgayDat.Value = DateTime.Parse(dt.Rows[0][1].ToString());
                txtTongDat.Text = Convert.ToDecimal(dt.Rows[0][2]).ToString("N0") + " VND";
                cboNCC.Text = dt.Rows[0][3].ToString();
            }
            else
            {
                MessageBox.Show("Không có dữ liệu để hiển thị.");
            }
        }

        private void CapNhatCTPN(DataTable cthds)
        {
            foreach (DataRow row in cthds.Rows)
            {
                ListViewItem item = new ListViewItem(row[0].ToString());
                item.SubItems.Add(row[1].ToString());
                item.SubItems.Add(String.Format(new CultureInfo("vi-VN"), "{0:N0} VND", row[2]));
                item.SubItems.Add(String.Format(new CultureInfo("vi-VN"), "{0:N0} VND", row[3]));
                lstvCTPN.Items.Add(item);
            }
        }

        private void ShowMessage(bool success, string successMsg, string failMsg)
        {
            MessageBox.Show(success ? successMsg : failMsg);
        }

        private void btnTaoPN_Click(object sender, EventArgs e)
        {

            cboTenSP.Enabled = txtSoLuong.Enabled = btnThemSP.Enabled = true;
            lstvPNHT.Enabled = lstvPNChoXacNhan.Enabled = false;
            txtMaPN.Clear();
            txtDonGia.Clear();
            txtTongDat.Clear();
            lstvCTPN.Items.Clear();
            if (lstvCTPN.Items.Count > 0)
                btnLuuPN.Enabled = true;
            LoadSP();
            string mapn = bllpn.TaoMaPN();
            txtMaPN.Text = mapn;
            DateTime ngaydat = dtpNgayDat.Value = DateTime.Now;
            string mancc = cboNCC.SelectedValue.ToString();
            cboNCC.Enabled = true;

            DTO_PhieuNhap pn = new DTO_PhieuNhap(mapn, ngaydat, 0, mancc);
            MessageBox.Show($"MAPN: {pn.MaPN}, NGAYDAT: {pn.NgayDat}, TONGDAT: {pn.TongDat}, MANCC: {pn.MaNCC}");

            ShowMessage(bllpn.TaoPN(pn), "Tạo phiếu nhập thành công", "Tạo phiếu nhập thất bại");
        }

        private void cboTenSP_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSoLuong.Clear();
            string tensp = cboTenSP.SelectedValue.ToString();
            DataTable spTable = bllsp.LaySPBangTen(tensp);

            if (spTable.Rows.Count > 0)
            {
                DataRow sp = spTable.Rows[0];
                txtMaSP.Text = sp["MASP"].ToString();
                txtDonGia.Text = Convert.ToDecimal(sp["GIANHAP"]).ToString("N0");
            }
        }

        private bool KTraSL()
        {
            int sldat = int.Parse(txtSoLuong.Text);
            if (sldat < 1)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            if (!KTraSL())
            {
                MessageBox.Show("Số lượng phải lớn hơn 0", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                string mapn = txtMaPN.Text;
                string masp = txtMaSP.Text;
                int sl = int.Parse(txtSoLuong.Text);
                decimal giadat = decimal.Parse(txtDonGia.Text);
                decimal ttien = sl * giadat;

                DTO_ChiTietPN ctpn = new DTO_ChiTietPN(mapn, masp, sl, giadat, ttien);

                if (bllpn.TaoCTPN(ctpn))
                {
                    MessageBox.Show("Thêm chi tiết phiếu nhập thành công");
                    lstvCTPN.Items.Add(cboTenSP.Text).SubItems.AddRange(new[]
                    {
                        sl.ToString(),
                        giadat.ToString("N0", new CultureInfo("vi-VN")) + " VND",
                        ttien.ToString("N0", new CultureInfo("vi-VN")) + " VND"
                    });

                    decimal tongDat = bllpn.GetTongDat(mapn);
                    txtTongDat.Text = tongDat.ToString("N0", new CultureInfo("vi-VN")) + " VND";
                }
            }
            lstvCTPN.Refresh();
            btnLuuPN.Enabled = true;
            btnXoaSP.Enabled = true;
        }

        public void CapNhatSauXoa(string mapn)
        {
            lstvCTPN.Items.Clear();
            decimal tongdat = 0;
            if (!string.IsNullOrEmpty(mapn))
            {
                DataTable cthds = bllpn.LayCTPNBangID(mapn);
                foreach (DataRow dr in cthds.Rows)
                {
                    string tensp = dr[0].ToString();
                    string sldat = dr[1].ToString();
                    decimal giadat = decimal.Parse(dr[2].ToString());
                    decimal ttien = decimal.Parse(dr[3].ToString());

                    tongdat += ttien;
                    string giaFormat = giadat.ToString("N0", new CultureInfo("vi-VN")) + " VND";
                    string ttienFormat = ttien.ToString("N0", new CultureInfo("vi-VN")) + " VND";
                    lstvCTPN.Items.Add(tensp).SubItems.AddRange(new[] { sldat, giaFormat, ttienFormat });
                }
                txtTongDat.Text = tongdat.ToString("N0", new CultureInfo("vi-VN")) + " VND";
            }
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            string mapn = txtMaPN.Text;
            string masp = cboTenSP.SelectedValue.ToString();
            MessageBox.Show(mapn + " - " + masp);
            bool kq = bllpn.XoaCTPN(mapn, masp);

            ShowMessage(kq, "Xóa sản phẩm thành công", "Xóa sản phẩm thất bại");
            CapNhatSauXoa(mapn);
        }

        private void btnLuuPN_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Lưu phiếu nhập thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            lstvCTPN.Items.Clear();
            UC_PhieuNhap_Load(sender, e);
            btnLuuPN.Enabled = btnXoaSP.Enabled = false;
            lstvPNHT.Enabled = true;
            lstvPNChoXacNhan.Enabled = true;
            btnXacNhan.Enabled = false;
            btnHuyPN.Enabled = false;
            btnXoaSP.Enabled = false;
            btnNhapLai.Enabled = false;
            btnLuuPN.Enabled = false;
            txtDonGia.Enabled = false;
            txtMaPN.Enabled = txtTongDat.Enabled = dtpNgayDat.Enabled = txtMaSP.Enabled = btnThemSP.Enabled = false;
            cboNCC.Enabled = cboTenSP.Enabled = txtSoLuong.Enabled = false;

            txtSoLuong.Clear();
            txtDonGia.Clear();
            txtMaSP.Clear();
            txtTongDat.Clear();
        }

        private void btnNhapLai_Click(object sender, EventArgs e)
        {

        }
    }
}