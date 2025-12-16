using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml.Linq;

namespace QuanLyBangDiemXML
{
    public partial class frmThongKe : Form
    {
        private string pathXml = Path.Combine(Application.StartupPath, "BangDiem.xml");

        public frmThongKe()
        {
            InitializeComponent();
            this.AutoScroll = false;
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            // Cấu hình Form để hiển thị đẹp, không bị lệch
            this.ControlBox = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Normal;
            this.Dock = DockStyle.Fill;

            // Cấu hình Chart (nếu có) để không bị tự động phóng to sai lệch
            if (chartThongKe != null)
            {
                chartThongKe.Dock = DockStyle.None;
                chartThongKe.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            }

            // Load dữ liệu
            if (File.Exists(pathXml)) ThongKe(pathXml);
            else XoaHienThi();
        }

        private void btnChonXml_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "XML Files (*.xml)|*.xml" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pathXml = ofd.FileName;
                    ThongKe(pathXml);
                }
            }
        }

        private void ThongKe(string path)
        {
            try
            {
                if (!File.Exists(path)) { XoaHienThi(); return; }

                // 1. Đọc dữ liệu từ XML
                XDocument doc = XDocument.Load(path);
                var list = doc.Root?.Elements("SinhVien")
                               .Select(x => (string)x.Element("XepLoai"))
                               .Where(x => !string.IsNullOrWhiteSpace(x))
                               .Select(x => x.Trim())
                               .ToList() ?? new System.Collections.Generic.List<string>();

                // 2. Tính toán số lượng
                int tongSV = list.Count; // Tổng số sinh viên
                int gioi = list.Count(x => x.Equals("Giỏi", StringComparison.OrdinalIgnoreCase) || x.Equals("Xuất sắc", StringComparison.OrdinalIgnoreCase));
                int kha = list.Count(x => x.Equals("Khá", StringComparison.OrdinalIgnoreCase));
                int tb = list.Count(x => x.Equals("Trung bình", StringComparison.OrdinalIgnoreCase));
                // Gom Yếu và Kém lại hoặc tách riêng tùy nhu cầu (ở đây mình tách riêng theo code cũ của bạn)
                int yeu = list.Count(x => x.Equals("Yếu", StringComparison.OrdinalIgnoreCase));
                int kem = list.Count(x => x.Equals("Kém", StringComparison.OrdinalIgnoreCase));

                // 3. Hiển thị lên các TextBox (Kiểm tra null để tránh lỗi)
                if (txtGioi != null) txtGioi.Text = gioi.ToString();
                if (txtKha != null) txtKha.Text = kha.ToString();
                if (txtTrungBinh != null) txtTrungBinh.Text = tb.ToString();
                if (txtYeu != null) txtYeu.Text = yeu.ToString();
                if (txtKem != null) txtKem.Text = kem.ToString();

                // Hiển thị Tổng số SV (Cần tạo TextBox tên txtTongSV bên Design)
                Control txtTong = this.Controls.Find("txtTongSV", true).FirstOrDefault();
                if (txtTong != null) txtTong.Text = tongSV.ToString();

                // 4. Vẽ Biểu đồ Tròn
                if (chartThongKe == null) return;

                chartThongKe.Series.Clear();
                chartThongKe.ChartAreas.Clear();
                chartThongKe.Titles.Clear();
                chartThongKe.Legends.Clear(); // Xóa chú thích cũ

                // Tạo vùng vẽ
                ChartArea ca = new ChartArea("MainArea");
                ca.BackColor = Color.Transparent; // Nền trong suốt cho đẹp
                chartThongKe.ChartAreas.Add(ca);

                // Tạo Series (Dữ liệu)
                Series s = new Series("XepLoai");
                s.ChartType = SeriesChartType.Pie; // Biểu đồ tròn

                // --- QUAN TRỌNG: Cấu hình hiển thị % ---
                s.Label = "#PERCENT{P1}"; // Hiển thị % (P1 là 1 số lẻ thập phân)
                s.LegendText = "#VALX";   // Hiển thị Tên (Giỏi, Khá...) ở chú thích bên cạnh

                // Thêm dữ liệu vào biểu đồ (Chỉ thêm cái nào > 0 để đỡ rối)
                if (gioi > 0) s.Points.AddXY("Giỏi", gioi);
                if (kha > 0) s.Points.AddXY("Khá", kha);
                if (tb > 0) s.Points.AddXY("Trung bình", tb);
                if (yeu > 0) s.Points.AddXY("Yếu", yeu);
                if (kem > 0) s.Points.AddXY("Kém", kem);

                chartThongKe.Series.Add(s);

                // Thêm Tiêu đề
                Title title = new Title("TỶ LỆ XẾP LOẠI HỌC TẬP");
                title.Font = new Font("Arial", 12, FontStyle.Bold);
                chartThongKe.Titles.Add(title);

                // Thêm Chú thích (Legend)
                Legend lg = new Legend("Legend1");
                lg.Docking = Docking.Right; // Nằm bên phải
                lg.Alignment = StringAlignment.Center;
                chartThongKe.Legends.Add(lg);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
                XoaHienThi();
            }
        }

        private void XoaHienThi()
        {
            if (txtGioi != null) txtGioi.Text = "0";
            if (txtKha != null) txtKha.Text = "0";
            if (txtTrungBinh != null) txtTrungBinh.Text = "0";
            if (txtYeu != null) txtYeu.Text = "0";
            if (txtKem != null) txtKem.Text = "0";

            Control txtTong = this.Controls.Find("txtTongSV", true).FirstOrDefault();
            if (txtTong != null) txtTong.Text = "0";

            if (chartThongKe != null)
            {
                chartThongKe.Series.Clear();
                chartThongKe.Titles.Clear();
                chartThongKe.Legends.Clear();
            }
        }

        private void chartThongKe_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
    }
}