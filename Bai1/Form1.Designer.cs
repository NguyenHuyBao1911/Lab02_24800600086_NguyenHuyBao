namespace Bai1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            txtSoThu1 = new TextBox();
            label2 = new Label();
            txtSoThu2 = new TextBox();
            btnCong = new Button();
            btnTru = new Button();
            btnNhan = new Button();
            btnChia = new Button();
            btnXoaLichSu = new Button();
            label3 = new Label();
            label5 = new Label();
            lstLichSu = new ListBox();
            lblKetQua = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(66, 28);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 0;
            label1.Text = "Số thứ 1:";
            // 
            // txtSoThu1
            // 
            txtSoThu1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSoThu1.Location = new Point(137, 24);
            txtSoThu1.Margin = new Padding(3, 4, 3, 4);
            txtSoThu1.Name = "txtSoThu1";
            txtSoThu1.Size = new Size(343, 27);
            txtSoThu1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(66, 81);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 2;
            label2.Text = "Số thứ 2:";
            // 
            // txtSoThu2
            // 
            txtSoThu2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSoThu2.Location = new Point(137, 77);
            txtSoThu2.Margin = new Padding(3, 4, 3, 4);
            txtSoThu2.Name = "txtSoThu2";
            txtSoThu2.Size = new Size(343, 27);
            txtSoThu2.TabIndex = 3;
            // 
            // btnCong
            // 
            btnCong.Location = new Point(66, 141);
            btnCong.Margin = new Padding(3, 4, 3, 4);
            btnCong.Name = "btnCong";
            btnCong.Size = new Size(86, 49);
            btnCong.TabIndex = 4;
            btnCong.Text = "+";
            btnCong.UseVisualStyleBackColor = true;
            btnCong.Click += btnPhepTinh_Click;
            // 
            // btnTru
            // 
            btnTru.Location = new Point(176, 141);
            btnTru.Margin = new Padding(3, 4, 3, 4);
            btnTru.Name = "btnTru";
            btnTru.Size = new Size(86, 49);
            btnTru.TabIndex = 5;
            btnTru.Text = "-";
            btnTru.UseVisualStyleBackColor = true;
            btnTru.Click += btnPhepTinh_Click;
            // 
            // btnNhan
            // 
            btnNhan.Location = new Point(288, 141);
            btnNhan.Margin = new Padding(3, 4, 3, 4);
            btnNhan.Name = "btnNhan";
            btnNhan.Size = new Size(86, 49);
            btnNhan.TabIndex = 6;
            btnNhan.Text = "x";
            btnNhan.UseVisualStyleBackColor = true;
            btnNhan.Click += btnPhepTinh_Click;
            // 
            // btnChia
            // 
            btnChia.Location = new Point(395, 141);
            btnChia.Margin = new Padding(3, 4, 3, 4);
            btnChia.Name = "btnChia";
            btnChia.Size = new Size(86, 49);
            btnChia.TabIndex = 7;
            btnChia.Text = "÷";
            btnChia.UseVisualStyleBackColor = true;
            btnChia.Click += btnPhepTinh_Click;
            // 
            // btnXoaLichSu
            // 
            btnXoaLichSu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXoaLichSu.Location = new Point(350, 220);
            btnXoaLichSu.Margin = new Padding(3, 4, 3, 4);
            btnXoaLichSu.Name = "btnXoaLichSu";
            btnXoaLichSu.Size = new Size(131, 33);
            btnXoaLichSu.TabIndex = 8;
            btnXoaLichSu.Text = "Xóa lịch sử";
            btnXoaLichSu.UseVisualStyleBackColor = true;
            btnXoaLichSu.Click += btnXoaLichSu_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(66, 225);
            label3.Name = "label3";
            label3.Size = new Size(63, 20);
            label3.TabIndex = 9;
            label3.Text = "Kết quả:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(66, 275);
            label5.Name = "label5";
            label5.Size = new Size(120, 20);
            label5.TabIndex = 11;
            label5.Text = "Lịch sử tính toán:";
            // 
            // lstLichSu
            // 
            lstLichSu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lstLichSu.FormattingEnabled = true;
            lstLichSu.Location = new Point(66, 307);
            lstLichSu.Margin = new Padding(3, 4, 3, 4);
            lstLichSu.Name = "lstLichSu";
            lstLichSu.Size = new Size(414, 104);
            lstLichSu.TabIndex = 12;
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.ForeColor = Color.Blue;
            lblKetQua.Location = new Point(137, 225);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(0, 20);
            lblKetQua.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(525, 440);
            Controls.Add(lstLichSu);
            Controls.Add(label5);
            Controls.Add(lblKetQua);
            Controls.Add(label3);
            Controls.Add(btnXoaLichSu);
            Controls.Add(btnChia);
            Controls.Add(btnNhan);
            Controls.Add(btnTru);
            Controls.Add(btnCong);
            Controls.Add(txtSoThu2);
            Controls.Add(label2);
            Controls.Add(txtSoThu1);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Máy Tính 4 Phép Tính";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtSoThu1;
        private Label label2;
        private TextBox txtSoThu2;
        private Button btnCong;
        private Button btnTru;
        private Button btnNhan;
        private Button btnChia;
        private Button btnXoaLichSu;
        private Label label3;
        private Label label5;
        private ListBox lstLichSu;
        private Label lblKetQua;
    }
}