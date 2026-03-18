using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Nhom4_BOOKSTORE.UserControls
{
    partial class UC_PhieuNhap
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel14 = new System.Windows.Forms.Panel();
            this.panel15 = new System.Windows.Forms.Panel();
            this.panel21 = new System.Windows.Forms.Panel();
            this.btnThemSP = new System.Windows.Forms.Button();
            this.btnXoaSP = new System.Windows.Forms.Button();
            this.panel23 = new System.Windows.Forms.Panel();
            this.panel26 = new System.Windows.Forms.Panel();
            this.btnLuuPN = new System.Windows.Forms.Button();
            this.panel25 = new System.Windows.Forms.Panel();
            this.btnNhapLai = new System.Windows.Forms.Button();
            this.panel24 = new System.Windows.Forms.Panel();
            this.btnTaoPN = new System.Windows.Forms.Button();
            this.txtSoLuong = new System.Windows.Forms.TextBox();
            this.txtDonGia = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtMaSP = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cboTenSP = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.panel17 = new System.Windows.Forms.Panel();
            this.panel19 = new System.Windows.Forms.Panel();
            this.dtpNgayDat = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTongDat = new System.Windows.Forms.TextBox();
            this.panel18 = new System.Windows.Forms.Panel();
            this.cboNCC = new System.Windows.Forms.ComboBox();
            this.txtMaPN = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel16 = new System.Windows.Forms.Panel();
            this.lstvCTPN = new System.Windows.Forms.ListView();
            this.colTenSP = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSoLuong = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDonGia = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colThanhTien = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panel13 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.panel12 = new System.Windows.Forms.Panel();
            this.lstvPNChoXacNhan = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panel10 = new System.Windows.Forms.Panel();
            this.panel22 = new System.Windows.Forms.Panel();
            this.btnHuyPN = new System.Windows.Forms.Button();
            this.panel20 = new System.Windows.Forms.Panel();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.panel9 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.panel7 = new System.Windows.Forms.Panel();
            this.panel8 = new System.Windows.Forms.Panel();
            this.lstvPNHT = new System.Windows.Forms.ListView();
            this.colMaPN = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colNgayDat = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colTongDat = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panel11 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel14.SuspendLayout();
            this.panel15.SuspendLayout();
            this.panel21.SuspendLayout();
            this.panel23.SuspendLayout();
            this.panel26.SuspendLayout();
            this.panel25.SuspendLayout();
            this.panel24.SuspendLayout();
            this.panel17.SuspendLayout();
            this.panel19.SuspendLayout();
            this.panel18.SuspendLayout();
            this.panel16.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel12.SuspendLayout();
            this.panel10.SuspendLayout();
            this.panel22.SuspendLayout();
            this.panel20.SuspendLayout();
            this.panel9.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel8.SuspendLayout();
            this.panel11.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1346, 686);
            this.panel1.TabIndex = 0;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.panel14);
            this.panel4.Controls.Add(this.panel13);
            this.panel4.Controls.Add(this.panel5);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(33, 0);
            this.panel4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1280, 686);
            this.panel4.TabIndex = 2;
            // 
            // panel14
            // 
            this.panel14.Controls.Add(this.panel15);
            this.panel14.Controls.Add(this.panel16);
            this.panel14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel14.Location = new System.Drawing.Point(0, 352);
            this.panel14.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel14.Name = "panel14";
            this.panel14.Size = new System.Drawing.Size(1280, 304);
            this.panel14.TabIndex = 4;
            // 
            // panel15
            // 
            this.panel15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel15.Controls.Add(this.panel21);
            this.panel15.Controls.Add(this.panel23);
            this.panel15.Controls.Add(this.txtSoLuong);
            this.panel15.Controls.Add(this.txtDonGia);
            this.panel15.Controls.Add(this.label10);
            this.panel15.Controls.Add(this.txtMaSP);
            this.panel15.Controls.Add(this.label9);
            this.panel15.Controls.Add(this.cboTenSP);
            this.panel15.Controls.Add(this.label8);
            this.panel15.Controls.Add(this.label7);
            this.panel15.Controls.Add(this.panel17);
            this.panel15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel15.Location = new System.Drawing.Point(692, 0);
            this.panel15.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel15.Name = "panel15";
            this.panel15.Size = new System.Drawing.Size(588, 304);
            this.panel15.TabIndex = 1;
            // 
            // panel21
            // 
            this.panel21.Controls.Add(this.btnThemSP);
            this.panel21.Controls.Add(this.btnXoaSP);
            this.panel21.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel21.Location = new System.Drawing.Point(0, 204);
            this.panel21.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel21.Name = "panel21";
            this.panel21.Size = new System.Drawing.Size(586, 52);
            this.panel21.TabIndex = 10;
            // 
            // btnThemSP
            // 
            this.btnThemSP.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnThemSP.Location = new System.Drawing.Point(182, 4);
            this.btnThemSP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnThemSP.Name = "btnThemSP";
            this.btnThemSP.Size = new System.Drawing.Size(166, 35);
            this.btnThemSP.TabIndex = 9;
            this.btnThemSP.Text = "Thêm sản phẩm";
            this.btnThemSP.UseVisualStyleBackColor = true;
            this.btnThemSP.Click += new System.EventHandler(this.btnThemSP_Click);
            // 
            // btnXoaSP
            // 
            this.btnXoaSP.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnXoaSP.Location = new System.Drawing.Point(420, 4);
            this.btnXoaSP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnXoaSP.Name = "btnXoaSP";
            this.btnXoaSP.Size = new System.Drawing.Size(166, 35);
            this.btnXoaSP.TabIndex = 9;
            this.btnXoaSP.Text = "Xóa sản phẩm";
            this.btnXoaSP.UseVisualStyleBackColor = true;
            this.btnXoaSP.Click += new System.EventHandler(this.btnXoaSP_Click);
            // 
            // panel23
            // 
            this.panel23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel23.Controls.Add(this.panel26);
            this.panel23.Controls.Add(this.panel25);
            this.panel23.Controls.Add(this.panel24);
            this.panel23.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel23.Location = new System.Drawing.Point(0, 256);
            this.panel23.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel23.Name = "panel23";
            this.panel23.Size = new System.Drawing.Size(586, 46);
            this.panel23.TabIndex = 8;
            // 
            // panel26
            // 
            this.panel26.Controls.Add(this.btnLuuPN);
            this.panel26.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel26.Location = new System.Drawing.Point(199, 0);
            this.panel26.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel26.Name = "panel26";
            this.panel26.Size = new System.Drawing.Size(167, 44);
            this.panel26.TabIndex = 2;
            // 
            // btnLuuPN
            // 
            this.btnLuuPN.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuuPN.AutoSize = true;
            this.btnLuuPN.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLuuPN.Location = new System.Drawing.Point(25, 5);
            this.btnLuuPN.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLuuPN.Name = "btnLuuPN";
            this.btnLuuPN.Size = new System.Drawing.Size(157, 38);
            this.btnLuuPN.TabIndex = 7;
            this.btnLuuPN.Text = "Lưu phiếu nhập";
            this.btnLuuPN.UseVisualStyleBackColor = true;
            this.btnLuuPN.Click += new System.EventHandler(this.btnLuuPN_Click);
            // 
            // panel25
            // 
            this.panel25.Controls.Add(this.btnNhapLai);
            this.panel25.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel25.Location = new System.Drawing.Point(366, 0);
            this.panel25.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel25.Name = "panel25";
            this.panel25.Size = new System.Drawing.Size(218, 44);
            this.panel25.TabIndex = 1;
            // 
            // btnNhapLai
            // 
            this.btnNhapLai.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNhapLai.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNhapLai.Location = new System.Drawing.Point(18, 5);
            this.btnNhapLai.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnNhapLai.Name = "btnNhapLai";
            this.btnNhapLai.Size = new System.Drawing.Size(141, 35);
            this.btnNhapLai.TabIndex = 7;
            this.btnNhapLai.Text = "Nhập lại phiếu";
            this.btnNhapLai.UseVisualStyleBackColor = true;
            this.btnNhapLai.Click += new System.EventHandler(this.btnNhapLai_Click);
            // 
            // panel24
            // 
            this.panel24.Controls.Add(this.btnTaoPN);
            this.panel24.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel24.Location = new System.Drawing.Point(0, 0);
            this.panel24.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel24.Name = "panel24";
            this.panel24.Size = new System.Drawing.Size(199, 44);
            this.panel24.TabIndex = 0;
            // 
            // btnTaoPN
            // 
            this.btnTaoPN.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTaoPN.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnTaoPN.Location = new System.Drawing.Point(44, 5);
            this.btnTaoPN.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnTaoPN.Name = "btnTaoPN";
            this.btnTaoPN.Size = new System.Drawing.Size(141, 35);
            this.btnTaoPN.TabIndex = 7;
            this.btnTaoPN.Text = "Tạo phiếu nhập";
            this.btnTaoPN.UseVisualStyleBackColor = true;
            this.btnTaoPN.Click += new System.EventHandler(this.btnTaoPN_Click);
            // 
            // txtSoLuong
            // 
            this.txtSoLuong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSoLuong.Location = new System.Drawing.Point(523, 125);
            this.txtSoLuong.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSoLuong.Name = "txtSoLuong";
            this.txtSoLuong.Size = new System.Drawing.Size(188, 34);
            this.txtSoLuong.TabIndex = 6;
            // 
            // txtDonGia
            // 
            this.txtDonGia.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDonGia.Location = new System.Drawing.Point(523, 176);
            this.txtDonGia.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDonGia.Name = "txtDonGia";
            this.txtDonGia.Size = new System.Drawing.Size(188, 34);
            this.txtDonGia.TabIndex = 6;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label10.Location = new System.Drawing.Point(420, 126);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(96, 28);
            this.label10.TabIndex = 4;
            this.label10.Text = "Số lượng:";
            // 
            // txtMaSP
            // 
            this.txtMaSP.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMaSP.Location = new System.Drawing.Point(159, 176);
            this.txtMaSP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtMaSP.Name = "txtMaSP";
            this.txtMaSP.Size = new System.Drawing.Size(188, 34);
            this.txtMaSP.TabIndex = 6;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label9.Location = new System.Drawing.Point(420, 177);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(85, 28);
            this.label9.TabIndex = 4;
            this.label9.Text = "Đơn giá:";
            // 
            // cboTenSP
            // 
            this.cboTenSP.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cboTenSP.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboTenSP.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboTenSP.FormattingEnabled = true;
            this.cboTenSP.Location = new System.Drawing.Point(159, 126);
            this.cboTenSP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cboTenSP.Name = "cboTenSP";
            this.cboTenSP.Size = new System.Drawing.Size(188, 36);
            this.cboTenSP.TabIndex = 5;
            this.cboTenSP.Click += new System.EventHandler(this.cboTenSP_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label8.Location = new System.Drawing.Point(19, 178);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(133, 28);
            this.label8.TabIndex = 4;
            this.label8.Text = "Mã sản phẩm:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label7.Location = new System.Drawing.Point(19, 128);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(134, 28);
            this.label7.TabIndex = 4;
            this.label7.Text = "Tên sản phẩm:";
            // 
            // panel17
            // 
            this.panel17.Controls.Add(this.panel19);
            this.panel17.Controls.Add(this.panel18);
            this.panel17.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel17.Location = new System.Drawing.Point(0, 0);
            this.panel17.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel17.Name = "panel17";
            this.panel17.Size = new System.Drawing.Size(586, 102);
            this.panel17.TabIndex = 2;
            // 
            // panel19
            // 
            this.panel19.Controls.Add(this.dtpNgayDat);
            this.panel19.Controls.Add(this.label5);
            this.panel19.Controls.Add(this.label4);
            this.panel19.Controls.Add(this.txtTongDat);
            this.panel19.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel19.Location = new System.Drawing.Point(392, 0);
            this.panel19.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel19.Name = "panel19";
            this.panel19.Size = new System.Drawing.Size(194, 102);
            this.panel19.TabIndex = 1;
            // 
            // dtpNgayDat
            // 
            this.dtpNgayDat.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayDat.Location = new System.Drawing.Point(131, 20);
            this.dtpNgayDat.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpNgayDat.Name = "dtpNgayDat";
            this.dtpNgayDat.Size = new System.Drawing.Size(188, 26);
            this.dtpNgayDat.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label5.Location = new System.Drawing.Point(29, 72);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 28);
            this.label5.TabIndex = 0;
            this.label5.Text = "Tổng đặt:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label4.Location = new System.Drawing.Point(29, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 28);
            this.label4.TabIndex = 0;
            this.label4.Text = "Ngày đặt:";
            // 
            // txtTongDat
            // 
            this.txtTongDat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTongDat.Location = new System.Drawing.Point(131, 70);
            this.txtTongDat.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTongDat.Name = "txtTongDat";
            this.txtTongDat.Size = new System.Drawing.Size(188, 34);
            this.txtTongDat.TabIndex = 1;
            // 
            // panel18
            // 
            this.panel18.Controls.Add(this.cboNCC);
            this.panel18.Controls.Add(this.txtMaPN);
            this.panel18.Controls.Add(this.label3);
            this.panel18.Controls.Add(this.label6);
            this.panel18.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel18.Location = new System.Drawing.Point(0, 0);
            this.panel18.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel18.Name = "panel18";
            this.panel18.Size = new System.Drawing.Size(392, 102);
            this.panel18.TabIndex = 0;
            // 
            // cboNCC
            // 
            this.cboNCC.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cboNCC.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboNCC.FormattingEnabled = true;
            this.cboNCC.Location = new System.Drawing.Point(159, 72);
            this.cboNCC.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cboNCC.Name = "cboNCC";
            this.cboNCC.Size = new System.Drawing.Size(188, 28);
            this.cboNCC.TabIndex = 2;
            // 
            // txtMaPN
            // 
            this.txtMaPN.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMaPN.Location = new System.Drawing.Point(159, 16);
            this.txtMaPN.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtMaPN.Name = "txtMaPN";
            this.txtMaPN.ReadOnly = true;
            this.txtMaPN.Size = new System.Drawing.Size(188, 34);
            this.txtMaPN.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label3.Location = new System.Drawing.Point(19, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(147, 28);
            this.label3.TabIndex = 0;
            this.label3.Text = "Mã phiếu nhập:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label6.Location = new System.Drawing.Point(19, 74);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(136, 28);
            this.label6.TabIndex = 0;
            this.label6.Text = "Nhà cung cấp:";
            // 
            // panel16
            // 
            this.panel16.Controls.Add(this.lstvCTPN);
            this.panel16.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel16.Location = new System.Drawing.Point(0, 0);
            this.panel16.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel16.Name = "panel16";
            this.panel16.Size = new System.Drawing.Size(692, 304);
            this.panel16.TabIndex = 0;
            // 
            // lstvCTPN
            // 
            this.lstvCTPN.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colTenSP,
            this.colSoLuong,
            this.colDonGia,
            this.colThanhTien});
            this.lstvCTPN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstvCTPN.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lstvCTPN.FullRowSelect = true;
            this.lstvCTPN.GridLines = true;
            this.lstvCTPN.HideSelection = false;
            this.lstvCTPN.Location = new System.Drawing.Point(0, 0);
            this.lstvCTPN.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lstvCTPN.MultiSelect = false;
            this.lstvCTPN.Name = "lstvCTPN";
            this.lstvCTPN.Size = new System.Drawing.Size(692, 304);
            this.lstvCTPN.TabIndex = 0;
            this.lstvCTPN.UseCompatibleStateImageBehavior = false;
            this.lstvCTPN.View = System.Windows.Forms.View.Details;
            this.lstvCTPN.SelectedIndexChanged += new System.EventHandler(this.lstvCTPN_SelectedIndexChanged);
            // 
            // colTenSP
            // 
            this.colTenSP.Text = "Tên sản phẩm";
            // 
            // colSoLuong
            // 
            this.colSoLuong.Text = "Số lượng";
            // 
            // colDonGia
            // 
            this.colDonGia.Text = "Đơn giá";
            // 
            // colThanhTien
            // 
            this.colThanhTien.Text = "Thành tiền";
            // 
            // panel13
            // 
            this.panel13.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel13.Location = new System.Drawing.Point(0, 656);
            this.panel13.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel13.Name = "panel13";
            this.panel13.Size = new System.Drawing.Size(1280, 30);
            this.panel13.TabIndex = 3;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.panel6);
            this.panel5.Controls.Add(this.panel7);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel5.Location = new System.Drawing.Point(0, 0);
            this.panel5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(1280, 352);
            this.panel5.TabIndex = 2;
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.panel12);
            this.panel6.Controls.Add(this.panel10);
            this.panel6.Controls.Add(this.panel9);
            this.panel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel6.Location = new System.Drawing.Point(692, 0);
            this.panel6.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(588, 352);
            this.panel6.TabIndex = 1;
            // 
            // panel12
            // 
            this.panel12.Controls.Add(this.lstvPNChoXacNhan);
            this.panel12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel12.Location = new System.Drawing.Point(0, 41);
            this.panel12.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel12.Name = "panel12";
            this.panel12.Size = new System.Drawing.Size(588, 268);
            this.panel12.TabIndex = 3;
            // 
            // lstvPNChoXacNhan
            // 
            this.lstvPNChoXacNhan.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3});
            this.lstvPNChoXacNhan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstvPNChoXacNhan.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lstvPNChoXacNhan.FullRowSelect = true;
            this.lstvPNChoXacNhan.HideSelection = false;
            this.lstvPNChoXacNhan.Location = new System.Drawing.Point(0, 0);
            this.lstvPNChoXacNhan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lstvPNChoXacNhan.MultiSelect = false;
            this.lstvPNChoXacNhan.Name = "lstvPNChoXacNhan";
            this.lstvPNChoXacNhan.Size = new System.Drawing.Size(588, 268);
            this.lstvPNChoXacNhan.TabIndex = 1;
            this.lstvPNChoXacNhan.UseCompatibleStateImageBehavior = false;
            this.lstvPNChoXacNhan.View = System.Windows.Forms.View.Details;
            this.lstvPNChoXacNhan.SelectedIndexChanged += new System.EventHandler(this.lstvPNChoXacNhan_SelectedIndexChanged);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Mã phiếu nhập";
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Ngày đặt";
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Tổng đặt";
            // 
            // panel10
            // 
            this.panel10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel10.Controls.Add(this.panel22);
            this.panel10.Controls.Add(this.panel20);
            this.panel10.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel10.Location = new System.Drawing.Point(0, 309);
            this.panel10.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(588, 43);
            this.panel10.TabIndex = 2;
            // 
            // panel22
            // 
            this.panel22.Controls.Add(this.btnHuyPN);
            this.panel22.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel22.Location = new System.Drawing.Point(391, 0);
            this.panel22.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel22.Name = "panel22";
            this.panel22.Size = new System.Drawing.Size(195, 41);
            this.panel22.TabIndex = 1;
            // 
            // btnHuyPN
            // 
            this.btnHuyPN.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnHuyPN.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnHuyPN.Location = new System.Drawing.Point(0, 0);
            this.btnHuyPN.Margin = new System.Windows.Forms.Padding(45, 2, 3, 2);
            this.btnHuyPN.Name = "btnHuyPN";
            this.btnHuyPN.Size = new System.Drawing.Size(166, 41);
            this.btnHuyPN.TabIndex = 0;
            this.btnHuyPN.Text = "Hủy phiếu";
            this.btnHuyPN.UseVisualStyleBackColor = true;
            // 
            // panel20
            // 
            this.panel20.Controls.Add(this.btnXacNhan);
            this.panel20.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel20.Location = new System.Drawing.Point(0, 0);
            this.panel20.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel20.Name = "panel20";
            this.panel20.Size = new System.Drawing.Size(391, 41);
            this.panel20.TabIndex = 1;
            // 
            // btnXacNhan
            // 
            this.btnXacNhan.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnXacNhan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnXacNhan.Location = new System.Drawing.Point(225, 0);
            this.btnXacNhan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Size = new System.Drawing.Size(166, 41);
            this.btnXacNhan.TabIndex = 0;
            this.btnXacNhan.Text = "Xác nhận phiếu";
            this.btnXacNhan.UseVisualStyleBackColor = true;
            // 
            // panel9
            // 
            this.panel9.Controls.Add(this.label2);
            this.panel9.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel9.Location = new System.Drawing.Point(0, 0);
            this.panel9.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(588, 41);
            this.panel9.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(11, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(320, 36);
            this.label2.TabIndex = 0;
            this.label2.Text = "Phiếu nhập chờ xác nhận";
            // 
            // panel7
            // 
            this.panel7.Controls.Add(this.panel8);
            this.panel7.Controls.Add(this.panel11);
            this.panel7.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel7.Location = new System.Drawing.Point(0, 0);
            this.panel7.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(692, 352);
            this.panel7.TabIndex = 0;
            // 
            // panel8
            // 
            this.panel8.Controls.Add(this.lstvPNHT);
            this.panel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel8.Location = new System.Drawing.Point(0, 41);
            this.panel8.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(692, 311);
            this.panel8.TabIndex = 2;
            // 
            // lstvPNHT
            // 
            this.lstvPNHT.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMaPN,
            this.colNgayDat,
            this.colTongDat});
            this.lstvPNHT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstvPNHT.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lstvPNHT.FullRowSelect = true;
            this.lstvPNHT.HideSelection = false;
            this.lstvPNHT.Location = new System.Drawing.Point(0, 0);
            this.lstvPNHT.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lstvPNHT.MultiSelect = false;
            this.lstvPNHT.Name = "lstvPNHT";
            this.lstvPNHT.Size = new System.Drawing.Size(692, 311);
            this.lstvPNHT.TabIndex = 0;
            this.lstvPNHT.UseCompatibleStateImageBehavior = false;
            this.lstvPNHT.View = System.Windows.Forms.View.Details;
            this.lstvPNHT.SelectedIndexChanged += new System.EventHandler(this.lstvPNHT_SelectedIndexChanged);
            // 
            // colMaPN
            // 
            this.colMaPN.Text = "Mã phiếu nhập";
            // 
            // colNgayDat
            // 
            this.colNgayDat.Text = "Ngày đặt";
            // 
            // colTongDat
            // 
            this.colTongDat.Text = "Tổng đặt";
            // 
            // panel11
            // 
            this.panel11.Controls.Add(this.label1);
            this.panel11.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel11.Location = new System.Drawing.Point(0, 0);
            this.panel11.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(692, 41);
            this.panel11.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(3, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(338, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Phiếu nhập đã hoàn thành";
            // 
            // panel3
            // 
            this.panel3.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel3.Location = new System.Drawing.Point(1313, 0);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(33, 686);
            this.panel3.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(33, 686);
            this.panel2.TabIndex = 0;
            // 
            // UC_PhieuNhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "UC_PhieuNhap";
            this.Size = new System.Drawing.Size(1346, 686);
            this.Load += new System.EventHandler(this.UC_PhieuNhap_Load);
            this.panel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel14.ResumeLayout(false);
            this.panel15.ResumeLayout(false);
            this.panel15.PerformLayout();
            this.panel21.ResumeLayout(false);
            this.panel23.ResumeLayout(false);
            this.panel26.ResumeLayout(false);
            this.panel26.PerformLayout();
            this.panel25.ResumeLayout(false);
            this.panel24.ResumeLayout(false);
            this.panel17.ResumeLayout(false);
            this.panel19.ResumeLayout(false);
            this.panel19.PerformLayout();
            this.panel18.ResumeLayout(false);
            this.panel18.PerformLayout();
            this.panel16.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.panel12.ResumeLayout(false);
            this.panel10.ResumeLayout(false);
            this.panel22.ResumeLayout(false);
            this.panel20.ResumeLayout(false);
            this.panel9.ResumeLayout(false);
            this.panel9.PerformLayout();
            this.panel7.ResumeLayout(false);
            this.panel8.ResumeLayout(false);
            this.panel11.ResumeLayout(false);
            this.panel11.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel4;
        private Panel panel3;
        private Panel panel5;
        private Panel panel6;
        private Panel panel12;
        private ListView lstvPNChoXacNhan;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private Panel panel10;
        private Button btnXacNhan;
        private Panel panel9;
        private Label label2;
        private Panel panel7;
        private Panel panel8;
        private ListView lstvPNHT;
        private ColumnHeader colMaPN;
        private ColumnHeader colNgayDat;
        private ColumnHeader colTongDat;
        private Panel panel11;
        private Label label1;
        private Panel panel13;
        private Panel panel14;
        private Panel panel15;
        private Label label4;
        private TextBox txtTongDat;
        private Label label5;
        private Label label6;
        private TextBox txtMaPN;
        private Label label3;
        private Panel panel16;
        private ListView lstvCTPN;
        private ColumnHeader colTenSP;
        private ColumnHeader colSoLuong;
        private ColumnHeader colDonGia;
        private Panel panel17;
        private Panel panel19;
        private Panel panel18;
        private Panel panel20;
        private Panel panel22;
        private Button btnHuyPN;
        private ComboBox cboTenSP;
        private Label label7;
        private TextBox txtDonGia;
        private TextBox txtMaSP;
        private Label label9;
        private Label label8;
        private TextBox txtSoLuong;
        private Label label10;
        private Button btnTaoPN;
        private Button btnNhapLai;
        private Button btnLuuPN;
        private Panel panel23;
        private Panel panel24;
        private Panel panel26;
        private Panel panel25;
        private Button btnXoaSP;
        private Button btnThemSP;
        private Panel panel21;
        private DateTimePicker dtpNgayDat;
        private ComboBox cboNCC;
        private ColumnHeader colThanhTien;
    }
}
