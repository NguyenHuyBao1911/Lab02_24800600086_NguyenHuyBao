namespace Bai3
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
            lblPhim = new Label();
            cboPhim = new ComboBox();
            panelSoDoGhe = new Panel();
            lblTieuDeGhe = new Label();
            lblGheDaChon = new Label();
            lblTieuDeTien = new Label();
            lblTongTien = new Label();
            btnXacNhan = new Button();
            btnHuyChon = new Button();
            lblMauTrong = new Label();
            lblTrong = new Label();
            lblMauChon = new Label();
            lblDangChon = new Label();
            lblMauBan = new Label();
            lblDaBan = new Label();
            SuspendLayout();
            // 
            // lblPhim
            // 
            lblPhim.AutoSize = true;
            lblPhim.Location = new Point(23, 31);
            lblPhim.Name = "lblPhim";
            lblPhim.Size = new Size(45, 20);
            lblPhim.TabIndex = 0;
            lblPhim.Text = "Phim:";
            // 
            // cboPhim
            // 
            cboPhim.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhim.Items.AddRange(new object[] {});
            cboPhim.Location = new Point(80, 27);
            cboPhim.Margin = new Padding(3, 4, 3, 4);
            cboPhim.Name = "cboPhim";
            cboPhim.Size = new Size(297, 28);
            cboPhim.TabIndex = 1;
            cboPhim.SelectedIndexChanged += cboPhim_SelectedIndexChanged;
            // 
            // panelSoDoGhe
            // 
            panelSoDoGhe.Location = new Point(23, 87);
            panelSoDoGhe.Margin = new Padding(3, 4, 3, 4);
            panelSoDoGhe.Name = "panelSoDoGhe";
            panelSoDoGhe.Size = new Size(448, 293);
            panelSoDoGhe.TabIndex = 2;
            // 
            // lblTieuDeGhe
            // 
            lblTieuDeGhe.AutoSize = true;
            lblTieuDeGhe.Location = new Point(503, 87);
            lblTieuDeGhe.Name = "lblTieuDeGhe";
            lblTieuDeGhe.Size = new Size(95, 20);
            lblTieuDeGhe.TabIndex = 3;
            lblTieuDeGhe.Text = "Ghế đã chọn:";
            // 
            // lblGheDaChon
            // 
            lblGheDaChon.Location = new Point(503, 120);
            lblGheDaChon.Name = "lblGheDaChon";
            lblGheDaChon.Size = new Size(206, 67);
            lblGheDaChon.TabIndex = 4;
            lblGheDaChon.Text = "(chưa chọn ghế nào)";
            // 
            // lblTieuDeTien
            // 
            lblTieuDeTien.AutoSize = true;
            lblTieuDeTien.Location = new Point(503, 207);
            lblTieuDeTien.Name = "lblTieuDeTien";
            lblTieuDeTien.Size = new Size(75, 20);
            lblTieuDeTien.TabIndex = 5;
            lblTieuDeTien.Text = "Tổng tiền:";
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.Crimson;
            lblTongTien.Location = new Point(503, 237);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(50, 37);
            lblTongTien.TabIndex = 6;
            lblTongTien.Text = "0đ";
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = Color.SeaGreen;
            btnXacNhan.FlatStyle = FlatStyle.Flat;
            btnXacNhan.ForeColor = Color.White;
            btnXacNhan.Location = new Point(503, 320);
            btnXacNhan.Margin = new Padding(3, 4, 3, 4);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(206, 51);
            btnXacNhan.TabIndex = 7;
            btnXacNhan.Text = "Xác nhận đặt vé";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // btnHuyChon
            // 
            btnHuyChon.BackColor = Color.DimGray;
            btnHuyChon.FlatStyle = FlatStyle.Flat;
            btnHuyChon.ForeColor = Color.White;
            btnHuyChon.Location = new Point(503, 380);
            btnHuyChon.Margin = new Padding(3, 4, 3, 4);
            btnHuyChon.Name = "btnHuyChon";
            btnHuyChon.Size = new Size(206, 45);
            btnHuyChon.TabIndex = 8;
            btnHuyChon.Text = "Hủy chọn ghế";
            btnHuyChon.UseVisualStyleBackColor = false;
            btnHuyChon.Click += btnHuyChon_Click;
            // 
            // lblMauTrong
            // 
            lblMauTrong.BackColor = Color.White;
            lblMauTrong.BorderStyle = BorderStyle.FixedSingle;
            lblMauTrong.Location = new Point(23, 413);
            lblMauTrong.Name = "lblMauTrong";
            lblMauTrong.Size = new Size(20, 23);
            lblMauTrong.TabIndex = 9;
            // 
            // lblTrong
            // 
            lblTrong.AutoSize = true;
            lblTrong.Location = new Point(50, 415);
            lblTrong.Name = "lblTrong";
            lblTrong.Size = new Size(47, 20);
            lblTrong.TabIndex = 10;
            lblTrong.Text = "Trống";
            // 
            // lblMauChon
            // 
            lblMauChon.BackColor = Color.Gold;
            lblMauChon.BorderStyle = BorderStyle.FixedSingle;
            lblMauChon.Location = new Point(137, 413);
            lblMauChon.Name = "lblMauChon";
            lblMauChon.Size = new Size(20, 23);
            lblMauChon.TabIndex = 11;
            // 
            // lblDangChon
            // 
            lblDangChon.AutoSize = true;
            lblDangChon.Location = new Point(165, 415);
            lblDangChon.Name = "lblDangChon";
            lblDangChon.Size = new Size(81, 20);
            lblDangChon.TabIndex = 12;
            lblDangChon.Text = "Đang chọn";
            // 
            // lblMauBan
            // 
            lblMauBan.BackColor = Color.IndianRed;
            lblMauBan.BorderStyle = BorderStyle.FixedSingle;
            lblMauBan.Location = new Point(286, 413);
            lblMauBan.Name = "lblMauBan";
            lblMauBan.Size = new Size(20, 23);
            lblMauBan.TabIndex = 13;
            // 
            // lblDaBan
            // 
            lblDaBan.AutoSize = true;
            lblDaBan.Location = new Point(313, 415);
            lblDaBan.Name = "lblDaBan";
            lblDaBan.Size = new Size(57, 20);
            lblDaBan.TabIndex = 14;
            lblDaBan.Text = "Đã bán";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(731, 467);
            Controls.Add(lblPhim);
            Controls.Add(cboPhim);
            Controls.Add(panelSoDoGhe);
            Controls.Add(lblTieuDeGhe);
            Controls.Add(lblGheDaChon);
            Controls.Add(lblTieuDeTien);
            Controls.Add(lblTongTien);
            Controls.Add(btnXacNhan);
            Controls.Add(btnHuyChon);
            Controls.Add(lblMauTrong);
            Controls.Add(lblTrong);
            Controls.Add(lblMauChon);
            Controls.Add(lblDangChon);
            Controls.Add(lblMauBan);
            Controls.Add(lblDaBan);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đặt Vé Xem Phim";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPhim;
        private ComboBox cboPhim;
        private Panel panelSoDoGhe;
        private Label lblTieuDeGhe;
        private Label lblGheDaChon;
        private Label lblTieuDeTien;
        private Label lblTongTien;
        private Button btnXacNhan;
        private Button btnHuyChon;
        private Label lblMauTrong;
        private Label lblTrong;
        private Label lblMauChon;
        private Label lblDangChon;
        private Label lblMauBan;
        private Label lblDaBan;
    }
}