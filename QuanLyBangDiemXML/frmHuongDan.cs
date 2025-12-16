// ========================== frmHuongDan.cs ==========================
using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace QuanLyBangDiemXML
{
    public sealed class frmHuongDan : Form
    {
        // UI
        private TableLayoutPanel tlpRoot;
        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubTitle;

        private Panel panelCard;
        private TabControl tabs;
        private RichTextBox rtbTongQuan, rtbSinhVien, rtbBangDiem, rtbMonHoc, rtbBaoCao;

        private FlowLayoutPanel pnlButtons;
        private Button btnDong, btnLuuTxt;

        // Palette
        private readonly Color cPrimary = Color.FromArgb(13, 110, 253); // #0D6EFD
        private readonly Color cPrimaryHi = Color.FromArgb(66, 139, 255); // gradient
        private readonly Color cBody = Color.FromArgb(242, 246, 252);
        private readonly Color cCard = Color.White;
        private readonly Color cBorder = Color.FromArgb(230, 235, 240);
        private readonly Font fBase = new Font("Segoe UI", 10f);

        public frmHuongDan()
        {
            BuildForm();
            BuildLayout();
            BuildHeader();
            BuildCardAndTabs();
            BuildButtons();

            Load += FrmHuongDan_Load;
            Resize += (s, e) => pnlHeader.Invalidate();
        }

        private void BuildForm()
        {
            Text = "Hướng dẫn sử dụng";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = fBase;
            BackColor = cBody;
            ClientSize = new Size(920, 620);
        }

        private void BuildLayout()
        {
            tlpRoot = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(12),
                BackColor = cBody
            };
            tlpRoot.RowStyles.Clear();
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 110)); // Header cao hơn để không che chữ
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            Controls.Add(tlpRoot);
        }

        private void BuildHeader()
        {
            pnlHeader = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24, 16, 24, 22),
                BackColor = cCard
            };
            pnlHeader.Paint += DrawHeaderGradient;

            lblTitle = new Label
            {
                Text = "HƯỚNG DẪN SỬ DỤNG CHƯƠNG TRÌNH",
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 20f, FontStyle.Bold),
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 48,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0, 0, 0, 4)
            };

            lblSubTitle = new Label
            {
                Text = "Quản lý hồ sơ sinh viên • Bảng điểm • Môn học • Báo cáo/XSLT",
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 11f),
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 28,
                TextAlign = ContentAlignment.MiddleLeft
            };

            pnlHeader.Controls.Add(lblSubTitle);
            pnlHeader.Controls.Add(lblTitle);
            tlpRoot.Controls.Add(pnlHeader, 0, 0);
        }

        private void DrawHeaderGradient(object sender, PaintEventArgs e)
        {
            Rectangle r = pnlHeader.ClientRectangle;
            using (LinearGradientBrush lg = new LinearGradientBrush(r, cPrimary, cPrimaryHi, 0f))
            {
                e.Graphics.FillRectangle(lg, r);
            }
            using (Pen p = new Pen(cBorder))
            {
                e.Graphics.DrawLine(p, 0, r.Bottom - 1, r.Width, r.Bottom - 1);
            }
        }

        private void BuildCardAndTabs()
        {
            panelCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = cCard,
                Padding = new Padding(12),
                Margin = new Padding(0, 8, 0, 0)
            };
            panelCard.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, panelCard.ClientRectangle,
                    cBorder, 1, ButtonBorderStyle.Solid,
                    cBorder, 1, ButtonBorderStyle.Solid,
                    cBorder, 1, ButtonBorderStyle.Solid,
                    cBorder, 1, ButtonBorderStyle.Solid);
            };

            tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new Point(12, 6)
            };

            rtbTongQuan = CreateDocTab("Tổng quan");
            rtbSinhVien = CreateDocTab("Hồ sơ sinh viên");
            rtbBangDiem = CreateDocTab("Bảng điểm");
            rtbMonHoc = CreateDocTab("Môn học");
            rtbBaoCao = CreateDocTab("Báo cáo / Xuất file");

            panelCard.Controls.Add(tabs);
            tlpRoot.Controls.Add(panelCard, 0, 1);
        }

        private RichTextBox CreateDocTab(string title)
        {
            TabPage page = new TabPage(title);
            RichTextBox rtb = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                DetectUrls = true,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10f),
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            page.Controls.Add(rtb);
            tabs.TabPages.Add(page);
            return rtb;
        }

        private void BuildButtons()
        {
            pnlButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                BackColor = cBody,
                Padding = new Padding(0, 8, 0, 0)
            };

            btnDong = new Button
            {
                Text = "Đóng",
                BackColor = cPrimary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(120, 38),
                Margin = new Padding(8, 0, 0, 0)
            };
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.Click += (s, e) => Close();

            btnLuuTxt = new Button
            {
                Text = "Lưu hướng dẫn (.txt)",
                FlatStyle = FlatStyle.Flat,
                Size = new Size(190, 38),
                Margin = new Padding(8, 0, 0, 0)
            };
            btnLuuTxt.FlatAppearance.BorderColor = cBorder;
            btnLuuTxt.Click += BtnLuuTxt_Click;

            pnlButtons.Controls.Add(btnDong);
            pnlButtons.Controls.Add(btnLuuTxt);
            tlpRoot.Controls.Add(pnlButtons, 0, 2);

            CancelButton = btnDong;
        }

        private void FrmHuongDan_Load(object sender, EventArgs e)
        {
            rtbTongQuan.Text =
@"Mục đích:
• Quản lý hồ sơ sinh viên, điểm từng môn học và xuất báo cáo.
• Dữ liệu lưu SQL Server, hỗ trợ sao lưu XML + XSLT → HTML.

Điều hướng:
• Hệ thống → Đăng xuất / Thoát.
• Quản lý → Sinh viên / Bảng điểm / Môn học / Lớp.
• Báo cáo → Thống kê / Xuất báo cáo.";

            rtbSinhVien.Text =
@"Hồ sơ sinh viên:
1) Thêm / Sửa / Xóa sinh viên.
2) Tìm theo Mã SV hoặc Họ tên.
3) Chọn dòng trong lưới để tự đổ lên ô nhập.
4) Lớp có thể lấy từ bảng Lớp (ComboBox).";

            rtbBangDiem.Text =
