namespace PhuongTrinhBac2.UI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblA = new Label();
            lblB = new Label();
            lblC = new Label();
            lblKetQua = new Label();
            txtA = new TextBox();
            txtB = new TextBox();
            txtC = new TextBox();
            btnGiai = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblA
            // 
            lblA.AutoSize = true;
            lblA.Dock = DockStyle.Fill;
            lblA.Font = new Font("Segoe UI", 12F);
            lblA.Location = new Point(168, 35);
            lblA.Margin = new Padding(4, 0, 4, 0);
            lblA.Name = "lblA";
            lblA.Size = new Size(485, 70);
            lblA.TabIndex = 0;
            lblA.Text = "Nhập a:";
            lblA.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblB
            // 
            lblB.AutoSize = true;
            lblB.Dock = DockStyle.Fill;
            lblB.Font = new Font("Segoe UI", 12F);
            lblB.Location = new Point(168, 175);
            lblB.Margin = new Padding(4, 0, 4, 0);
            lblB.Name = "lblB";
            lblB.Size = new Size(485, 70);
            lblB.TabIndex = 1;
            lblB.Text = "Nhập b:";
            lblB.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblC
            // 
            lblC.AutoSize = true;
            lblC.Dock = DockStyle.Fill;
            lblC.Font = new Font("Segoe UI", 12F);
            lblC.Location = new Point(168, 315);
            lblC.Margin = new Padding(4, 0, 4, 0);
            lblC.Name = "lblC";
            lblC.Size = new Size(485, 70);
            lblC.TabIndex = 2;
            lblC.Text = "Nhập c:";
            lblC.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Dock = DockStyle.Fill;
            lblKetQua.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblKetQua.Location = new Point(168, 525);
            lblKetQua.Margin = new Padding(4, 0, 4, 0);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(485, 140);
            lblKetQua.TabIndex = 7;
            lblKetQua.Text = "Kết quả:";
            // 
            // txtA
            // 
            txtA.Dock = DockStyle.Fill;
            txtA.Font = new Font("Segoe UI", 12F);
            txtA.Location = new Point(168, 110);
            txtA.Margin = new Padding(4, 5, 4, 5);
            txtA.Name = "txtA";
            txtA.Size = new Size(485, 39);
            txtA.TabIndex = 3;
            // 
            // txtB
            // 
            txtB.Dock = DockStyle.Fill;
            txtB.Font = new Font("Segoe UI", 12F);
            txtB.Location = new Point(168, 250);
            txtB.Margin = new Padding(4, 5, 4, 5);
            txtB.Name = "txtB";
            txtB.Size = new Size(485, 39);
            txtB.TabIndex = 4;
            // 
            // txtC
            // 
            txtC.Dock = DockStyle.Fill;
            txtC.Font = new Font("Segoe UI", 12F);
            txtC.Location = new Point(168, 390);
            txtC.Margin = new Padding(4, 5, 4, 5);
            txtC.Name = "txtC";
            txtC.Size = new Size(485, 39);
            txtC.TabIndex = 5;
            // 
            // btnGiai
            // 
            btnGiai.Dock = DockStyle.Fill;
            btnGiai.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnGiai.Location = new Point(168, 460);
            btnGiai.Margin = new Padding(4, 5, 4, 5);
            btnGiai.Name = "btnGiai";
            btnGiai.Size = new Size(485, 60);
            btnGiai.TabIndex = 6;
            btnGiai.Text = "Giải Phương Trình";
            btnGiai.UseVisualStyleBackColor = true;
            btnGiai.Click += btnGiai_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Controls.Add(lblA, 1, 1);
            tableLayoutPanel1.Controls.Add(txtA, 1, 2);
            tableLayoutPanel1.Controls.Add(lblB, 1, 3);
            tableLayoutPanel1.Controls.Add(txtB, 1, 4);
            tableLayoutPanel1.Controls.Add(lblC, 1, 5);
            tableLayoutPanel1.Controls.Add(txtC, 1, 6);
            tableLayoutPanel1.Controls.Add(btnGiai, 1, 7);
            tableLayoutPanel1.Controls.Add(lblKetQua, 1, 8);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(4, 5, 4, 5);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 10;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5F));
            tableLayoutPanel1.Size = new Size(823, 702);
            tableLayoutPanel1.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(823, 702);
            Controls.Add(tableLayoutPanel1);
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(562, 496);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chương trình Giải phương trình bậc 2";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.Label lblC;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.TextBox txtC;
        private System.Windows.Forms.Button btnGiai;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}