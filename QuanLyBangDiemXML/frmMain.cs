using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq; // Cần thiết để dùng GroupBy
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Linq;

namespace QuanLyBangDiemXML
{
    public partial class frmMain : Form
    {
        private Form _currentChild;

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // 1. Cấu hình form cha
            IsMdiContainer = true;
            WindowState = FormWindowState.Normal;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1000, 700);

            // Lấy vai trò và tên người dùng
            string userName = Session.UserName ?? "user";
            string role = (Session.VaiTro ?? "").Trim().ToUpper();

            Text = "Hệ thống quản lý bảng điểm - " + userName + " (" + role + ")";

            // 2. PHÂN QUYỀN MENU
            if (role == "SV")
            {
                if (mnuThongKe != null) mnuThongKe.Visible = false;
                if (mnuBaoCao != null) mnuBaoCao.Visible = false;
            }

            // 3. Sự kiện khi form con active
            MdiChildActivate += (s, ev) =>
            {
                if (ActiveMdiChild != null && ActiveMdiChild.WindowState != FormWindowState.Maximized)
                    ActiveMdiChild.WindowState = FormWindowState.Maximized;
            };
        }

        // ====== LOGIC QUẢN LÝ FORM CON ======
        private void ShowSingleChild<T>(Action<T> configure = null) where T : Form, new()
        {
            if (pnlDashboard != null) pnlDashboard.Visible = false;

            if (_currentChild is T)
            {
                _currentChild.Activate();
                if (_currentChild.WindowState != FormWindowState.Maximized)
                    _currentChild.WindowState = FormWindowState.Maximized;
                return;
            }

            T fNew = new T();
            fNew.MdiParent = this;
            fNew.WindowState = FormWindowState.Maximized;
            if (configure != null) configure(fNew);

            fNew.FormClosed += (s, ev) =>
            {
                this.BeginInvoke(new Action(() =>
                {
                    if (this.MdiChildren.Length == 0 && pnlDashboard != null)
                    {
                        pnlDashboard.Visible = true;
                    }
                }));
            };

            fNew.Show();

            if (_currentChild != null && !_currentChild.IsDisposed)
            {
                _currentChild.Close();
            }

            _currentChild = fNew;
        }

        // ====== SỰ KIỆN NÚT TRÊN DASHBOARD ======
        private void btnGoToLop_Click(object sender, EventArgs e) => ShowSingleChild<frmLop>();
        private void btnGoToSV_Click(object sender, EventArgs e) => ShowSingleChild<frmHoSoSV>();
        private void btnGoToMonHoc_Click(object sender, EventArgs e) => ShowSingleChild<frmMonHoc>();
        private void btnGoToDiem_CLick(object sender, EventArgs e) => ShowSingleChild<frmBangDiem>();

        // ====== MENU HỆ THỐNG ======
        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            Session.UserName = null;
            Session.VaiTro = null;
            Close();
        }
        private void mnuThoat_Click(object sender, EventArgs e) => Application.Exit();

        // ====== MENU QUẢN LÝ ======
        private void mnuHoSoSV_Click(object sender, EventArgs e) => ShowSingleChild<frmHoSoSV>();
        private void mnuBangDiem_Click(object sender, EventArgs e) => ShowSingleChild<frmBangDiem>();
        private void mnuMonHoc_Click(object sender, EventArgs e) => ShowSingleChild<frmMonHoc>();
        private void mnuLop_Click(object sender, EventArgs e) => ShowSingleChild<frmLop>();

        // ====== MENU BÁO CÁO ======
        private void mnuThongKe_Click(object sender, EventArgs e) => ShowSingleChild<frmThongKe>();
        private void mnuBaoCao_Click(object sender, EventArgs e) => ShowSingleChild<frmBaoCao>();

        // ====== MENU TRỢ GIÚP ======
        private void mnuHuongDanSuDung_Click(object sender, EventArgs e)
        {
            using (var f = new frmHuongDan()) f.ShowDialog(this);
        }
        private void mnuThongTinPhanMem_Click(object sender, EventArgs e)
        {
            using (var f = new frmGioiThieu()) f.ShowDialog(this);
        }

        // ========================================================
        // ====== KHU VỰC XỬ LÝ XUẤT XML THEO TỪNG MÔN HỌC ======
        // ========================================================

        // 1. Hàm hỗ trợ: Chuyển tiếng Việt có dấu thành không dấu (Để đặt tên file)
        private string ConvertToUnSign(string s)
        {
            Regex regex = new Regex("\\p{IsCombiningDiacriticalMarks}+");
            string temp = s.Normalize(NormalizationForm.FormD);
            string unsigned = regex.Replace(temp, String.Empty).Replace('\u0111', 'd').Replace('\u0110', 'D');
            // Chỉ giữ lại chữ cái và số
            return Regex.Replace(unsigned, @"[^0-9a-zA-Z]+", "");
        }

        // 2. Hàm chính: Tách dữ liệu và xuất nhiều file XML
        private void ExportTachFileTheoMon()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Database.ConnectionString))
                {
                    conn.Open();

                    // Lấy dữ liệu đầy đủ từ các bảng liên kết
                    string sql = @"
                        SELECT b.MaSV, sv.HoTen, lp.TenLop, mh.TenMH, 
                               b.DiemTB, b.XepLoai
                        FROM BangDiem b
                        JOIN SinhVien sv ON sv.MaSV = b.MaSV
                        JOIN MonHoc mh ON mh.MaMH = b.MaMH
                        JOIN Lop lp ON lp.MaLop = sv.MaLop";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Chưa có dữ liệu để xuất!");
                        return;
                    }

                    // Gom nhóm theo Tên Môn Học (Group By)
                    var nhomMonHoc = dt.AsEnumerable()
                        .GroupBy(row => row["TenMH"].ToString());

                    int count = 0;
                    // Duyệt qua từng môn và xuất file
                    foreach (var mon in nhomMonHoc)
                    {
                        string tenMon = mon.Key; // Tên môn (Ví dụ: Cơ sở dữ liệu)
                        string safeName = ConvertToUnSign(tenMon); // Tên file (CoSoDuLieu)
                        string fileName = $"BangDiem_{safeName}.xml";
                        string savePath = Application.StartupPath + "\\" + fileName;

                        // Tạo cấu trúc XML (Phẳng - Mỗi dòng là 1 sinh viên)
                        XDocument doc = new XDocument(
                            new XDeclaration("1.0", "utf-8", "yes"),
                            new XElement("BangDiem",
                                new XAttribute("MonHoc", tenMon), // Thuộc tính ghi tên môn
                                mon.Select(r => new XElement("SinhVien",
                                    new XElement("MaSV", r["MaSV"]),
                                    new XElement("HoTen", r["HoTen"]),
                                    new XElement("Lop", r["TenLop"]),
                                    new XElement("MonHoc", r["TenMH"]),
                                    new XElement("DiemTB", r["DiemTB"]),
                                    new XElement("XepLoai", r["XepLoai"])
                                ))
                            )
                        );

                        doc.Save(savePath);
                        count++;
                    }

                    MessageBox.Show($"Đã xuất thành công {count} file XML theo từng môn vào thư mục Debug!", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // 3. Sự kiện Click nút Sao Lưu
        private void mnuSaoLuuXml_Click(object sender, EventArgs e)
        {
            // Gọi hàm xuất tự động
            ExportTachFileTheoMon();
        }

        // Các hàm rỗng do Designer tạo ra (Giữ nguyên)
        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e) { }
        private void panel3_Paint(object sender, PaintEventArgs e) { }
        private void label14_Click(object sender, EventArgs e) { }
    }
}