@"Bảng điểm:
1) Nhập Mã SV, chọn Môn học (ComboBox từ bảng MonHoc).
2) Nhập điểm CC/GK/CK (0–10) → hệ thống tự tính Điểm TB & Xếp loại.
3) Chống trùng Mã SV + Mã Môn.
4) Tìm theo Mã SV hoặc Môn học.";

            rtbMonHoc.Text =
@"Môn học:
1) Quản lý danh sách môn, số tín chỉ, số tiết LT/TH.
2) Dùng MaMH làm khóa; TenMH hiển thị ở ComboBox của Bảng điểm.";

            rtbBaoCao.Text =
@"Báo cáo / Xuất file:
1) Dữ liệu SQL → XML (BangDiem.xml) theo schema đơn giản.
2) Dùng BangDiem.xslt (XSLT 1.0) để biến đổi → HTML (BaoCaoBangDiem.html).
3) Nếu cần tham số ngày in, truyền từ C# qua XsltArgumentList.";
        }

        private void BtnLuuTxt_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < tabs.TabPages.Count; i++)
            {
                TabPage p = tabs.TabPages[i];
                sb.AppendLine("=== " + p.Text + " ===");
                RichTextBox rtb = p.Controls[0] as RichTextBox;
                if (rtb != null) sb.AppendLine(rtb.Text);
                sb.AppendLine();
            }

            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Text Files (*.txt)|*.txt", FileName = "HuongDanSuDung.txt" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Đã lưu hướng dẫn.");
                }
            }
        }
    }
}
