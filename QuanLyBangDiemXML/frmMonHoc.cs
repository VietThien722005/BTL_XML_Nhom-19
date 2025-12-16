using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBangDiemXML
{
    public partial class frmMonHoc : Form
    {
        public frmMonHoc()
        {
            InitializeComponent();

            // Cấu hình Grid
            dgvMonHoc.AutoGenerateColumns = true;
            dgvMonHoc.ReadOnly = true;
            dgvMonHoc.AllowUserToAddRows = false;
            dgvMonHoc.AllowUserToDeleteRows = false;
            dgvMonHoc.MultiSelect = false;
            dgvMonHoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMonHoc.Dock = DockStyle.Fill; // Lấp đầy khung

            // Cấu hình giới hạn nhập số
            nudSoTinChi.Minimum = 1; nudSoTinChi.Maximum = 10;
            nudSoTietLT.Minimum = 0; nudSoTietLT.Maximum = 300;
            nudSoTietTH.Minimum = 0; nudSoTietTH.Maximum = 300;

            // Sự kiện Enter để tìm nhanh
            txtMaMH.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) btnTimKiem_Click(s, e); };
            txtTenMH.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) btnTimKiem_Click(s, e); };

            // Sự kiện Grid
            dgvMonHoc.SelectionChanged += dgvMonHoc_SelectionChanged;
            dgvMonHoc.CellClick += (s, e) => FillFromCurrentRow();
        }

        private void frmMonHoc_Load(object sender, EventArgs e)
        {
            LoadData();

            // 1. PHÂN QUYỀN: Kiểm tra vai trò
            string role = (Session.VaiTro ?? "").Trim().ToUpper();
            bool isTeacher = (role == "GV" || role == "GIAOVIEN" || role == "ADMIN");

            // Nếu là Sinh viên -> Khóa các nút chức năng, chỉ để lại Tìm kiếm/Làm mới
            if (!isTeacher)
            {
                if (btnThem != null) btnThem.Enabled = false;
                if (btnSua != null) btnSua.Enabled = false;
                if (btnXoa != null) btnXoa.Enabled = false;
            }
        }

        // ====== LOAD DỮ LIỆU ======
        private void LoadData()
        {
            try
            {
                using (var conn = new SqlConnection(Database.ConnectionString))
                using (var da = new SqlDataAdapter(
                    "SELECT MaMH, TenMH, SoTinChi, SoTietLT, SoTietTH FROM MonHoc ORDER BY MaMH", conn))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvMonHoc.DataSource = dt;
                }

                if (dgvMonHoc.Rows.Count > 0)
                {
                    dgvMonHoc.ClearSelection();
                    dgvMonHoc.Rows[0].Selected = true;
                    dgvMonHoc.CurrentCell = dgvMonHoc.Rows[0].Cells[0];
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

        // ====== XÓA TRẮNG Ô NHẬP ======
        private void ClearInputs()
        {
            dgvMonHoc.SelectionChanged -= dgvMonHoc_SelectionChanged;
            try
            {
                dgvMonHoc.ClearSelection();
                dgvMonHoc.CurrentCell = null;

                txtMaMH.Clear();
                txtTenMH.Clear();
                nudSoTinChi.Value = 1; // Mặc định
                nudSoTietLT.Value = 0;
                nudSoTietTH.Value = 0;
                txtMaMH.Focus();
            }
            finally
            {
                dgvMonHoc.SelectionChanged += dgvMonHoc_SelectionChanged;
            }
        }

        // ====== ĐỔ DỮ LIỆU TỪ GRID LÊN INPUT ======
        private void FillFromCurrentRow()
        {
            if (dgvMonHoc.CurrentRow == null || dgvMonHoc.CurrentRow.Index < 0) return;

            var r = dgvMonHoc.CurrentRow;
            txtMaMH.Text = r.Cells["MaMH"].Value?.ToString();
            txtTenMH.Text = r.Cells["TenMH"].Value?.ToString();

            if (int.TryParse(r.Cells["SoTinChi"].Value?.ToString(), out int tc))
                nudSoTinChi.Value = Math.Max(nudSoTinChi.Minimum, Math.Min(nudSoTinChi.Maximum, tc));

            if (int.TryParse(r.Cells["SoTietLT"].Value?.ToString(), out int lt))
                nudSoTietLT.Value = Math.Max(nudSoTietLT.Minimum, Math.Min(nudSoTietLT.Maximum, lt));

            if (int.TryParse(r.Cells["SoTietTH"].Value?.ToString(), out int th))
                nudSoTietTH.Value = Math.Max(nudSoTietTH.Minimum, Math.Min(nudSoTietTH.Maximum, th));
        }

        private void dgvMonHoc_SelectionChanged(object sender, EventArgs e)
        {
            FillFromCurrentRow();
        }

        // ====== LẤY DỮ LIỆU NHẬP (Helper) ======
        private bool GetInput(out string ma, out string ten, out int tc, out int lt, out int th)
        {
            ma = txtMaMH.Text.Trim();
            ten = txtTenMH.Text.Trim();
            tc = (int)nudSoTinChi.Value;
            lt = (int)nudSoTietLT.Value;
            th = (int)nudSoTietTH.Value;

            if (string.IsNullOrWhiteSpace(ma) || string.IsNullOrWhiteSpace(ten))
            {
                MessageBox.Show("Vui lòng nhập Mã MH và Tên MH.");
                return false;
            }
            return true;
        }

        // ====== THÊM ======
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!GetInput(out string ma, out string ten, out int tc, out int lt, out int th)) return;

            try
            {
                using (var conn = new SqlConnection(Database.ConnectionString))
                {
                    conn.Open();

                    using (var chk = new SqlCommand("SELECT COUNT(*) FROM MonHoc WHERE MaMH=@Ma", conn))
                    {
                        chk.Parameters.AddWithValue("@Ma", ma);
                        if ((int)chk.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Mã môn học đã tồn tại.");
                            return;
                        }
                    }

                    using (var cmd = new SqlCommand(
                        @"INSERT INTO MonHoc (MaMH, TenMH, SoTinChi, SoTietLT, SoTietTH)
                          VALUES (@Ma, @Ten, @TC, @LT, @TH)", conn))
                    {
                        cmd.Parameters.AddWithValue("@Ma", ma);
                        cmd.Parameters.AddWithValue("@Ten", ten);
                        cmd.Parameters.AddWithValue("@TC", tc);
                        cmd.Parameters.AddWithValue("@LT", lt);
                        cmd.Parameters.AddWithValue("@TH", th);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadData();
                SelectRowByKey(ma);
                MessageBox.Show("Thêm môn học thành công!");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi thêm: " + ex.Message); }
        }

        // ====== SỬA ======
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvMonHoc.CurrentRow == null)
            {
                MessageBox.Show("Chọn dòng cần sửa.");
                return;
            }

            string maOld = dgvMonHoc.CurrentRow.Cells["MaMH"].Value?.ToString();
            if (!GetInput(out string maNew, out string ten, out int tc, out int lt, out int th)) return;

            try
            {
                using (var conn = new SqlConnection(Database.ConnectionString))
                {
                    conn.Open();

                    if (!string.Equals(maNew, maOld, StringComparison.OrdinalIgnoreCase))
                    {
                        using (var chk = new SqlCommand("SELECT COUNT(*) FROM MonHoc WHERE MaMH=@Ma", conn))
                        {
                            chk.Parameters.AddWithValue("@Ma", maNew);
                            if ((int)chk.ExecuteScalar() > 0)
                            {
                                MessageBox.Show("Mã MH mới đã tồn tại.");
                                return;
                            }
                        }
                    }

                    using (var cmd = new SqlCommand(
                        @"UPDATE MonHoc
                          SET MaMH=@MaNew, TenMH=@Ten, SoTinChi=@TC, SoTietLT=@LT, SoTietTH=@TH
                          WHERE MaMH=@MaOld", conn))
                    {
                        cmd.Parameters.AddWithValue("@MaNew", maNew);
                        cmd.Parameters.AddWithValue("@Ten", ten);
                        cmd.Parameters.AddWithValue("@TC", tc);
                        cmd.Parameters.AddWithValue("@LT", lt);
                        cmd.Parameters.AddWithValue("@TH", th);
                        cmd.Parameters.AddWithValue("@MaOld", maOld ?? "");
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadData();
                SelectRowByKey(maNew);
                MessageBox.Show("Cập nhật thành công!");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi sửa: " + ex.Message); }
        }

        // ====== XÓA ======
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvMonHoc.CurrentRow == null) return;

            string ma = dgvMonHoc.CurrentRow.Cells["MaMH"].Value?.ToString();
            if (MessageBox.Show($"Xóa môn {ma}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            try
            {
                using (var conn = new SqlConnection(Database.ConnectionString))
                using (var cmd = new SqlCommand("DELETE FROM MonHoc WHERE MaMH=@Ma", conn))
                {
                    cmd.Parameters.AddWithValue("@Ma", ma);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadData();
                ClearInputs();
                MessageBox.Show("Xóa thành công!");
            }
            catch (SqlException sx)
            {
                if (sx.Number == 547)
                    MessageBox.Show("Không thể xóa vì môn học này đang có điểm.");
                else
                    MessageBox.Show("Lỗi SQL: " + sx.Message);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi xóa: " + ex.Message); }
        }

        // ====== TÌM KIẾM NÂNG CAO ======
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string qMa = txtMaMH.Text.Trim();
            string qTen = txtTenMH.Text.Trim();

            // Lấy giá trị số
            int qTC = (int)nudSoTinChi.Value;
            int qLT = (int)nudSoTietLT.Value;
            int qTH = (int)nudSoTietTH.Value;

            // Nếu tất cả là mặc định -> Load lại toàn bộ
            if (string.IsNullOrEmpty(qMa) && string.IsNullOrEmpty(qTen) && qTC == 1 && qLT == 0 && qTH == 0)
            {
                LoadData();
                return;
            }

            try
            {
                using (var conn = new SqlConnection(Database.ConnectionString))
                using (var cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    string sql = "SELECT MaMH, TenMH, SoTinChi, SoTietLT, SoTietTH FROM MonHoc WHERE 1=1";

                    if (!string.IsNullOrEmpty(qMa))
                    {
                        sql += " AND MaMH LIKE @Ma";
                        cmd.Parameters.AddWithValue("@Ma", "%" + qMa + "%");
                    }
                    if (!string.IsNullOrEmpty(qTen))
                    {
                        sql += " AND TenMH LIKE @Ten";
                        cmd.Parameters.AddWithValue("@Ten", "%" + qTen + "%");
                    }

                    // --- LOGIC TÌM KIẾM SỐ THÔNG MINH ---
                    // Chỉ thêm điều kiện lọc nếu người dùng ĐÃ THAY ĐỔI giá trị khác mặc định
                    // (Nếu để mặc định 1 hoặc 0 thì coi như không quan tâm tiêu chí đó)

                    if (qTC > 1) // Nếu chọn Tín chỉ > 1 thì mới lọc
                    {
                        sql += " AND SoTinChi = @TC";
                        cmd.Parameters.AddWithValue("@TC", qTC);
                    }

                    if (qLT > 0) // Nếu chọn Tiết LT > 0 mới lọc
                    {
                        sql += " AND SoTietLT = @LT";
                        cmd.Parameters.AddWithValue("@LT", qLT);
                    }

                    if (qTH > 0) // Nếu chọn Tiết TH > 0 mới lọc
                    {
                        sql += " AND SoTietTH = @TH";
                        cmd.Parameters.AddWithValue("@TH", qTH);
                    }
                    // ------------------------------------

                    cmd.CommandText = sql;

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        dgvMonHoc.DataSource = dt;
                    }
                }

                if (dgvMonHoc.Rows.Count > 0)
                {
                    dgvMonHoc.ClearSelection();
                    dgvMonHoc.Rows[0].Selected = true;
                    dgvMonHoc.CurrentCell = dgvMonHoc.Rows[0].Cells[0];
                    FillFromCurrentRow();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy môn học nào phù hợp.");
                    ClearInputs();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tìm kiếm: " + ex.Message); }
        }

        private void SelectRowByKey(string maMH)
        {
            foreach (DataGridViewRow row in dgvMonHoc.Rows)
            {
                if (string.Equals(row.Cells["MaMH"].Value?.ToString(), maMH, StringComparison.OrdinalIgnoreCase))
                {
                    dgvMonHoc.ClearSelection();
                    row.Selected = true;
                    FillFromCurrentRow();
                    break;
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e) => ClearInputs();
        private void btnTaiLai_Click(object sender, EventArgs e) { LoadData(); ClearInputs(); }
        private void groupChucNang_Enter(object sender, EventArgs e) { }
    }
}