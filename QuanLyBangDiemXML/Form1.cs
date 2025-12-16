using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace QuanLyBangDiemXML
{
    public partial class frmDangNhap : Form
    {
        // Nên dùng Path.Combine để tránh lỗi đường dẫn trên các máy khác nhau
        private string pathTaiKhoan = Path.Combine(Application.StartupPath, "TaiKhoan.xml");

        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            // 1. Cấu hình ComboBox
            cboVaiTro.Items.Clear();
            cboVaiTro.Items.Add("GV");
            cboVaiTro.Items.Add("SV");
            cboVaiTro.SelectedIndex = 1; // Mặc định chọn SV

            // 2. Ẩn mật khẩu (Thay bằng dấu *)
            txtPass.UseSystemPasswordChar = false;
            txtPass.PasswordChar = '*';

            // 3. Tạo file nếu chưa có
            KhoiTaoFileTaiKhoanMacDinh();
        }

        private void KhoiTaoFileTaiKhoanMacDinh()
        {
            if (!File.Exists(pathTaiKhoan))
            {
                XDocument doc = new XDocument(
                    new XElement("TaiKhoans",
                        new XElement("TaiKhoan",
                            new XElement("UserName", "admin"),
                            new XElement("Password", "123"),
                            new XElement("VaiTro", "GV")
                        ),
                        new XElement("TaiKhoan",
                            new XElement("UserName", "sv01"),
                            new XElement("Password", "123"),
                            new XElement("VaiTro", "SV")
                        )
                    )
                );
                doc.Save(pathTaiKhoan);
            }
        }

        // ====== XỬ LÝ ĐĂNG NHẬP (QUAN TRỌNG NHẤT) ======
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Nhập đầy đủ tài khoản và mật khẩu.");
                return;
            }

            if (!File.Exists(pathTaiKhoan))
            {
                MessageBox.Show("Không tìm thấy file TaiKhoan.xml.");
                return;
            }

            try
            {
                XDocument doc = XDocument.Load(pathTaiKhoan);

                // Tìm tài khoản (Không phân biệt hoa thường ở tên đăng nhập)
                var tk = doc.Root.Elements("TaiKhoan")
                    .FirstOrDefault(x =>
                        ((string)x.Element("UserName")).Equals(user, StringComparison.OrdinalIgnoreCase) &&
                        (string)x.Element("Password") == pass);

                if (tk == null)
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu.");
                    return;
                }

                // --- SỬA LỖI ĐỒNG BỘ Ở ĐÂY ---
                string vaitroRaw = (string)tk.Element("VaiTro");

                // 1. Cắt khoảng trắng thừa (Trim)
                // 2. Đổi thành chữ hoa (ToUpper) để "sv" thành "SV"
                Session.VaiTro = (vaitroRaw ?? "").Trim().ToUpper();
                Session.UserName = user;
                // -----------------------------

                // Debug: Hiện thông báo để bạn kiểm tra xem nó lấy đúng chưa (Xong thì xóa dòng này)
                // MessageBox.Show("Đăng nhập thành công! Vai trò hệ thống nhận diện: [" + Session.VaiTro + "]");

                this.Hide();
                frmMain f = new frmMain();
                f.ShowDialog();
                this.Show();
                txtPass.Clear(); // Xóa mật khẩu khi quay lại
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng nhập: " + ex.Message);
            }
        }

        // ====== XỬ LÝ ĐĂNG KÝ ======
        private void btnDangKy_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text.Trim();

            // Lấy vai trò từ Combo, nếu chưa chọn thì mặc định là SV
            string vaitro = cboVaiTro.SelectedItem?.ToString() ?? "SV";

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Nhập đầy đủ tài khoản và mật khẩu.");
                return;
            }

            try
            {
                XDocument doc;
                if (File.Exists(pathTaiKhoan)) doc = XDocument.Load(pathTaiKhoan);
                else doc = new XDocument(new XElement("TaiKhoans"));

                bool tonTai = doc.Root.Elements("TaiKhoan")
                    .Any(x => ((string)x.Element("UserName")).Equals(user, StringComparison.OrdinalIgnoreCase));

                if (tonTai)
                {
                    MessageBox.Show("Tài khoản đã tồn tại.");
                    return;
                }

                XElement newTk = new XElement("TaiKhoan",
                    new XElement("UserName", user),
                    new XElement("Password", pass),
                    // Lưu vai trò chuẩn (Viết hoa, không dấu cách)
                    new XElement("VaiTro", vaitro.Trim().ToUpper())
                );

                doc.Root.Add(newTk);
                doc.Save(pathTaiKhoan);

                MessageBox.Show("Đăng ký thành công.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng ký: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtPass_TextChanged(object sender, EventArgs e) { }
    }
}