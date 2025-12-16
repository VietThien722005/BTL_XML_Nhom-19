using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing; // Dùng cho xử lý ảnh
using System.IO;      // Dùng cho xử lý file ảnh
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBangDiemXML
{
    public partial class frmHoSoSV : Form
    {
        // Biến tạm để lưu đường dẫn ảnh khi chọn
        private string duongDanAnhMoi = "";

        public frmHoSoSV()
        {
            InitializeComponent();
            // Cấu hình form để hiển thị tốt hơn
            this.AutoScaleMode = AutoScaleMode.None;
            this.AutoScroll = false;
        }

        private void frmHoSoSV_Load(object sender, EventArgs e)
        {
            // 1. Cấu hình DataGridView
            dgvSinhVien.AutoGenerateColumns = true;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AllowUserToDeleteRows = false;
            dgvSinhVien.BackgroundColor = Color.White;

            // 2. Định dạng ngày tháng
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";

            // 3. Neo các control
            SetupAnchorsSafely();

            // 4. Gán các sự kiện cho Grid
            dgvSinhVien.SelectionChanged += dgvSinhVien_SelectionChanged;
            dgvSinhVien.CellClick += (s, ev) => FillFromCurrentRow();
            dgvSinhVien.KeyUp += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Up || ev.KeyCode == Keys.Down || ev.KeyCode == Keys.PageDown || ev.KeyCode == Keys.PageUp)
                    FillFromCurrentRow();
            };

            // 5. Nạp dữ liệu ban đầu
            LoadComboLop();
            LoadData();

            // ==========================================================
            // 6. PHỤC HỒI CHỨC NĂNG PHÂN QUYỀN (SV CHỈ XEM & TÌM KIẾM)
            // ==========================================================
            // Lấy vai trò, cắt khoảng trắng, đổi chữ hoa
            string role = (Session.VaiTro ?? "").Trim().ToUpper();

            // Kiểm tra xem có phải là Giáo viên (hoặc Admin) không?
            bool isTeacher = (role == "GV" || role == "GIAOVIEN" || role == "ADMIN");

            // Cài đặt trạng thái nút dựa trên kết quả kiểm tra
            // Nếu là GV -> isTeacher = true -> Nút Sáng (Enabled = true)
            // Nếu là SV -> isTeacher = false -> Nút Mờ (Enabled = false)

            btnThem.Enabled = isTeacher;
            btnSua.Enabled = isTeacher;
            btnXoa.Enabled = isTeacher;

            if (btnChonAnh != null) btnChonAnh.Enabled = isTeacher;
            // Debug: Nếu vẫn lỗi, bạn bỏ comment dòng dưới để xem nó đang hiểu là gì
            // MessageBox.Show($"Vai trò: {role} - Là giáo viên? {isTeacher}");
        }

        // ==========================================
        // PHẦN 1: CÁC HÀM XỬ LÝ ẢNH
        // ==========================================

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            open.Title = "Chọn ảnh chân dung";

            if (open.ShowDialog() == DialogResult.OK)
            {
                duongDanAnhMoi = open.FileName;
                if (picAnhDaiDien != null)
                {
                    picAnhDaiDien.Image = Image.FromFile(duongDanAnhMoi);
                    picAnhDaiDien.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private void LuuAnhVaoThuMuc(string maSV)
        {
            if (string.IsNullOrEmpty(duongDanAnhMoi)) return;

            try
            {
                string folderPath = Application.StartupPath + "\\Avatar\\";
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string tenFileDich = folderPath + maSV + ".jpg";

                if (picAnhDaiDien.Image != null)
                {
                    picAnhDaiDien.Image.Dispose();
                    picAnhDaiDien.Image = null;
                }

                File.Copy(duongDanAnhMoi, tenFileDich, true);
                duongDanAnhMoi = "";
                ShowAvatar(maSV);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi lưu ảnh: " + ex.Message); }
        }

        private void ShowAvatar(string maSV)
        {
            if (picAnhDaiDien == null) return;

            if (picAnhDaiDien.Image != null)
            {
                picAnhDaiDien.Image.Dispose();
                picAnhDaiDien.Image = null;
            }

            if (string.IsNullOrEmpty(maSV)) return;

            string folderPath = Application.StartupPath + "\\Avatar\\";
            string pathImage = folderPath + maSV + ".jpg";

            if (File.Exists(pathImage))
            {
                using (FileStream fs = new FileStream(pathImage, FileMode.Open, FileAccess.Read))
                {
                    picAnhDaiDien.Image = Image.FromStream(fs);
                    picAnhDaiDien.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
            else
            {
                picAnhDaiDien.Image = null;
            }
        }

        // ==========================================
        // PHẦN 2: CÁC HÀM HỖ TRỢ
        // ==========================================

        private void SetupAnchorsSafely()
        {
            SetAnchorIfExists("groupBoxNhap", AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
            SetAnchorIfExists("groupBoxChucNang", AnchorStyles.Top | AnchorStyles.Left);
            SetAnchorIfExists("groupBoxDanhSach", AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom);

            Control grpDanhSach = FindControlRecursive("groupBoxDanhSach");
            if (grpDanhSach != null)
            {
                DataGridView dgv = grpDanhSach.Controls.OfType<DataGridView>().FirstOrDefault();
                if (dgv != null) dgv.Dock = DockStyle.Fill;
            }
            else if (dgvSinhVien != null)
            {
                dgvSinhVien.Dock = DockStyle.Fill;
            }
        }
        private void SetAnchorIfExists(string name, AnchorStyles a)
        {
            Control c = FindControlRecursive(name);
            if (c != null) c.Anchor = a;
        }
        private Control FindControlRecursive(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            return Controls.Find(name, true).FirstOrDefault();
        }

        private void LoadComboLop()
        {
            if (cboLop == null) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(Database.ConnectionString))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT MaLop, TenLop FROM Lop ORDER BY MaLop", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cboLop.DataSource = dt;
                    cboLop.DisplayMember = "TenLop";
                    cboLop.ValueMember = "MaLop";
                    cboLop.SelectedIndex = -1;
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi nạp danh sách lớp: " + ex.Message); }
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Database.ConnectionString))
                using (SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT sv.MaSV, sv.HoTen, sv.NgaySinh, sv.GioiTinh, sv.QueQuan,
                             sv.MaLop, l.TenLop
                      FROM SinhVien sv
                      LEFT JOIN Lop l ON l.MaLop = sv.MaLop
                      ORDER BY sv.MaSV", conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvSinhVien.DataSource = dt;
                }

                if (dgvSinhVien.Rows.Count > 0)
                {
                    dgvSinhVien.ClearSelection();
                    dgvSinhVien.Rows[0].Selected = true;
                    dgvSinhVien.CurrentCell = dgvSinhVien.Rows[0].Cells[0];
                    FillFromCurrentRow();
                }
                else
                {
                    XoaTrangNhap();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        // ==========================================
        // PHẦN 3: XỬ LÝ SỰ KIỆN NÚT BẤM
        // ==========================================

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            XoaTrangNhap();
        }

        private void XoaTrangNhap()
        {
            dgvSinhVien.SelectionChanged -= dgvSinhVien_SelectionChanged;
            try
            {
                dgvSinhVien.ClearSelection();
                dgvSinhVien.CurrentCell = null;

                txtMaSV.Clear();
                txtHoTen.Clear();
                txtQueQuan.Clear();
                dtpNgaySinh.Value = DateTime.Today;

                // Reset radio button để tìm kiếm chính xác
                radNam.Checked = false;
                radNu.Checked = false;

                if (cboLop != null) cboLop.SelectedIndex = -1;

                // Reset ảnh
                duongDanAnhMoi = "";
                if (picAnhDaiDien != null)
                {
                    if (picAnhDaiDien.Image != null) picAnhDaiDien.Image.Dispose();
                    picAnhDaiDien.Image = null;
                }

                txtMaSV.Focus();
            }
            finally
            {
                dgvSinhVien.SelectionChanged += dgvSinhVien_SelectionChanged;
            }
        }

        private void dgvSinhVien_SelectionChanged(object sender, EventArgs e) { FillFromCurrentRow(); }

        private void FillFromCurrentRow()
        {
            DataGridView grid = dgvSinhVien;
            if (grid == null || grid.CurrentRow == null || grid.CurrentRow.Index < 0) return;

            DataGridViewRow row = grid.CurrentRow;

            Func<string, string> Get = col =>
            {
                if (!grid.Columns.Contains(col)) return null;
                object v = row.Cells[col].Value;
                return v == null ? null : v.ToString();
            };

            txtMaSV.Text = Get("MaSV") ?? "";
            txtHoTen.Text = Get("HoTen") ?? "";
            txtQueQuan.Text = Get("QueQuan") ?? "";

            string sNgay = Get("NgaySinh");
            if (DateTime.TryParse(sNgay, out DateTime ns)) dtpNgaySinh.Value = ns;
            else dtpNgaySinh.Value = DateTime.Today;

            string gt = (Get("GioiTinh") ?? "").Trim();
            if (gt.Equals("Nữ", StringComparison.OrdinalIgnoreCase))
            {
                radNu.Checked = true; radNam.Checked = false;
            }
            else
            {
                radNam.Checked = true; radNu.Checked = false;
            }

            string maLop = Get("MaLop");
            if (cboLop != null)
            {
                if (!string.IsNullOrEmpty(maLop)) cboLop.SelectedValue = maLop;
                else cboLop.SelectedIndex = -1;
            }

            ShowAvatar(txtMaSV.Text);
            duongDanAnhMoi = "";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string ma = txtMaSV.Text.Trim();
            string ten = txtHoTen.Text.Trim();
            if (string.IsNullOrWhiteSpace(ma) || string.IsNullOrWhiteSpace(ten))
            {
                MessageBox.Show("Vui lòng nhập Mã SV và Họ tên.");
                return;
            }

            string gioiTinh = radNu.Checked ? "Nữ" : "Nam";
            string maLop = null;
            if (cboLop != null && cboLop.SelectedIndex >= 0 && cboLop.SelectedValue != null)
                maLop = cboLop.SelectedValue.ToString();

            try
            {
                using (SqlConnection conn = new SqlConnection(Database.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand chk = new SqlCommand("SELECT COUNT(*) FROM SinhVien WHERE MaSV=@Ma", conn))
                    {
                        chk.Parameters.AddWithValue("@Ma", ma);
                        if ((int)chk.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Mã Sinh viên đã tồn tại.");
                            return;
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        @"INSERT INTO SinhVien(MaSV,HoTen,NgaySinh,GioiTinh,QueQuan,MaLop)
                          VALUES(@Ma,@Ten,@Ngay,@GT,@Que,@MaLop)", conn))
                    {
                        cmd.Parameters.AddWithValue("@Ma", ma);
                        cmd.Parameters.AddWithValue("@Ten", ten);
                        cmd.Parameters.AddWithValue("@Ngay", dtpNgaySinh.Value.Date);
                        cmd.Parameters.AddWithValue("@GT", gioiTinh);
                        cmd.Parameters.AddWithValue("@Que", txtQueQuan.Text.Trim());
                        if (maLop == null) cmd.Parameters.AddWithValue("@MaLop", DBNull.Value);
                        else cmd.Parameters.AddWithValue("@MaLop", maLop);
                        cmd.ExecuteNonQuery();
                    }
                }
                LuuAnhVaoThuMuc(ma);
                LoadData();
                MessageBox.Show("Thêm sinh viên thành công!");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi thêm: " + ex.Message); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null || dgvSinhVien.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa.");
                return;
            }

            string maOld = dgvSinhVien.CurrentRow.Cells["MaSV"].Value?.ToString();
            string maNew = txtMaSV.Text.Trim();
            string ten = txtHoTen.Text.Trim();
            string gioiTinh = radNu.Checked ? "Nữ" : "Nam";

            if (string.IsNullOrWhiteSpace(maNew) || string.IsNullOrWhiteSpace(ten))
            {
                MessageBox.Show("Mã SV và Họ tên bắt buộc.");
                return;
            }

            string maLop = null;
            if (cboLop != null && cboLop.SelectedIndex >= 0 && cboLop.SelectedValue != null)
                maLop = cboLop.SelectedValue.ToString();

            try
            {
                using (SqlConnection conn = new SqlConnection(Database.ConnectionString))
                {
                    conn.Open();
                    if (maOld != null && !string.Equals(maNew, maOld, StringComparison.OrdinalIgnoreCase))
                    {
                        using (SqlCommand chk = new SqlCommand("SELECT COUNT(*) FROM SinhVien WHERE MaSV=@Ma", conn))
                        {
                            chk.Parameters.AddWithValue("@Ma", maNew);
                            if ((int)chk.ExecuteScalar() > 0)
                            {
                                MessageBox.Show("Mã SV mới đã tồn tại.");
                                return;
                            }
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        @"UPDATE SinhVien
                          SET MaSV=@MaNew, HoTen=@Ten, NgaySinh=@Ngay, GioiTinh=@GT, QueQuan=@Que, MaLop=@MaLop
                          WHERE MaSV=@MaOld", conn))
                    {
                        cmd.Parameters.AddWithValue("@MaNew", maNew);
                        cmd.Parameters.AddWithValue("@Ten", ten);
                        cmd.Parameters.AddWithValue("@Ngay", dtpNgaySinh.Value.Date);
                        cmd.Parameters.AddWithValue("@GT", gioiTinh);
                        cmd.Parameters.AddWithValue("@Que", txtQueQuan.Text.Trim());
                        if (maLop == null) cmd.Parameters.AddWithValue("@MaLop", DBNull.Value);
                        else cmd.Parameters.AddWithValue("@MaLop", maLop);
                        cmd.Parameters.AddWithValue("@MaOld", maOld ?? "");
                        cmd.ExecuteNonQuery();
                    }
                }
                LuuAnhVaoThuMuc(maNew);
                LoadData();
                MessageBox.Show("Cập nhật thông tin thành công!");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi sửa: " + ex.Message); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null || dgvSinhVien.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa.");
                return;
            }

            string maSV = dgvSinhVien.CurrentRow.Cells["MaSV"].Value?.ToString();
            if (string.IsNullOrEmpty(maSV)) return;

            if (MessageBox.Show("Xóa sinh viên " + maSV + "? Tất cả điểm số liên quan sẽ bị xóa.",
                                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Database.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand delDiem = new SqlCommand("DELETE FROM BangDiem WHERE MaSV=@Ma", conn))
                    {
                        delDiem.Parameters.AddWithValue("@Ma", maSV);
                        delDiem.ExecuteNonQuery();
                    }
                    using (SqlCommand delSV = new SqlCommand("DELETE FROM SinhVien WHERE MaSV=@Ma", conn))
                    {
                        delSV.Parameters.AddWithValue("@Ma", maSV);
                        delSV.ExecuteNonQuery();
                    }
                }

                string pathImage = Application.StartupPath + "\\Avatar\\" + maSV + ".jpg";
                if (File.Exists(pathImage))
                {
                    try
                    {
                        if (picAnhDaiDien.Image != null) { picAnhDaiDien.Image.Dispose(); picAnhDaiDien.Image = null; }
                        File.Delete(pathImage);
                    }
                    catch { }
                }

                LoadData();
                MessageBox.Show("Xóa thành công!");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi xóa: " + ex.Message); }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string qMa = txtMaSV.Text.Trim();
            string qTen = txtHoTen.Text.Trim();
            string qQue = txtQueQuan.Text.Trim();
            string qMaLop = null;
            if (cboLop != null && cboLop.SelectedIndex >= 0 && cboLop.SelectedValue != null)
                qMaLop = cboLop.SelectedValue.ToString();

            if (string.IsNullOrEmpty(qMa) && string.IsNullOrEmpty(qTen) &&
                string.IsNullOrEmpty(qQue) && string.IsNullOrEmpty(qMaLop) &&
                !radNam.Checked && !radNu.Checked)
            {
                LoadData();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(Database.ConnectionString))
                using (SqlCommand cmd = new SqlCommand())
                {
                    conn.Open();
                    cmd.Connection = conn;
                    string sql = @"SELECT sv.MaSV, sv.HoTen, sv.NgaySinh, sv.GioiTinh, sv.QueQuan,
                                          sv.MaLop, l.TenLop
                                   FROM SinhVien sv
                                   LEFT JOIN Lop l ON l.MaLop = sv.MaLop
                                   WHERE 1=1";

                    if (!string.IsNullOrEmpty(qMa)) { sql += " AND sv.MaSV LIKE @Ma"; cmd.Parameters.AddWithValue("@Ma", "%" + qMa + "%"); }
                    if (!string.IsNullOrEmpty(qTen)) { sql += " AND sv.HoTen LIKE @Ten"; cmd.Parameters.AddWithValue("@Ten", "%" + qTen + "%"); }
                    if (!string.IsNullOrEmpty(qQue)) { sql += " AND sv.QueQuan LIKE @Que"; cmd.Parameters.AddWithValue("@Que", "%" + qQue + "%"); }
                    if (!string.IsNullOrEmpty(qMaLop)) { sql += " AND sv.MaLop = @MaLop"; cmd.Parameters.AddWithValue("@MaLop", qMaLop); }

                    if (radNam.Checked) sql += " AND sv.GioiTinh = N'Nam'";
                    else if (radNu.Checked) sql += " AND sv.GioiTinh = N'Nữ'";

                    cmd.CommandText = sql;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvSinhVien.DataSource = dt;
                    }
                }
                if (dgvSinhVien.Rows.Count > 0) FillFromCurrentRow();
                else MessageBox.Show("Không tìm thấy kết quả!");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tìm kiếm: " + ex.Message); }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void groupThongTin_Enter(object sender, EventArgs e) { }
    }
}