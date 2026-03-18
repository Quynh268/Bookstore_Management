namespace Nhom4_BOOKSTORE.UserControls
{
    partial class UC_ThongKe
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.lbl_denNgay = new System.Windows.Forms.Label();
            this.lbl_tuNgay = new System.Windows.Forms.Label();
            this.mtxt_tuNgay = new System.Windows.Forms.MaskedTextBox();
            this.mtxt_denNgay = new System.Windows.Forms.MaskedTextBox();
            this.btn_inBaoCao = new System.Windows.Forms.Button();
            this.crystalReports_BaoCao = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_phieuNhap = new System.Windows.Forms.Button();
            this.btn_hoaDon = new System.Windows.Forms.Button();
            this.btn_tonKho = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_titleTK = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Transparent;
            this.panel2.Controls.Add(this.lbl_titleTK);
            this.panel2.Controls.Add(this.lbl_denNgay);
            this.panel2.Controls.Add(this.lbl_tuNgay);
            this.panel2.Controls.Add(this.mtxt_tuNgay);
            this.panel2.Controls.Add(this.mtxt_denNgay);
            this.panel2.Controls.Add(this.btn_inBaoCao);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 42);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(924, 33);
            this.panel2.TabIndex = 4;
            this.panel2.Visible = false;
            // 
            // lbl_denNgay
            // 
            this.lbl_denNgay.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lbl_denNgay.AutoSize = true;
            this.lbl_denNgay.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_denNgay.Location = new System.Drawing.Point(562, 9);
            this.lbl_denNgay.Name = "lbl_denNgay";
            this.lbl_denNgay.Size = new System.Drawing.Size(67, 16);
            this.lbl_denNgay.TabIndex = 4;
            this.lbl_denNgay.Text = "Đến Ngày";
            // 
            // lbl_tuNgay
            // 
            this.lbl_tuNgay.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lbl_tuNgay.AutoSize = true;
            this.lbl_tuNgay.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tuNgay.Location = new System.Drawing.Point(365, 9);
            this.lbl_tuNgay.Name = "lbl_tuNgay";
            this.lbl_tuNgay.Size = new System.Drawing.Size(59, 16);
            this.lbl_tuNgay.TabIndex = 3;
            this.lbl_tuNgay.Text = "Từ Ngày";
            // 
            // mtxt_tuNgay
            // 
            this.mtxt_tuNgay.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.mtxt_tuNgay.Location = new System.Drawing.Point(430, 7);
            this.mtxt_tuNgay.Name = "mtxt_tuNgay";
            this.mtxt_tuNgay.Size = new System.Drawing.Size(105, 20);
            this.mtxt_tuNgay.TabIndex = 1;
            // 
            // mtxt_denNgay
            // 
            this.mtxt_denNgay.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.mtxt_denNgay.Location = new System.Drawing.Point(635, 7);
            this.mtxt_denNgay.Name = "mtxt_denNgay";
            this.mtxt_denNgay.Size = new System.Drawing.Size(105, 20);
            this.mtxt_denNgay.TabIndex = 2;
            this.mtxt_denNgay.ValidatingType = typeof(System.DateTime);
            // 
            // btn_inBaoCao
            // 
            this.btn_inBaoCao.BackColor = System.Drawing.Color.Gainsboro;
            this.btn_inBaoCao.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_inBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_inBaoCao.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_inBaoCao.Location = new System.Drawing.Point(757, 0);
            this.btn_inBaoCao.Name = "btn_inBaoCao";
            this.btn_inBaoCao.Size = new System.Drawing.Size(167, 33);
            this.btn_inBaoCao.TabIndex = 99;
            this.btn_inBaoCao.Text = "In Báo Cáo";
            this.btn_inBaoCao.UseVisualStyleBackColor = false;
            this.btn_inBaoCao.Click += new System.EventHandler(this.btn_inBaoCao_Click);
            // 
            // crystalReports_BaoCao
            // 
            this.crystalReports_BaoCao.ActiveViewIndex = -1;
            this.crystalReports_BaoCao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReports_BaoCao.Cursor = System.Windows.Forms.Cursors.Default;
            this.crystalReports_BaoCao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crystalReports_BaoCao.Location = new System.Drawing.Point(3, 81);
            this.crystalReports_BaoCao.Name = "crystalReports_BaoCao";
            this.crystalReports_BaoCao.Size = new System.Drawing.Size(924, 484);
            this.crystalReports_BaoCao.TabIndex = 3;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_phieuNhap);
            this.panel1.Controls.Add(this.btn_hoaDon);
            this.panel1.Controls.Add(this.btn_tonKho);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(924, 33);
            this.panel1.TabIndex = 2;
            // 
            // btn_phieuNhap
            // 
            this.btn_phieuNhap.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_phieuNhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_phieuNhap.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_phieuNhap.Location = new System.Drawing.Point(378, 0);
            this.btn_phieuNhap.Name = "btn_phieuNhap";
            this.btn_phieuNhap.Size = new System.Drawing.Size(189, 33);
            this.btn_phieuNhap.TabIndex = 99;
            this.btn_phieuNhap.Text = "PHIẾU NHẬP";
            this.btn_phieuNhap.UseVisualStyleBackColor = true;
            this.btn_phieuNhap.Click += new System.EventHandler(this.btn_phieuNhap_Click);
            // 
            // btn_hoaDon
            // 
            this.btn_hoaDon.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_hoaDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_hoaDon.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_hoaDon.Location = new System.Drawing.Point(190, 0);
            this.btn_hoaDon.Name = "btn_hoaDon";
            this.btn_hoaDon.Size = new System.Drawing.Size(188, 33);
            this.btn_hoaDon.TabIndex = 99;
            this.btn_hoaDon.Text = "HÓA ĐƠN";
            this.btn_hoaDon.UseVisualStyleBackColor = true;
            this.btn_hoaDon.Click += new System.EventHandler(this.btn_hoaDon_Click);
            // 
            // btn_tonKho
            // 
            this.btn_tonKho.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_tonKho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_tonKho.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_tonKho.Location = new System.Drawing.Point(0, 0);
            this.btn_tonKho.Name = "btn_tonKho";
            this.btn_tonKho.Size = new System.Drawing.Size(190, 33);
            this.btn_tonKho.TabIndex = 99;
            this.btn_tonKho.Text = "KHO HÀNG";
            this.btn_tonKho.UseVisualStyleBackColor = true;
            this.btn_tonKho.Click += new System.EventHandler(this.button1_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.crystalReports_BaoCao, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 86F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(930, 568);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // lbl_titleTK
            // 
            this.lbl_titleTK.Dock = System.Windows.Forms.DockStyle.Left;
            this.lbl_titleTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_titleTK.Location = new System.Drawing.Point(0, 0);
            this.lbl_titleTK.Name = "lbl_titleTK";
            this.lbl_titleTK.Size = new System.Drawing.Size(254, 33);
            this.lbl_titleTK.TabIndex = 100;
            this.lbl_titleTK.Text = "label1";
            this.lbl_titleTK.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // UC_ThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PeachPuff;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "UC_ThongKe";
            this.Size = new System.Drawing.Size(930, 568);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lbl_denNgay;
        private System.Windows.Forms.Label lbl_tuNgay;
        private System.Windows.Forms.MaskedTextBox mtxt_tuNgay;
        private System.Windows.Forms.MaskedTextBox mtxt_denNgay;
        private System.Windows.Forms.Button btn_inBaoCao;
        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReports_BaoCao;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_phieuNhap;
        private System.Windows.Forms.Button btn_hoaDon;
        private System.Windows.Forms.Button btn_tonKho;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lbl_titleTK;
    }
}
