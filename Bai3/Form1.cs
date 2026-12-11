using System.Globalization;

namespace Bai3
{
    public partial class Form1 : Form
    {
        private const int GIA_VE = 80000;
        private const int TOI_DA = 8;
        private List<Button> gheDangChon = new List<Button>();
        private int phimHienTai = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            TaoSoDoGhe();
            cboPhim.Items.AddRange(new object[] { "Avatar: Dòng Chảy Của Nước",
                "Người Nhện: Đa Vũ Trụ", "Elio", "Lật Mặt 8" });
            cboPhim.SelectedIndex = 0;
        }

        // 5 hàng x 8 cột = 40 ghế, dùng chung 1 hàm Click
        private void TaoSoDoGhe()
        {
            int rong = panelSoDoGhe.ClientSize.Width / 8;
            int cao = panelSoDoGhe.ClientSize.Height / 5;

            for (int hang = 0; hang < 5; hang++)
            {
                for (int cot = 0; cot < 8; cot++)
                {
                    Button ghe = new Button();
                    ghe.Text = $"{(char)('A' + hang)}{cot + 1}";
                    ghe.Name = ghe.Text;
                    ghe.Size = new Size(rong - 6, cao - 6);
                    ghe.Location = new Point(cot * rong, hang * cao);
                    ghe.FlatStyle = FlatStyle.Flat;
                    ghe.Click += btnGhe_Click;
                    DoiTrangThai(ghe, "Trong");
                    panelSoDoGhe.Controls.Add(ghe);
                }
            }
        }

        private void DoiTrangThai(Button ghe, string trangThai)
        {
            ghe.Tag = trangThai;
            ghe.BackColor = trangThai == "DangChon" ? Color.Gold
                          : trangThai == "DaBan" ? Color.IndianRed
                          : Color.White;
        }

        private void btnGhe_Click(object? sender, EventArgs e)
        {
            Button ghe = (Button)sender!;
            string trangThai = (string)ghe.Tag!;

            if (trangThai == "DaBan")
            {
                MessageBox.Show("Ghế đã được đặt!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (trangThai == "DangChon")
            {
                DoiTrangThai(ghe, "Trong");
                gheDangChon.Remove(ghe);
            }
            else
            {
                if (gheDangChon.Count >= TOI_DA)
                {
                    MessageBox.Show("Mỗi lượt đặt tối đa 8 ghế!", "Vượt giới hạn",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DoiTrangThai(ghe, "DangChon");
                gheDangChon.Add(ghe);
            }
            CapNhatThongTin();
        }

        private string DanhSachGhe()
        {
            return string.Join(", ", gheDangChon.Select(g => g.Text));
        }

        private string TongTien()
        {
            return (gheDangChon.Count * GIA_VE).ToString("N0", CultureInfo.InvariantCulture) + "đ";
        }

        private void CapNhatThongTin()
        {
            lblGheDaChon.Text = gheDangChon.Count == 0 ? "(chưa chọn ghế nào)" : DanhSachGhe();
            lblTongTien.Text = TongTien();
        }

        private void btnXacNhan_Click(object? sender, EventArgs e)
        {
            if (gheDangChon.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 ghế!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string cauHoi = $"Xác nhận đặt {gheDangChon.Count} ghế: {DanhSachGhe()}, tổng {TongTien()}?";
            if (MessageBox.Show(cauHoi, "Xác nhận đặt vé",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            foreach (Button ghe in gheDangChon) DoiTrangThai(ghe, "DaBan");
            gheDangChon.Clear();
            CapNhatThongTin();
            MessageBox.Show("Đặt vé thành công! Chúc bạn xem phim vui vẻ.", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnHuyChon_Click(object? sender, EventArgs e)
        {
            foreach (Button ghe in gheDangChon) DoiTrangThai(ghe, "Trong");
            gheDangChon.Clear();
            CapNhatThongTin();
        }

        private void cboPhim_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboPhim.SelectedIndex == phimHienTai) return;

            if (gheDangChon.Count > 0 &&
                MessageBox.Show("Bạn đang chọn ghế dở, đổi phim sẽ mất lựa chọn. Tiếp tục?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                cboPhim.SelectedIndex = phimHienTai;
                return;
            }

            phimHienTai = cboPhim.SelectedIndex;
            foreach (Button ghe in panelSoDoGhe.Controls.OfType<Button>()) DoiTrangThai(ghe, "Trong");
            gheDangChon.Clear();
            CapNhatThongTin();
        }
    }
}