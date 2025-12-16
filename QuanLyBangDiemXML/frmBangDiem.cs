using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyBangDiemXML
{
    public partial class frmBangDiem : Form
    {
        public frmBangDiem()
        {
            InitializeComponent();
        }

        // ================== 1) LOAD ==================
        private void frmBangDiem_Load(object sender, EventArgs e)
        {
            // Cấu hình Grid
            dgvBangDiem.AutoGenerateColumns = true;
            dgvBangDiem.ReadOnly = true;
            dgvBangDiem.AllowUserToAddRows = false;
            dgvBangDiem.AllowUserToDeleteRows = false;
            dgvBangDiem.MultiSelect = false;
            dgvBangDiem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBangDiem.Dock = DockStyle.Fill;

            if (txtID != null) txtID.Enabled = false;

            // Gắn sự kiện
            dgvBangDiem.SelectionChanged += dgvBangDiem_SelectionChanged;
            dgvBangDiem.CellClick += dgvBangDiem_CellClick;

            txtMaSV.KeyDown += (s, ev) => { if (ev.KeyCode == Keys.Enter) btnTimKiem_Click(s, ev); };
            if (cboMonHoc != null) cboMonHoc.KeyDown += (s, ev) => { if (ev.KeyCode == Keys.Enter) btnTimKiem_Click(s, ev); };

            LoadComboBoxMonHoc();

            // --- QUAN TRỌNG: GỌI PHÂN QUYỀN TRƯỚC KHI LOAD DATA ---
            // Để nó thiết lập Mã SV trước, rồi LoadData mới lấy đúng người
            PhanQuyen();
            LoadData();
        }

        // ================== 2) COMBOBOX MÔN HỌC ==================
        private void LoadComboBoxMonHoc()
        {
            if (cboMonHoc == null) return;
            try
            {
                using (var conn = new SqlConnection(Database.ConnectionString))
                {
                    conn.Open();
                    var da = new SqlDataAdapter("SELECT MaMH, TenMH FROM MonHoc ORDER BY TenMH", conn);
                    var dt = new DataTable();
                    da.Fill(dt);
                    cboMonHoc.DataSource = dt;
                    cboMonHoc.DisplayMember = "TenMH";
                    cboMonHoc.ValueMember = "MaMH";
                    cboMonHoc.SelectedIndex = -1;
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi load môn học: " + ex.Message); }
        }

        // ================== 3) PHÂN QUYỀN & BẢO MẬT (CODE MỚI) ==================
        private void PhanQuyen()
        {
            string role = (Session.VaiTro ?? "").Trim().ToUpper();
            string user = Session.UserName; // Đây là Mã Sinh Viên (nếu là SV)

            bool isTeacher = (role == "GV" || role == "GIAOVIEN" || role == "ADMIN");

            if (!isTeacher) // NẾU LÀ SINH VIÊN
            {
                // 1. Khóa các nút thêm/sửa/xóa
                if (btnThem != null) btnThem.Enabled = false;
                if (btnSua != null) btnSua.Enabled = false;
                if (btnXoa != null) btnXoa.Enabled = false;

                // 2. Khóa ô nhập điểm (chỉ xem)
                if (txtDiemCC != null) txtDiemCC.Enabled = false;
                if (txtDiemGK != null) txtDiemGK.Enabled = false;
                if (txtDiemCK != null) txtDiemCK.Enabled = false;

                // 3. --- QUAN TRỌNG NHẤT: KHÓA MÃ SINH VIÊN ---
                if (txtMaSV != null)
                {
                    txtMaSV.Text = user; // Tự điền Mã SV của người đang đăng nhập
                    txtMaSV.Enabled = false; // KHÓA LẠI KHÔNG CHO SỬA -> Không xem được của người khác
                }
            }
            else // NẾU LÀ GIẢNG VIÊN
            {
                // Mở hết các chức năng
                if (btnThem != null) btnThem.Enabled = true;
                if (btnSua != null) btnSua.Enabled = true;
                if (btnXoa != null) btnXoa.Enabled = true;

                if (txtDiemCC != null) txtDiemCC.Enabled = true;
                if (txtDiemGK != null) txtDiemGK.Enabled = true;
                if (txtDiemCK != null) txtDiemCK.Enabled = true;

                if (txtMaSV != null)
                {
                    txtMaSV.Enabled = true; // GV được phép nhập mã bất kỳ để tìm
                    // txtMaSV.Clear(); // (Tùy chọn) Xóa trắng để GV nhập
                }
            }
        }

        // ================== 4) LOAD DỮ LIỆU (ĐÃ SỬA SQL) ==================
        private void LoadData()
        {
            try
            {
                using (var conn = new SqlConnection(Database.ConnectionString))
                {
                    conn.Open();
                    string sql = @"
                        SELECT b.ID, b.MaSV, s.HoTen, b.MaMH, m.TenMH,
                               b.DiemCC, b.DiemGK, b.DiemCK, b.DiemTB, b.XepLoai
                        FROM BangDiem b
                        LEFT JOIN SinhVien s ON b.MaSV = s.MaSV
                        LEFT JOIN MonHoc   m ON b.MaMH = m.MaMH
                        WHERE 1=1 "; // Mẹo để dễ nối chuỗi

                    // --- BẢO MẬT DỮ LIỆU ---
                    // Nếu là Sinh viên, chỉ tải điểm của chính mình
                    string role = (Session.VaiTro ?? "").Trim().ToUpper();
                    if (role == "SV")
                    {
                        // Chỉ lấy dòng nào có MaSV trùng với tài khoản đang đăng nhập
                        sql += " AND b.MaSV = @CurrentUser ";
                    }

                    sql += " ORDER BY b.ID DESC";

                    var cmd = new SqlCommand(sql, conn);

                    // Truyền tham số nếu là SV
                    if (role == "SV")
                    {
                        cmd.Parameters.AddWithValue("@CurrentUser", Session.UserName ?? "");
                    }

                    var da = new SqlDataAdapter(cmd);
                    var dt = new DataTable();
                    da.Fill(dt);

                    dgvBangDiem.DataSource = dt;
                    if (dgvBangDiem.Columns["MaMH"] != null) dgvBangDiem.Columns["MaMH"].Visible = false;
                }
                AutoBindFirstRow();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        // ================== 5) TÌM KIẾM (AN TOÀN) ==================
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            // Lấy từ ô text (Lưu ý: Nếu là SV thì ô này đã bị khóa và điền sẵn mã của họ rồi -> An toàn)
            string qMaSV = txtMaSV.Text.Trim();
            string qMaMH = "";

            if (cboMonHoc.SelectedIndex != -1 && cboMonHoc.SelectedValue != null)
                qMaMH = cboMonHoc.SelectedValue.ToString();

            // Nếu trống trơn thì tải lại
            if (string.IsNullOrEmpty(qMaSV) && string.IsNullOrEmpty(qMaMH))
            {
                LoadData();
                return;
            }

            try
            {
                using (var conn = new SqlConnection(Database.ConnectionString))
                using (var cmd = new SqlCommand())
                {
                    conn.Open();
                    cmd.Connection = conn;

                    string sql = @"
                        SELECT b.ID, b.MaSV, s.HoTen, b.MaMH, m.TenMH, 
                               b.DiemCC, b.DiemGK, b.DiemCK, b.DiemTB, b.XepLoai
                        FROM BangDiem b
                        LEFT JOIN SinhVien s ON b.MaSV = s.MaSV
                        LEFT JOIN MonHoc   m ON b.MaMH = m.MaMH
                        WHERE 1=1";

                    // Logic tìm kiếm
                    if (!string.IsNullOrEmpty(qMaSV))
                    {
                        sql += " AND b.MaSV LIKE @MaSV";
                        cmd.Parameters.AddWithValue("@MaSV", "%" + qMaSV + "%");
                    }

                    if (!string.IsNullOrEmpty(qMaMH))
                    {
                        sql += " AND b.MaMH = @MaMH";
                        cmd.Parameters.AddWithValue("@MaMH", qMaMH);
                    }

                    // --- BẢO MẬT TÌM KIẾM ---
                    // Dù SV có tìm cách hack ô text, ta vẫn chặn ở tầng SQL cho chắc chắn
                    string role = (Session.VaiTro ?? "").Trim().ToUpper();
                    if (role == "SV")
                    {
                        // Buộc chỉ tìm trong phạm vi của user đó
                        sql += " AND b.MaSV = @CurrentUser";
                        cmd.Parameters.AddWithValue("@CurrentUser", Session.UserName ?? "");
                    }

                    cmd.CommandText = sql;
                    var da = new SqlDataAdapter(cmd);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvBangDiem.DataSource = dt;
                }

                if (dgvBangDiem.Rows.Count > 0) AutoBindFirstRow();
                else
                {
                    MessageBox.Show("Không tìm thấy kết quả.");
                    // Nếu là GV thì xóa trắng, nếu là SV thì vẫn giữ nguyên mã SV của họ
                    if ((Session.VaiTro ?? "") != "SV") XoaTrangNhap();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tìm kiếm: " + ex.Message); }
        }

        // ================== CÁC HÀM HỖ TRỢ KHÁC (GIỮ NGUYÊN) ==================

        private void XoaTrangNhap()
        {
            dgvBangDiem.SelectionChanged -= dgvBangDiem_SelectionChanged;
            try
            {
                if (txtID != null) txtID.Clear();

                // Nếu là GV mới được xóa mã SV để nhập người khác
                // Nếu là SV thì phải giữ nguyên mã của họ
                if ((Session.VaiTro ?? "").Trim().ToUpper() != "SV")
                {
                    txtMaSV.Clear();
                }

                if (cboMonHoc != null) cboMonHoc.SelectedIndex = -1;
                txtDiemCC.Clear(); txtDiemGK.Clear(); txtDiemCK.Clear();
                dgvBangDiem.ClearSelection(); dgvBangDiem.CurrentCell = null;

                if (txtMaSV.Enabled) txtMaSV.Focus();
            }
            finally { dgvBangDiem.SelectionChanged += dgvBangDiem_SelectionChanged; }
        }

        private double TinhDiemTB(double cc, double gk, double ck) => Math.Round(cc * 0.1 + gk * 0.3 + ck * 0.6, 2);
        private string XepLoai(double dtb)
        {
            if (dtb >= 8.5) return "Giỏi"; if (dtb >= 7.0) return "Khá";
            if (dtb >= 5.5) return "Trung bình"; if (dtb >= 4.0) return "Yếu"; return "Kém";
        }

        private bool LayDiemNhap(out string maSV, out string maMH, out double cc, out double gk, out double ck)
        {
            maSV = txtMaSV.Text.Trim(); maMH = ""; cc = gk = ck = 0;
            if (string.IsNullOrWhiteSpace(maSV)) { MessageBox.Show("Vui lòng nhập Mã SV."); return false; }
            if (cboMonHoc == null || cboMonHoc.SelectedIndex == -1 || cboMonHoc.SelectedValue == null) { MessageBox.Show("Vui lòng chọn Môn học."); return false; }
            maMH = cboMonHoc.SelectedValue.ToString();
            if (string.IsNullOrWhiteSpace(txtDiemCC.Text) || string.IsNullOrWhiteSpace(txtDiemGK.Text) || string.IsNullOrWhiteSpace(txtDiemCK.Text)) { MessageBox.Show("Nhập đủ điểm."); return false; }
            if (!double.TryParse(txtDiemCC.Text, out cc) || !double.TryParse(txtDiemGK.Text, out gk) || !double.TryParse(txtDiemCK.Text, out ck)) { MessageBox.Show("Điểm phải là số."); return false; }
            if (cc < 0 || cc > 10 || gk < 0 || gk > 10 || ck < 0 || ck > 10) { MessageBox.Show("Điểm 0-10."); return false; }
            return true;
        }

        private void BindCurrentRowToInputs()
        {
            if (dgvBangDiem.CurrentRow == null || dgvBangDiem.CurrentRow.Index < 0) return;
            try
            {
                var row = dgvBangDiem.CurrentRow;
                if (txtID != null) txtID.Text = row.Cells["ID"]?.Value?.ToString();

                // Binding Mã SV
                string cellMaSV = row.Cells["MaSV"]?.Value?.ToString();
                txtMaSV.Text = cellMaSV;

                if (cboMonHoc != null)
                {
                    if (row.Cells["MaMH"] != null && row.Cells["MaMH"].Value != null) cboMonHoc.SelectedValue = row.Cells["MaMH"].Value.ToString();
                    else if (row.Cells["TenMH"] != null) cboMonHoc.Text = row.Cells["TenMH"].Value?.ToString();
                }
                txtDiemCC.Text = row.Cells["DiemCC"]?.Value?.ToString();
                txtDiemGK.Text = row.Cells["DiemGK"]?.Value?.ToString();
                txtDiemCK.Text = row.Cells["DiemCK"]?.Value?.ToString();
            }
            catch { }
        }

        private void AutoBindFirstRow()
        {
            if (dgvBangDiem.Rows.Count > 0)
            {
                dgvBangDiem.ClearSelection(); dgvBangDiem.Rows[0].Selected = true;
                dgvBangDiem.CurrentCell = dgvBangDiem.Rows[0].Cells[0]; BindCurrentRowToInputs();
            }
            else XoaTrangNhap();
        }

        private void dgvBangDiem_SelectionChanged(object sender, EventArgs e) => BindCurrentRowToInputs();
        private void dgvBangDiem_CellClick(object sender, DataGridViewCellEventArgs e) => BindCurrentRowToInputs();

        // ====== THÊM - SỬA - XÓA (Giảng viên mới dùng được) ======
        private void btnThem_Click(object sender, EventArgs e)
        {
            if ((Session.VaiTro ?? "").ToUpper() == "SV") return;
            string maSV, maMH; double cc, gk, ck;
            if (!LayDiemNhap(out maSV, out maMH, out cc, out gk, out ck)) return;
            double dtb = TinhDiemTB(cc, gk, ck); string xl = XepLoai(dtb);
            try
            {
                using (var conn = new SqlConnection(Database.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT COUNT(*) FROM SinhVien WHERE MaSV=@M", conn))
                    {
                        cmd.Parameters.AddWithValue("@M", maSV); if ((int)cmd.ExecuteScalar() == 0) { MessageBox.Show("Mã SV không tồn tại"); return; }
                    }
                    using (var cmd = new SqlCommand("SELECT COUNT(*) FROM BangDiem WHERE MaSV=@S AND MaMH=@M", conn))
                    {
                        cmd.Parameters.AddWithValue("@S", maSV); cmd.Parameters.AddWithValue("@M", maMH);
                        if ((int)cmd.ExecuteScalar() > 0) { MessageBox.Show("Đã có điểm môn này"); return; }
                    }
                    using (var cmd = new SqlCommand("INSERT INTO BangDiem(MaSV,MaMH,DiemCC,DiemGK,DiemCK,DiemTB,XepLoai) VALUES(@S,@M,@CC,@GK,@CK,@TB,@XL)", conn))
                    {
                        cmd.Parameters.AddWithValue("@S", maSV); cmd.Parameters.AddWithValue("@M", maMH);
                        cmd.Parameters.AddWithValue("@CC", cc); cmd.Parameters.AddWithValue("@GK", gk); cmd.Parameters.AddWithValue("@CK", ck);
                        cmd.Parameters.AddWithValue("@TB", dtb); cmd.Parameters.AddWithValue("@XL", xl);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData(); MessageBox.Show("Thêm thành công");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if ((Session.VaiTro ?? "").ToUpper() == "SV") return;
            if (dgvBangDiem.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvBangDiem.CurrentRow.Cells["ID"].Value);
            string maSV, maMH; double cc, gk, ck;
            if (!LayDiemNhap(out maSV, out maMH, out cc, out gk, out ck)) return;
            double dtb = TinhDiemTB(cc, gk, ck); string xl = XepLoai(dtb);
            try
            {
                using (var conn = new SqlConnection(Database.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE BangDiem SET MaSV=@S, MaMH=@M, DiemCC=@CC, DiemGK=@GK, DiemCK=@CK, DiemTB=@TB, XepLoai=@XL WHERE ID=@ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", id);
                        cmd.Parameters.AddWithValue("@S", maSV); cmd.Parameters.AddWithValue("@M", maMH);
                        cmd.Parameters.AddWithValue("@CC", cc); cmd.Parameters.AddWithValue("@GK", gk); cmd.Parameters.AddWithValue("@CK", ck);
                        cmd.Parameters.AddWithValue("@TB", dtb); cmd.Parameters.AddWithValue("@XL", xl);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData(); MessageBox.Show("Sửa thành công");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if ((Session.VaiTro ?? "").ToUpper() == "SV") return;
            if (dgvBangDiem.CurrentRow == null) return;
            if (MessageBox.Show("Xóa điểm này?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.No) return;
            int id = Convert.ToInt32(dgvBangDiem.CurrentRow.Cells["ID"].Value);
            try
            {
                using (var conn = new SqlConnection(Database.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("DELETE FROM BangDiem WHERE ID=@ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", id); cmd.ExecuteNonQuery();
                    }
                }
                LoadData(); MessageBox.Show("Xóa thành công");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnLamMoi_Click(object sender, EventArgs e) => XoaTrangNhap();
        private void btnTaiLai_Click(object sender, EventArgs e) => LoadData();
        private void panel4_Paint(object sender, PaintEventArgs e) { }
    }
}