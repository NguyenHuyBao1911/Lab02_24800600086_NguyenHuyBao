namespace Bai1
{
    public partial class Form1 : Form
    {
        private List<string> lichSu = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
        }

        private void btnPhepTinh_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSoThu1.Text) || string.IsNullOrWhiteSpace(txtSoThu2.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ 2 số!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (string.IsNullOrWhiteSpace(txtSoThu1.Text)) txtSoThu1.Focus();
                else txtSoThu2.Focus();
                return;
            }

            if (!double.TryParse(txtSoThu1.Text, out double so1))
            {
                BaoSaiDinhDang(txtSoThu1);
                return;
            }
            if (!double.TryParse(txtSoThu2.Text, out double so2))
            {
                BaoSaiDinhDang(txtSoThu2);
                return;
            }

            Button nut = (Button)sender!;
            double ketQua;

            switch (nut.Name)
            {
                case "btnCong":
                    ketQua = so1 + so2;
                    break;
                case "btnTru":
                    ketQua = so1 - so2;
                    break;
                case "btnNhan":
                    ketQua = so1 * so2;
                    break;
                case "btnChia":
                    if (so2 == 0)
                    {
                        MessageBox.Show("Không thể chia cho 0!", "Lỗi tính toán",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtSoThu2.Focus();
                        return;
                    }
                    ketQua = so1 / so2;
                    break;
                default:
                    return;
            }

            string dong = $"{so1} {nut.Text} {so2} = {ketQua}";
            lblKetQua.Text = dong;
            lichSu.Insert(0, dong);
            lstLichSu.Items.Insert(0, dong);
        }

        private void BaoSaiDinhDang(TextBox o)
        {
            MessageBox.Show("Vui lòng nhập đúng định dạng số!", "Lỗi nhập liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            o.Focus();
            o.SelectAll();
        }

        private void btnXoaLichSu_Click(object? sender, EventArgs e)
        {
            if (lichSu.Count == 0)
            {
                MessageBox.Show("Chưa có lịch sử để xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa toàn bộ lịch sử tính toán?", "Xác nhận xóa",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                lichSu.Clear();
                lstLichSu.Items.Clear();
            }
        }
    }
}