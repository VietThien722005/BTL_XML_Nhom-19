using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBangDiemXML
{
    public partial class frmLop : Form
    {
        public frmLop()
        {
            InitializeComponent();

            // Cấu hình DataGridView
            dgvLop.AutoGenerateColumns = true;
            dgvLop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLop.MultiSelect = false;
            dgvLop.AllowUserToAddRows = false;
            dgvLop.AllowUserToDeleteRows = false;
            dgvLop.ReadOnly = true;
            dgvLop.Dock = DockStyle.Fill; // Lấp đầy khung

            // Gắn các sự kiện
            dgvLop.SelectionChanged += dgvLop_SelectionChanged;
            dgvLop.CellClick += (s, e) => FillFromCurrentRow();
            dgvLop.KeyUp += (s, e) =>
            {
                if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down ||
                    e.KeyCode == Keys.PageUp || e.KeyCode == Keys.PageDown)
                {
                    FillFromCurrentRow();
                }
            };
        }

        private void frmLop_Load(object sender, EventArgs e)
        {
            // 1. Nạp dữ liệu mẫu cho ComboBox Khoa (Hoặc bạn có thể tự nhập trong Properties > Items)
            cboKhoa.Items.Clear();
            cboKhoa.Items.AddRange(new string[] {
                "CNTT",
                "Cơ khí",
                "Điện - Điện tử",
                "Xây dựng",
                "Kinh tế",
                "Ngoại ngữ",
                "Sư phạm kỹ thuật"
            });

            // 2. Tải dữ liệu lên lưới
            LoadData();

            // 3. PHÂN QUYỀN (Nếu là SV thì khóa nút)
            string role = (Session.VaiTro ?? "").Trim().ToUpper();
            bool isTeacher = (role == "GV" || role == "GIAOVIEN" || role == "ADMIN");

            if (!isTeacher) // Là Sinh viên
            {
                if (btnThem != null) btnThem.Enabled = false;
                if (btnSua != null) btnSua.Enabled = false;
                if (btnXoa != null) btnXoa.Enabled = false;
            }
        }

        // ====== Nạp dữ liệu lưới ======
        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Database.ConnectionString))
                using (SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT MaLop, TenLop, Khoa, KhoaHoc FROM Lop ORDER BY MaLop", conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvLop.DataSource = dt;
                }

                if (dgvLop.Rows.Count > 0)
                {
                    dgvLop.ClearSelection();
                    dgvLop.Rows[0].Selected = true;
                    dgvLop.CurrentCell = dgvLop.Rows[0].Cells[0];
                    FillFromCurrentRow();
                }
                else
                {
                    ClearInputs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        // ====== Xóa trắng ô nhập ======
        private void ClearInputs()
        {
            dgvLop.SelectionChanged -= dgvLop_SelectionChanged;
            try
            {
                dgvLop.ClearSelection();
                dgvLop.CurrentCell = null;

                txtMaLop.Clear();
                txtTenLop.Clear();

                // Reset ComboBox Khoa
                cboKhoa.SelectedIndex = -1;
                cboKhoa.Text = "";

                txtKhoaHoc.Clear();
                txtMaLop.Focus();
            }
            finally
            {
                dgvLop.SelectionChanged += dgvLop_SelectionChanged;
            }
        }

        // ====== Lấy giá trị ô an toàn ======
        private string GetCellValue(DataGridViewRow row, string colName)
        {
            if (!dgvLop.Columns.Contains(colName)) return string.Empty;
            object v = row.Cells[colName].Value;
            return v == null ? string.Empty : v.ToString();
        }

        // ====== Đổ dữ liệu từ lưới lên ô nhập ======
        private void FillFromCurrentRow()
        {
            if (dgvLop.CurrentRow == null || dgvLop.CurrentRow.Index < 0) return;

            DataGridViewRow r = dgvLop.CurrentRow;
            txtMaLop.Text = GetCellValue(r, "MaLop");
            txtTenLop.Text = GetCellValue(r, "TenLop");

            // Đổ dữ liệu vào ComboBox Khoa
            cboKhoa.Text = GetCellValue(r, "Khoa");

            txtKhoaHoc.Text = GetCellValue(r, "KhoaHoc");
        }

        private void dgvLop_SelectionChanged(object sender, EventArgs e)
        {
            FillFromCurrentRow();
        }

        // ====== THÊM ======
        private void btnThem_Click(object sender, EventArgs e)
        {
            string ma = txtMaLop.Text.Trim();
            string ten = txtTenLop.Text.Trim();
            // Lấy giá trị từ ComboBox Khoa
            string khoa = cboKhoa.Text.Trim();

            if (ma.Length == 0 || ten.Length == 0)
            {
                MessageBox.Show("Vui lòng nhập Mã lớp và Tên lớp.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(Database.ConnectionString))
                {
                    conn.Open();

                    // Kiểm tra trùng mã
                    using (SqlCommand chk = new SqlCommand("SELECT COUNT(*) FROM Lop WHERE MaLop=@Ma", conn))
                    {
                        chk.Parameters.AddWithValue("@Ma", ma);
                        if ((int)chk.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Mã lớp đã tồn tại.");
                            return;
                        }
                    }

                    // Thêm mới
                    using (SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Lop(MaLop,TenLop,Khoa,KhoaHoc) VALUES(@Ma,@Ten,@Khoa,@KhoaHoc)", conn))
                    {
                        cmd.Parameters.AddWithValue("@Ma", ma);
                        cmd.Parameters.AddWithValue("@Ten", ten);
                        cmd.Parameters.AddWithValue("@Khoa", khoa);
                        cmd.Parameters.AddWithValue("@KhoaHoc", txtKhoaHoc.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadData();
                SelectRowByKey("MaLop", ma);
                MessageBox.Show("Thêm lớp thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        // ====== SỬA ======
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvLop.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa.");
                return;
            }

            string maOld = GetCellValue(dgvLop.CurrentRow, "MaLop");
            string maNew = txtMaLop.Text.Trim();
            string ten = txtTenLop.Text.Trim();
            string khoa = cboKhoa.Text.Trim();

            if (maNew.Length == 0 || ten.Length == 0)
            {
                MessageBox.Show("Vui lòng nhập Mã lớp và Tên lớp.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(Database.ConnectionString))
                {
                    conn.Open();

                    // Nếu đổi mã lớp thì kiểm tra trùng
                    if (!string.Equals(maNew, maOld, StringComparison.OrdinalIgnoreCase))
                    {
                        using (SqlCommand chk = new SqlCommand("SELECT COUNT(*) FROM Lop WHERE MaLop=@Ma", conn))
                        {
                            chk.Parameters.AddWithValue("@Ma", maNew);
                            if ((int)chk.ExecuteScalar() > 0)
                            {
                                MessageBox.Show("Mã lớp mới đã tồn tại.");
                                return;
                            }
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        @"UPDATE Lop SET MaLop=@MaNew, TenLop=@Ten, Khoa=@Khoa, KhoaHoc=@KhoaHoc
                          WHERE MaLop=@MaOld", conn))
                    {
                        cmd.Parameters.AddWithValue("@MaNew", maNew);
                        cmd.Parameters.AddWithValue("@Ten", ten);
                        cmd.Parameters.AddWithValue("@Khoa", khoa);
                        cmd.Parameters.AddWithValue("@KhoaHoc", txtKhoaHoc.Text.Trim());
                        cmd.Parameters.AddWithValue("@MaOld", maOld);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadData();
                SelectRowByKey("MaLop", maNew);
                MessageBox.Show("Cập nhật thành công!");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    MessageBox.Show("Không thể đổi Mã lớp này vì đang có sinh viên học.");
                else
                    MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        // ====== XÓA ======
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvLop.CurrentRow == null) return;

            string ma = GetCellValue(dgvLop.CurrentRow, "MaLop");
            if (MessageBox.Show("Bạn có chắc muốn xóa lớp " + ma + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Database.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Lop WHERE MaLop=@Ma", conn))
                {
                    cmd.Parameters.AddWithValue("@Ma", ma);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadData();
                ClearInputs();
                MessageBox.Show("Xóa thành công!");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    MessageBox.Show("Không thể xóa lớp này vì đã có sinh viên.");
                else
                    MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        // ====== TÌM KIẾM ĐA NĂNG ======
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string qMa = txtMaLop.Text.Trim();
            string qTen = txtTenLop.Text.Trim();
            string qKhoa = cboKhoa.Text.Trim();     // Tìm theo Khoa
            string qKhoaHoc = txtKhoaHoc.Text.Trim(); // Tìm theo Khóa học

            // Nếu tất cả đều trống -> Tải lại toàn bộ
            if (string.IsNullOrEmpty(qMa) && string.IsNullOrEmpty(qTen) &&
                string.IsNullOrEmpty(qKhoa) && string.IsNullOrEmpty(qKhoaHoc))
            {
                LoadData();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(Database.ConnectionString))
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    string sql = "SELECT MaLop, TenLop, Khoa, KhoaHoc FROM Lop WHERE 1=1";

                    if (qMa.Length > 0)
                    {
                        sql += " AND MaLop LIKE @Ma";
                        cmd.Parameters.AddWithValue("@Ma", "%" + qMa + "%");
                    }
                    if (qTen.Length > 0)
                    {
                        sql += " AND TenLop LIKE @Ten";
                        cmd.Parameters.AddWithValue("@Ten", "%" + qTen + "%");
                    }
                    if (qKhoa.Length > 0)
                    {
                        sql += " AND Khoa LIKE @Khoa";
                        cmd.Parameters.AddWithValue("@Khoa", "%" + qKhoa + "%");
                    }
                    if (qKhoaHoc.Length > 0)
                    {
                        sql += " AND KhoaHoc LIKE @KhoaHoc";
                        cmd.Parameters.AddWithValue("@KhoaHoc", "%" + qKhoaHoc + "%");
                    }

                    cmd.CommandText = sql;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvLop.DataSource = dt;
                    }
                }

                if (dgvLop.Rows.Count > 0)
                {
                    dgvLop.ClearSelection();
                    dgvLop.Rows[0].Selected = true;
                    dgvLop.CurrentCell = dgvLop.Rows[0].Cells[0];
                    FillFromCurrentRow();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy lớp nào phù hợp.");
                    ClearInputs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e) { ClearInputs(); }
        private void btnTaiLai_Click(object sender, EventArgs e) { LoadData(); }

        private void SelectRowByKey(string columnName, string keyValue)
        {
            if (!dgvLop.Columns.Contains(columnName) || keyValue == null) return;
            foreach (DataGridViewRow row in dgvLop.Rows)
            {
                if (row.IsNewRow) continue;
                object v = row.Cells[columnName].Value;
                if (string.Equals(v?.ToString(), keyValue, StringComparison.OrdinalIgnoreCase))
                {
                    dgvLop.ClearSelection();
                    row.Selected = true;
                    dgvLop.CurrentCell = row.Cells[columnName];
                    FillFromCurrentRow();
                    break;
                }
            }
        }

        private void groupChucNang_Enter(object sender, EventArgs e) { }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}