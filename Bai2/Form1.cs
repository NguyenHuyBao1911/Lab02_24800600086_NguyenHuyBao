using System.Globalization;

namespace Bai2
{
    public partial class Form1 : Form
    {
        private List<SinhVien> danhSachSV = new List<SinhVien>();
        private SinhVien? svDangChon = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            cboKhoa.Items.AddRange(new object[] { });

            danhSachSV.Add(new SinhVien { MaSV = "SV001", HoTen = "Nguyễn Văn An", NgaySinh = new DateTime(2003, 5, 12), GioiTinh = "Nam", Khoa = "Công nghệ thông tin", DiemTB = 8.2 });
            danhSachSV.Add(new SinhVien { MaSV = "SV002", HoTen = "Trần Thị Bích", NgaySinh = new DateTime(2003, 8, 20), GioiTinh = "Nữ", Khoa = "Quản trị kinh doanh", DiemTB = 7.5 });
            danhSachSV.Add(new SinhVien { MaSV = "SV003", HoTen = "Lê Văn Cường", NgaySinh = new DateTime(2004, 1, 15), GioiTinh = "Nam", Khoa = "Kỹ thuật Công trình" });

            KhoiTaoCot();
            LamMoi();
            HienThiDanhSach();
        }

        private void KhoiTaoCot()
        {
            dgvSinhVien.AutoGenerateColumns = false;
            ThemCot("MaSV", "Mã SV", 70);
            ThemCot("HoTen", "Họ và Tên", 140);
            ThemCot("NgaySinh", "Ngày sinh", 85);
            ThemCot("GioiTinh", "Giới tính", 65);
            ThemCot("Khoa", "Khoa", 140);
            ThemCot("DiemTB", "Điểm TB", 70);

            dgvSinhVien.Columns["NgaySinh"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvSinhVien.Columns["DiemTB"]!.DefaultCellStyle.NullValue = "Chưa có";

            dgvSinhVien.EnableHeadersVisualStyles = false;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.BackColor = Color.RoyalBlue;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgvSinhVien.DataBindingComplete += (s, e) => dgvSinhVien.ClearSelection();
        }

        private void ThemCot(string thuocTinh, string tieuDe, int doRong)
        {
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = thuocTinh,
                DataPropertyName = thuocTinh,
                HeaderText = tieuDe,
                FillWeight = doRong
            });
        }

        private void HienThiDanhSach()
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            var ketQua = danhSachSV.Where(sv =>
                sv.MaSV.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase) ||
                sv.HoTen.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase) ||
                sv.Khoa.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)).ToList();

            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = ketQua;
            dgvSinhVien.ClearSelection();

            lblTongSo.Text = $"Tổng số sinh viên: {danhSachSV.Count}";
            lblThongKe.Text = "Theo khoa: " + string.Join("  |  ",
                danhSachSV.GroupBy(sv => sv.Khoa).Select(g => $"{g.Key}: {g.Count()}"));
        }

        private void LamMoi()
        {
            svDangChon = null;
            txtMaSV.ReadOnly = false;
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            rdoNam.Checked = true;
            cboKhoa.SelectedIndex = 0;
            dgvSinhVien.ClearSelection();
        }

        private bool BaoLoi(string noiDung, Control o)
        {
            MessageBox.Show(noiDung, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            o.Focus();
            return false;
        }

        private bool KiemTra(out double? diem)
        {
            diem = null;
            if (string.IsNullOrWhiteSpace(txtMaSV.Text))
                return BaoLoi("Mã SV không được để trống!", txtMaSV);
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
                return BaoLoi("Họ tên không được để trống!", txtHoTen);
            if (cboKhoa.SelectedIndex < 0)
                return BaoLoi("Vui lòng chọn Khoa!", cboKhoa);

            if (!string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                string chuoi = txtDiemTB.Text.Trim().Replace(',', '.');
                if (!double.TryParse(chuoi, NumberStyles.Float, CultureInfo.InvariantCulture, out double d)
                    || !(d >= 0 && d <= 10))
                    return BaoLoi("Điểm TB phải là số từ 0 đến 10!", txtDiemTB);
                diem = d;
            }
            return true;
        }

        private void GanThongTin(SinhVien sv, double? diem)
        {
            sv.HoTen = txtHoTen.Text.Trim();
            sv.NgaySinh = dtpNgaySinh.Value.Date;
            sv.GioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
            sv.Khoa = cboKhoa.SelectedItem!.ToString()!;
            sv.DiemTB = diem;
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (!KiemTra(out double? diem)) return;

            string ma = txtMaSV.Text.Trim();
            if (danhSachSV.Any(x => x.MaSV.Equals(ma, StringComparison.OrdinalIgnoreCase)))
            {
                BaoLoi("Mã SV đã tồn tại!", txtMaSV);
                return;
            }

            SinhVien sv = new SinhVien { MaSV = ma };
            GanThongTin(sv, diem);
            danhSachSV.Add(sv);
            HienThiDanhSach();

            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoi();
            txtMaSV.Focus();
        }

        private void dgvSinhVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            svDangChon = (SinhVien)dgvSinhVien.Rows[e.RowIndex].DataBoundItem!;
            txtMaSV.Text = svDangChon.MaSV;
            txtMaSV.ReadOnly = true;
            txtHoTen.Text = svDangChon.HoTen;
            dtpNgaySinh.Value = svDangChon.NgaySinh;
            rdoNam.Checked = svDangChon.GioiTinh == "Nam";
            rdoNu.Checked = svDangChon.GioiTinh == "Nữ";
            cboKhoa.SelectedItem = svDangChon.Khoa;
            txtDiemTB.Text = svDangChon.DiemTB?.ToString() ?? "";
        }

        private void btnCapNhat_Click(object? sender, EventArgs e)
        {
            if (svDangChon == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!KiemTra(out double? diem)) return;

            GanThongTin(svDangChon, diem);
            HienThiDanhSach();
            LamMoi();
            MessageBox.Show("Cập nhật thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (svDangChon == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa sinh viên {svDangChon.HoTen}?", "Xác nhận xóa",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            danhSachSV.Remove(svDangChon);
            LamMoi();
            HienThiDanhSach();
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LamMoi();
            txtMaSV.Focus();
        }

        private void txtTimKiem_TextChanged(object? sender, EventArgs e)
        {
            if (svDangChon != null) LamMoi();
            HienThiDanhSach();
        }

        private void lblTongSo_Click(object sender, EventArgs e)
        {

        }

        private void grpThongTin_Enter(object sender, EventArgs e)
        {

        }
    }
}