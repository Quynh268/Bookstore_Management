using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Nhom4_BOOKSTORE.UserControls
{
    partial class UC_HoaDon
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
            panel4 = new Panel();
            panel13 = new Panel();
            textBox2 = new TextBox();
            label4 = new Label();
            textBox3 = new TextBox();
            label5 = new Label();
            textBox4 = new TextBox();
            label6 = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            panel11 = new Panel();
            listView3 = new ListView();
            colMaSP = new ColumnHeader();
            colTenSP = new ColumnHeader();
            colSoLuong = new ColumnHeader();
            colDonGia = new ColumnHeader();
            panel2 = new Panel();
            panel1 = new Panel();
            panel5 = new Panel();
            panel7 = new Panel();
            label1 = new Label();
            panel8 = new Panel();
            listView1 = new ListView();
            colMaPN = new ColumnHeader();
            colNgayDat = new ColumnHeader();
            colTongDat = new ColumnHeader();
            panel6 = new Panel();
            panel9 = new Panel();
            label2 = new Label();
            panel10 = new Panel();
            button1 = new Button();
            button2 = new Button();
            panel12 = new Panel();
            listView2 = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            panel3 = new Panel();
            panel4.SuspendLayout();
            panel13.SuspendLayout();
            panel11.SuspendLayout();
            panel1.SuspendLayout();
            panel5.SuspendLayout();
            panel7.SuspendLayout();
            panel8.SuspendLayout();
            panel6.SuspendLayout();
            panel9.SuspendLayout();
            panel10.SuspendLayout();
            panel12.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel4
            // 
            panel4.Controls.Add(panel13);
            panel4.Controls.Add(panel11);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(0, 387);
            panel4.Name = "panel4";
            panel4.Size = new Size(1419, 264);
            panel4.TabIndex = 2;
            // 
            // panel13
            // 
            panel13.Controls.Add(textBox2);
            panel13.Controls.Add(label4);
            panel13.Controls.Add(textBox3);
            panel13.Controls.Add(label5);
            panel13.Controls.Add(textBox4);
            panel13.Controls.Add(label6);
            panel13.Controls.Add(textBox1);
            panel13.Controls.Add(label3);
            panel13.Dock = DockStyle.Fill;
            panel13.Location = new Point(769, 0);
            panel13.Name = "panel13";
            panel13.Size = new Size(650, 264);
            panel13.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(471, 26);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(150, 31);
            textBox2.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(357, 31);
            label4.Name = "label4";
            label4.Size = new Size(89, 25);
            label4.TabIndex = 0;
            label4.Text = "Ngày đặt:";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(471, 92);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(150, 31);
            textBox3.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(357, 95);
            label5.Name = "label5";
            label5.Size = new Size(88, 25);
            label5.TabIndex = 0;
            label5.Text = "Tổng đặt:";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(165, 95);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(150, 31);
            textBox4.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(24, 99);
            label6.Name = "label6";
            label6.Size = new Size(125, 25);
            label6.TabIndex = 0;
            label6.Text = "Nhà cung cấp:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(165, 28);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 31);
            textBox1.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(24, 32);
            label3.Name = "label3";
            label3.Size = new Size(135, 25);
            label3.TabIndex = 0;
            label3.Text = "Mã phiếu nhập:";
            // 
            // panel11
            // 
            panel11.Controls.Add(listView3);
            panel11.Dock = DockStyle.Left;
            panel11.Location = new Point(0, 0);
            panel11.Name = "panel11";
            panel11.Size = new Size(769, 264);
            panel11.TabIndex = 0;
            // 
            // listView3
            // 
            listView3.Columns.AddRange(new ColumnHeader[] { colMaSP, colTenSP, colSoLuong, colDonGia });
            listView3.Dock = DockStyle.Fill;
            listView3.FullRowSelect = true;
            listView3.GridLines = true;
            listView3.Location = new Point(0, 0);
            listView3.MultiSelect = false;
            listView3.Name = "listView3";
            listView3.Size = new Size(769, 264);
            listView3.TabIndex = 0;
            listView3.UseCompatibleStateImageBehavior = false;
            listView3.View = View.Details;
            // 
            // colMaSP
            // 
            colMaSP.DisplayIndex = 1;
            colMaSP.Text = "Mã sản phẩm";
            // 
            // colTenSP
            // 
            colTenSP.DisplayIndex = 0;
            colTenSP.Text = "Tên sản phẩm";
            // 
            // colSoLuong
            // 
            colSoLuong.Text = "Số lượng";
            // 
            // colDonGia
            // 
            colDonGia.Text = "Đơn giá";
            // 
            // panel2
            // 
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 651);
            panel2.Name = "panel2";
            panel2.Size = new Size(1419, 89);
            panel2.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1419, 740);
            panel1.TabIndex = 1;
            // 
            // panel5
            // 
            panel5.Controls.Add(panel8);
            panel5.Controls.Add(panel7);
            panel5.Dock = DockStyle.Left;
            panel5.Location = new Point(0, 0);
            panel5.Name = "panel5";
            panel5.Size = new Size(769, 387);
            panel5.TabIndex = 0;
            // 
            // panel7
            // 
            panel7.Controls.Add(label1);
            panel7.Dock = DockStyle.Top;
            panel7.Location = new Point(0, 0);
            panel7.Name = "panel7";
            panel7.Size = new Size(769, 51);
            panel7.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            label1.Location = new Point(3, 7);
            label1.Name = "label1";
            label1.Size = new Size(338, 36);
            label1.TabIndex = 0;
            label1.Text = "Phiếu nhập đã hoàn thành";
            // 
            // panel8
            // 
            panel8.Controls.Add(listView1);
            panel8.Dock = DockStyle.Fill;
            panel8.Location = new Point(0, 51);
            panel8.Name = "panel8";
            panel8.Size = new Size(769, 336);
            panel8.TabIndex = 2;
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { colMaPN, colNgayDat, colTongDat });
            listView1.Dock = DockStyle.Fill;
            listView1.Location = new Point(0, 0);
            listView1.Name = "listView1";
            listView1.Size = new Size(769, 336);
            listView1.TabIndex = 0;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // colMaPN
            // 
            colMaPN.Text = "Mã phiếu nhập";
            // 
            // colNgayDat
            // 
            colNgayDat.Text = "Ngày đặt";
            // 
            // colTongDat
            // 
            colTongDat.Text = "Tổng đặt";
            // 
            // panel6
            // 
            panel6.Controls.Add(panel12);
            panel6.Controls.Add(panel10);
            panel6.Controls.Add(panel9);
            panel6.Dock = DockStyle.Fill;
            panel6.Location = new Point(769, 0);
            panel6.Name = "panel6";
            panel6.Size = new Size(650, 387);
            panel6.TabIndex = 1;
            // 
            // panel9
            // 
            panel9.Controls.Add(label2);
            panel9.Dock = DockStyle.Top;
            panel9.Location = new Point(0, 0);
            panel9.Name = "panel9";
            panel9.Size = new Size(650, 51);
            panel9.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            label2.Location = new Point(12, 7);
            label2.Name = "label2";
            label2.Size = new Size(320, 36);
            label2.TabIndex = 0;
            label2.Text = "Phiếu nhập chờ xác nhận";
            // 
            // panel10
            // 
            panel10.Controls.Add(button2);
            panel10.Controls.Add(button1);
            panel10.Dock = DockStyle.Bottom;
            panel10.Location = new Point(0, 340);
            panel10.Name = "panel10";
            panel10.Size = new Size(650, 47);
            panel10.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(125, 3);
            button1.Name = "button1";
            button1.Size = new Size(156, 41);
            button1.TabIndex = 0;
            button1.Text = "Xác nhận";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(353, 3);
            button2.Name = "button2";
            button2.Size = new Size(156, 41);
            button2.TabIndex = 0;
            button2.Text = "Hủy phiếu";
            button2.UseVisualStyleBackColor = true;
            // 
            // panel12
            // 
            panel12.Controls.Add(listView2);
            panel12.Dock = DockStyle.Fill;
            panel12.Location = new Point(0, 51);
            panel12.Name = "panel12";
            panel12.Size = new Size(650, 289);
            panel12.TabIndex = 3;
            // 
            // listView2
            // 
            listView2.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3 });
            listView2.Dock = DockStyle.Fill;
            listView2.Location = new Point(0, 0);
            listView2.Name = "listView2";
            listView2.Size = new Size(650, 289);
            listView2.TabIndex = 1;
            listView2.UseCompatibleStateImageBehavior = false;
            listView2.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Mã phiếu nhập";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Ngày đặt";
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Tổng đặt";
            // 
            // panel3
            // 
            panel3.Controls.Add(panel6);
            panel3.Controls.Add(panel5);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(1419, 387);
            panel3.TabIndex = 1;
            // 
            // UC_HoaDon
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "UC_HoaDon";
            Size = new Size(1419, 740);
            panel4.ResumeLayout(false);
            panel13.ResumeLayout(false);
            panel13.PerformLayout();
            panel11.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel8.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            panel10.ResumeLayout(false);
            panel12.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel panel4;
        private Panel panel13;
        private TextBox textBox2;
        private Label label4;
        private TextBox textBox3;
        private Label label5;
        private TextBox textBox4;
        private Label label6;
        private TextBox textBox1;
        private Label label3;
        private Panel panel11;
        private ListView listView3;
        private ColumnHeader colMaSP;
        private ColumnHeader colTenSP;
        private ColumnHeader colSoLuong;
        private ColumnHeader colDonGia;
        private Panel panel2;
        private Panel panel1;
        private Panel panel3;
        private Panel panel6;
        private Panel panel12;
        private ListView listView2;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private Panel panel10;
        private Button button2;
        private Button button1;
        private Panel panel9;
        private Label label2;
        private Panel panel5;
        private Panel panel8;
        private ListView listView1;
        private ColumnHeader colMaPN;
        private ColumnHeader colNgayDat;
        private ColumnHeader colTongDat;
        private Panel panel7;
        private Label label1;
    }
}
