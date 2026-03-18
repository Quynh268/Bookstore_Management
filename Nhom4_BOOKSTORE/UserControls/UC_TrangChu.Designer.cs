using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml.Linq;

namespace Nhom4_BOOKSTORE.UserControls
{
    partial class UC_TrangChu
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title2 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title3 = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lbl_hienDoanhThu = new System.Windows.Forms.Label();
            this.lbl_doanhThu = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lbl_hienSPDaBan = new System.Windows.Forms.Label();
            this.lbl_spDaBan = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lbl_hienTongKH = new System.Windows.Forms.Label();
            this.lbl_tongKH = new System.Windows.Forms.Label();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.chart_topSP = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chart_dtTheoTL = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chart_doanhThu = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel7 = new System.Windows.Forms.Panel();
            this.cb_nam = new System.Windows.Forms.ComboBox();
            this.lbl_nam = new System.Windows.Forms.Label();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart_topSP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart_dtTheoTL)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart_doanhThu)).BeginInit();
            this.panel7.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.NavajoWhite;
            this.panel2.Controls.Add(this.lbl_hienDoanhThu);
            this.panel2.Controls.Add(this.lbl_doanhThu);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 206);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(186, 197);
            this.panel2.TabIndex = 0;
            // 
            // lbl_hienDoanhThu
            // 
            this.lbl_hienDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_hienDoanhThu.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_hienDoanhThu.ForeColor = System.Drawing.Color.Sienna;
            this.lbl_hienDoanhThu.Location = new System.Drawing.Point(0, 58);
            this.lbl_hienDoanhThu.Name = "lbl_hienDoanhThu";
            this.lbl_hienDoanhThu.Size = new System.Drawing.Size(186, 139);
            this.lbl_hienDoanhThu.TabIndex = 2;
            this.lbl_hienDoanhThu.Text = "0";
            this.lbl_hienDoanhThu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_doanhThu
            // 
            this.lbl_doanhThu.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_doanhThu.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_doanhThu.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lbl_doanhThu.Location = new System.Drawing.Point(0, 0);
            this.lbl_doanhThu.Name = "lbl_doanhThu";
            this.lbl_doanhThu.Size = new System.Drawing.Size(186, 58);
            this.lbl_doanhThu.TabIndex = 1;
            this.lbl_doanhThu.Text = "Tổng Doanh Thu Hôm Nay";
            this.lbl_doanhThu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.MediumTurquoise;
            this.panel3.Controls.Add(this.lbl_hienSPDaBan);
            this.panel3.Controls.Add(this.lbl_spDaBan);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(3, 409);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(186, 199);
            this.panel3.TabIndex = 1;
            // 
            // lbl_hienSPDaBan
            // 
            this.lbl_hienSPDaBan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_hienSPDaBan.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_hienSPDaBan.ForeColor = System.Drawing.Color.Sienna;
            this.lbl_hienSPDaBan.Location = new System.Drawing.Point(0, 58);
            this.lbl_hienSPDaBan.Name = "lbl_hienSPDaBan";
            this.lbl_hienSPDaBan.Size = new System.Drawing.Size(186, 141);
            this.lbl_hienSPDaBan.TabIndex = 3;
            this.lbl_hienSPDaBan.Text = "0";
            this.lbl_hienSPDaBan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_spDaBan
            // 
            this.lbl_spDaBan.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_spDaBan.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_spDaBan.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lbl_spDaBan.Location = new System.Drawing.Point(0, 0);
            this.lbl_spDaBan.Name = "lbl_spDaBan";
            this.lbl_spDaBan.Size = new System.Drawing.Size(186, 58);
            this.lbl_spDaBan.TabIndex = 2;
            this.lbl_spDaBan.Text = "Sản Phẩm Đã Bán Hôm Nay";
            this.lbl_spDaBan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.LightGreen;
            this.panel4.Controls.Add(this.lbl_hienTongKH);
            this.panel4.Controls.Add(this.lbl_tongKH);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(3, 3);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(186, 197);
            this.panel4.TabIndex = 2;
            // 
            // lbl_hienTongKH
            // 
            this.lbl_hienTongKH.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_hienTongKH.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_hienTongKH.ForeColor = System.Drawing.Color.Sienna;
            this.lbl_hienTongKH.Location = new System.Drawing.Point(0, 68);
            this.lbl_hienTongKH.Name = "lbl_hienTongKH";
            this.lbl_hienTongKH.Size = new System.Drawing.Size(186, 129);
            this.lbl_hienTongKH.TabIndex = 1;
            this.lbl_hienTongKH.Text = "0";
            this.lbl_hienTongKH.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_tongKH
            // 
            this.lbl_tongKH.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_tongKH.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tongKH.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lbl_tongKH.Location = new System.Drawing.Point(0, 0);
            this.lbl_tongKH.Name = "lbl_tongKH";
            this.lbl_tongKH.Size = new System.Drawing.Size(186, 68);
            this.lbl_tongKH.TabIndex = 0;
            this.lbl_tongKH.Text = "Tổng Khách Hàng Hôm Nay";
            this.lbl_tongKH.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 80F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel1, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel2, 1, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(988, 617);
            this.tableLayoutPanel3.TabIndex = 11;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.chart_topSP, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.chart_dtTheoTL, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.chart_doanhThu, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.panel7, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(784, 611);
            this.tableLayoutPanel1.TabIndex = 10;
            // 
            // chart_topSP
            // 
            this.chart_topSP.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            chartArea1.AxisX.TitleFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisX2.TitleFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisY.TitleFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisY2.TitleFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.Name = "ChartArea1";
            this.chart_topSP.ChartAreas.Add(chartArea1);
            this.chart_topSP.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            legend1.IsTextAutoFit = false;
            legend1.Name = "Legend1";
            this.chart_topSP.Legends.Add(legend1);
            this.chart_topSP.Location = new System.Drawing.Point(3, 3);
            this.chart_topSP.Name = "chart_topSP";
            this.chart_topSP.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
            this.chart_topSP.RightToLeft = System.Windows.Forms.RightToLeft.No;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar;
            series1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            series1.IsXValueIndexed = true;
            series1.Legend = "Legend1";
            series1.LegendText = "Số Lượng Sản Phẩm";
            series1.Name = "topSLSP";
            series1.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Double;
            this.chart_topSP.Series.Add(series1);
            this.chart_topSP.Size = new System.Drawing.Size(386, 299);
            this.chart_topSP.TabIndex = 0;
            this.chart_topSP.Text = "chart1";
            title1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            title1.ForeColor = System.Drawing.Color.Orange;
            title1.Name = "Title1";
            title1.Text = "TOP 5 SẢN PHẨM BÁN CHẠY NHẤT";
            this.chart_topSP.Titles.Add(title1);
            // 
            // chart_dtTheoTL
            // 
            chartArea2.Name = "ChartArea1";
            this.chart_dtTheoTL.ChartAreas.Add(chartArea2);
            this.chart_dtTheoTL.Dock = System.Windows.Forms.DockStyle.Fill;
            legend2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            legend2.IsTextAutoFit = false;
            legend2.Name = "Legend1";
            this.chart_dtTheoTL.Legends.Add(legend2);
            this.chart_dtTheoTL.Location = new System.Drawing.Point(395, 3);
            this.chart_dtTheoTL.Name = "chart_dtTheoTL";
            this.chart_dtTheoTL.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.EarthTones;
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            series2.Label = "#PERCENT";
            series2.Legend = "Legend1";
            series2.LegendText = "#AXISLABEL";
            series2.Name = "dt_theoLoai";
            this.chart_dtTheoTL.Series.Add(series2);
            this.chart_dtTheoTL.Size = new System.Drawing.Size(386, 299);
            this.chart_dtTheoTL.TabIndex = 1;
            this.chart_dtTheoTL.Text = "chart2";
            title2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            title2.ForeColor = System.Drawing.Color.Orange;
            title2.Name = "Title1";
            title2.Text = "TỈ LỆ DOANH THU CỦA CÁC LOẠI SẢN PHẨM";
            this.chart_dtTheoTL.Titles.Add(title2);
            // 
            // chart_doanhThu
            // 
            this.chart_doanhThu.BackColor = System.Drawing.Color.Snow;
            chartArea3.Name = "ChartArea1";
            this.chart_doanhThu.ChartAreas.Add(chartArea3);
            this.tableLayoutPanel1.SetColumnSpan(this.chart_doanhThu, 2);
            this.chart_doanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            legend3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            legend3.IsTextAutoFit = false;
            legend3.Name = "Legend1";
            this.chart_doanhThu.Legends.Add(legend3);
            this.chart_doanhThu.Location = new System.Drawing.Point(3, 338);
            this.chart_doanhThu.Name = "chart_doanhThu";
            this.chart_doanhThu.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.SemiTransparent;
            series3.ChartArea = "ChartArea1";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            series3.Legend = "Legend1";
            series3.LegendText = "Doanh Thu";
            series3.Name = "dt_theoTime";
            this.chart_doanhThu.Series.Add(series3);
            this.chart_doanhThu.Size = new System.Drawing.Size(778, 270);
            this.chart_doanhThu.TabIndex = 1;
            this.chart_doanhThu.Text = "Doanh Thu Trong Năm";
            title3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            title3.ForeColor = System.Drawing.Color.Orange;
            title3.Name = "Title1";
            title3.Text = "Doanh Thu Năm";
            this.chart_doanhThu.Titles.Add(title3);
            // 
            // panel7
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.panel7, 2);
            this.panel7.Controls.Add(this.cb_nam);
            this.panel7.Controls.Add(this.lbl_nam);
            this.panel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel7.Location = new System.Drawing.Point(3, 308);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(778, 24);
            this.panel7.TabIndex = 2;
            // 
            // cb_nam
            // 
            this.cb_nam.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.cb_nam.BackColor = System.Drawing.Color.PeachPuff;
            this.cb_nam.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cb_nam.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_nam.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.cb_nam.FormattingEnabled = true;
            this.cb_nam.Location = new System.Drawing.Point(587, 0);
            this.cb_nam.Name = "cb_nam";
            this.cb_nam.Size = new System.Drawing.Size(188, 26);
            this.cb_nam.TabIndex = 1;
            this.cb_nam.SelectedIndexChanged += new System.EventHandler(this.cb_nam_SelectedIndexChanged);
            // 
            // lbl_nam
            // 
            this.lbl_nam.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lbl_nam.AutoSize = true;
            this.lbl_nam.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_nam.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lbl_nam.Location = new System.Drawing.Point(451, 3);
            this.lbl_nam.Name = "lbl_nam";
            this.lbl_nam.Size = new System.Drawing.Size(130, 18);
            this.lbl_nam.TabIndex = 0;
            this.lbl_nam.Text = "Doanh Thu Năm";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.panel4, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.panel3, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.panel2, 0, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(793, 3);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(192, 611);
            this.tableLayoutPanel2.TabIndex = 9;
            this.tableLayoutPanel2.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel2_Paint);
            // 
            // UC_TrangChu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PeachPuff;
            this.Controls.Add(this.tableLayoutPanel3);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "UC_TrangChu";
            this.Size = new System.Drawing.Size(988, 617);
            this.Load += new System.EventHandler(this.UC_TrangChu_Load);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart_topSP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart_dtTheoTL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart_doanhThu)).EndInit();
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Panel panel3;
        private Panel panel2;
        private Panel panel4;
        private Label lbl_doanhThu;
        private Label lbl_hienTongKH;
        private Label lbl_tongKH;
        private Label lbl_hienDoanhThu;
        private Label lbl_hienSPDaBan;
        private Label lbl_spDaBan;
        private TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_topSP;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_dtTheoTL;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_doanhThu;
        private Panel panel7;
        private TableLayoutPanel tableLayoutPanel2;
        private TableLayoutPanel tableLayoutPanel3;
        private Label lbl_nam;
        private ComboBox cb_nam;
    }
}
