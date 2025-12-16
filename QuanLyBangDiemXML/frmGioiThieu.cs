using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace QuanLyBangDiemXML
{
    public sealed class frmGioiThieu : Form
    {
        private Panel pnlHeader;
        private Label lblTitle, lblSubtitle;
        private PictureBox picLogo;
        private Label lblInfoTitle;
        private Panel pnlContent;
        private Label lblGV, lblNhom, lblThanhVienHeader, lblThanhVienList;
        private Button btnClose;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // frmGioiThieu
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "frmGioiThieu";
            this.Load += new System.EventHandler(this.frmGioiThieu_Load);
            this.ResumeLayout(false);

        }

        private void frmGioiThieu_Load(object sender, EventArgs e)
        {

        }

        public frmGioiThieu()
        {
            this.Text = "Giới thiệu phần mềm";
            this.Size = new Size(700, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            InitializeUI();
        }

        private void InitializeUI()
        {
            // --- 1. Header Gradient ---
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.FromArgb(0, 120, 215)
            };
            pnlHeader.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(pnlHeader.ClientRectangle,
                                                   Color.FromArgb(0, 120, 215),
                                                   Color.FromArgb(0, 80, 160),
                                                   45F))
                {
                    e.Graphics.FillRectangle(brush, pnlHeader.ClientRectangle);
                }
            };
            this.Controls.Add(pnlHeader);

            lblTitle = new Label
            {
                Text = "QUẢN LÝ ĐIỂM SINH VIÊN",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(20, 20)
            };
            pnlHeader.Controls.Add(lblTitle);

            lblSubtitle = new Label
            {
                Text = "Đồ án môn học: Công nghệ XML",
                ForeColor = Color.FromArgb(220, 220, 220),
                Font = new Font("Segoe UI", 12F, FontStyle.Italic),
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(22, 60)
            };
            pnlHeader.Controls.Add(lblSubtitle);

            // --- 2. Logo ---
            picLogo = new PictureBox
            {
                Size = new Size(180, 180),
                Location = new Point(30, 140),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.WhiteSmoke
            };
            try
            {
                string path = Path.Combine(Application.StartupPath, "logo.png");
                if (File.Exists(path)) picLogo.Image = Image.FromFile(path);
                else picLogo.Paint += (s, e) =>
                {
                    e.Graphics.DrawString("LOGO", new Font("Arial", 20, FontStyle.Bold), Brushes.Gray, 40, 70);
                };
            }
            catch { }
            this.Controls.Add(picLogo);

            // --- 3. Nội dung thông tin ---
            pnlContent = new Panel
            {
                Location = new Point(240, 140),
                Size = new Size(420, 250),
                BackColor = Color.White
            };
            this.Controls.Add(pnlContent);

            lblInfoTitle = new Label
            {
                Text = "THÔNG TIN THỰC HIỆN",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 120, 215),
                AutoSize = true,
                Location = new Point(0, 0)
            };
            pnlContent.Controls.Add(lblInfoTitle);

            Label lblLine = new Label
            {
                AutoSize = false,
                Height = 2,
                Width = 400,
                BackColor = Color.LightGray,
                Location = new Point(0, 35)
            };
            pnlContent.Controls.Add(lblLine);

            int y = 50;

            // ==============================================================
            // SỬA TÊN Ở ĐÂY - ĐÃ ĐIỀN CỨNG THÔNG TIN CỦA BẠN
            // ==============================================================

            lblGV = CreateInfoLabel("Giảng viên hướng dẫn:", "Thầy Ngô Lê Quân", y, true);
            pnlContent.Controls.Add(lblGV);

            y += 50;
            lblNhom = CreateInfoLabel("Nhóm thực hiện:", "Nhóm 19", y);
            pnlContent.Controls.Add(lblNhom);

            y += 50;
            lblThanhVienHeader = new Label
            {
                Text = "Thành viên nhóm:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(0, y)
            };
            pnlContent.Controls.Add(lblThanhVienHeader);

            lblThanhVienList = new Label
            {
                // Điền tên thành viên vào đây
                Text = "1. Phan Huỳnh Viết Thiện\n2. Hồ Thành Tài \n3.Phạm Thị Nhật Kiều",
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(20, y + 25)
            };
            pnlContent.Controls.Add(lblThanhVienList);
            // ==============================================================

            // --- 4. Nút Đóng ---
            btnClose = new Button
            {
                Text = "Đóng",
                Size = new Size(120, 40),
                Location = new Point(540, 390),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
            this.CancelButton = btnClose;
        }

        private Label CreateInfoLabel(string title, string content, int y, bool highlight = false)
        {
            Label lbl = new Label
            {
                AutoSize = true,
                Location = new Point(0, y),
                Text = title + "\n" + content,
                Font = new Font("Segoe UI", 11F, FontStyle.Regular)
            };

            if (highlight) lbl.ForeColor = Color.DarkBlue;
            return lbl;
        }

        // Giữ lại hàm này để tránh lỗi ở frmMain (dù không dùng đến nữa)
        public void SetInfo(string giangVien, string nhom, string thanhVien)
        {
        }
    }
}