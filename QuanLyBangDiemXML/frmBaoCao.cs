using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Xsl;

namespace QuanLyBangDiemXML
{
    public partial class frmBaoCao : Form
    {
        // Đường dẫn file (đặt cạnh file .exe)
        private string pathXml = Path.Combine(Application.StartupPath, "BangDiem.xml");
        private string pathXslt = Path.Combine(Application.StartupPath, "BangDiem.xslt");
        private string pathHtml = Path.Combine(Application.StartupPath, "BaoCaoBangDiem.html");

        public frmBaoCao()
        {
            InitializeComponent();

            // Chỉ giữ lại cài đặt ẩn lỗi script, KHÔNG can thiệp Dock hay Size bằng code nữa
            if (webBrowser1 != null)
            {
                webBrowser1.ScriptErrorsSuppressed = true;
            }
        }

        private void frmBaoCao_Load(object sender, EventArgs e)
        {
            // Đã xóa hàm CanGiuaHaiNut() để giao diện giữ nguyên như bạn thiết kế

            // 1. Tạm thời ĐÓNG dòng này lại (Thêm // ở đầu). 
            // Lý do: Để chương trình không tự động lấy dữ liệu cũ từ SQL đè lên file XML mẫu bạn vừa tạo.
            // TaoDuLieuXML_Tu_SQL(); 

            // 2. Tạo XSLT mặc định nếu thiếu (Bạn có thể giữ hoặc đóng lại nếu đã có file chuẩn)
            WriteDefaultXsltIfMissing();

            // 3. Chỉ thực hiện hiển thị file BangDiem.xml đang có sẵn trong thư mục Debug
            XuatVaHienThi(false);
        }

        // --------- Nút: Xuất báo cáo (Mở trình duyệt) ----------
        private void btnXuatBaoCao_Click(object sender, EventArgs e)
        {
            TaoDuLieuXML_Tu_SQL();
            XuatVaHienThi(true);   // true = mở trình duyệt ngoài (Chrome/Edge)
        }

        // --------- Nút: Chọn XML sẵn có ----------
        private void btnChonXml_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pathXml = ofd.FileName;
                    XuatVaHienThi(false);
                }
            }
        }

        // ====================== (1) SQL -> XML ======================
        private void TaoDuLieuXML_Tu_SQL()
        {
            try
            {
                using (var conn = new SqlConnection(Database.ConnectionString))
                {
                    conn.Open();

                    // Tự dò schema để lấy MonHoc và Lop phù hợp
                    bool hasBD_MaMH = CoCot(conn, "BangDiem", "MaMH");
                    bool hasBD_Mon = CoCot(conn, "BangDiem", "MonHoc");
                    bool hasSV_Lop = CoCot(conn, "SinhVien", "Lop");
                    bool hasSV_MaLop = CoCot(conn, "SinhVien", "MaLop");
                    bool hasLop_Ten = CoCot(conn, "Lop", "TenLop");
                    bool hasMH_Ten = CoCot(conn, "MonHoc", "TenMH");

                    string selMonHoc = "N'' AS MonHoc";
                    string joinMon = "";
                    if (hasBD_MaMH && hasMH_Ten)
                    {
                        selMonHoc = "ISNULL(mh.TenMH, N'') AS MonHoc";
                        joinMon = "LEFT JOIN MonHoc mh ON mh.MaMH = b.MaMH";
                    }
                    else if (hasBD_Mon)
                    {
                        selMonHoc = "b.MonHoc AS MonHoc";
                    }

                    string selLop = "N'' AS Lop";
                    string joinLop = "";
                    if (hasSV_Lop)
                    {
                        selLop = "sv.Lop AS Lop";
                    }
                    else if (hasSV_MaLop)
                    {
                        if (hasLop_Ten)
                        {
                            selLop = "ISNULL(lp.TenLop, sv.MaLop) AS Lop";
                            joinLop = "LEFT JOIN Lop lp ON lp.MaLop = sv.MaLop";
                        }
                        else
                        {
                            selLop = "sv.MaLop AS Lop";
                        }
                    }

                    string sql = string.Format(@"
                        SELECT  sv.MaSV,
                                sv.HoTen,
                                {0},
                                {1},
                                b.DiemTB,
                                b.XepLoai
                        FROM BangDiem b
                        JOIN SinhVien sv ON sv.MaSV = b.MaSV
                        {2}
                        {3}
                        ORDER BY sv.MaSV, b.ID", selLop, selMonHoc, joinMon, joinLop);

                    using (var da = new SqlDataAdapter(sql, conn))
                    {
                        var dt = new DataTable("SinhVien");
                        da.Fill(dt);

                        var ds = new DataSet("BangDiem");
                        ds.Tables.Add(dt);

                        // Ghi XML UTF-8 (không BOM)
                        var settings = new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true };
                        using (var writer = XmlWriter.Create(pathXml, settings))
                        {
                            ds.WriteXml(writer, XmlWriteMode.IgnoreSchema);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy dữ liệu SQL: " + ex.Message);
            }
        }

        // Kiểm tra cột tồn tại (dùng tham số để an toàn)
        private bool CoCot(SqlConnection conn, string tenBang, string tenCot)
        {
            using (var cmd = new SqlCommand(
                "SELECT CASE WHEN EXISTS(SELECT 1 FROM sys.columns WHERE name=@c AND object_id=OBJECT_ID(@t)) THEN 1 ELSE 0 END", conn))
            {
                cmd.Parameters.AddWithValue("@c", tenCot);
                cmd.Parameters.AddWithValue("@t", "dbo." + tenBang);
                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            }
        }

        // ====================== (2) XSLT -> HTML + PREVIEW ======================
        private void XuatVaHienThi(bool moTrinhDuyet)
        {
            if (!File.Exists(pathXml))
            {
                // Nếu chưa có file XML thì không báo lỗi ngay mà bỏ qua (tránh lỗi khi form mới load)
                if (moTrinhDuyet) MessageBox.Show("Chưa có file BangDiem.xml để xuất.");
                return;
            }
            if (!File.Exists(pathXslt))
            {
                MessageBox.Show("Thiếu file BangDiem.xslt.");
                return;
            }

            try
            {
                // Tham số ngày in cho XSLT 1.0
                var args = new XsltArgumentList();
                args.AddParam("NgayIn", "", DateTime.Now.ToString("dd/MM/yyyy"));

                var xslt = new XslCompiledTransform();
                xslt.Load(pathXslt);

                var settings = new XmlWriterSettings
                {
                    Encoding = new UTF8Encoding(false),
                    Indent = true
                };

                using (var writer = XmlWriter.Create(pathHtml, settings))
                {
                    xslt.Transform(pathXml, args, writer);
                }

                // Hiển thị lên WebBrowser trong form
                if (webBrowser1 != null)
                    webBrowser1.Navigate(new Uri(pathHtml).AbsoluteUri);

                // Mở trình duyệt ngoài nếu bấm nút Xuất
                if (moTrinhDuyet && File.Exists(pathHtml))
                {
                    var psi = new ProcessStartInfo { FileName = pathHtml, UseShellExecute = true };
                    Process.Start(psi);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất báo cáo: " + ex.Message);
            }
        }

        // Tạo XSLT mặc định nếu chưa có
        private void WriteDefaultXsltIfMissing()
        {
            if (File.Exists(pathXslt)) return;

            string xslt = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<xsl:stylesheet version=""1.0"" xmlns:xsl=""http://www.w3.org/1999/XSL/Transform"">
  <xsl:output method=""html"" encoding=""UTF-8"" indent=""yes"" omit-xml-declaration=""yes""/>
  <xsl:decimal-format name=""vn"" decimal-separator=""."" grouping-separator="",""/>

  <xsl:variable name=""tong""      select=""count(BangDiem/SinhVien)""/>
  <xsl:variable name=""sum_tb""    select=""sum(BangDiem/SinhVien/DiemTB)""/>
  <xsl:variable name=""cnt_tb""    select=""count(BangDiem/SinhVien[normalize-space(DiemTB)!=''])""/>
  <xsl:variable name=""tbchung""   select=""$sum_tb div $cnt_tb""/>
  <xsl:variable name=""cnt_gioi"" select=""count(BangDiem/SinhVien[XepLoai='Giỏi' or XepLoai='Xuất sắc'])""/>
  <xsl:variable name=""cnt_kha""   select=""count(BangDiem/SinhVien[XepLoai='Khá'])""/>
  <xsl:variable name=""cnt_tbxl"" select=""count(BangDiem/SinhVien[XepLoai='Trung bình'])""/>
  <xsl:variable name=""cnt_yeu""   select=""count(BangDiem/SinhVien[not(XepLoai='Giỏi' or XepLoai='Xuất sắc' or XepLoai='Khá' or XepLoai='Trung bình')])""/>

  <xsl:template match=""/"">
    <html lang=""vi"">
      <head>
        <meta http-equiv=""Content-Type"" content=""text/html; charset=UTF-8""/>
        <meta charset=""UTF-8""/>
        <title>Báo Cáo Bảng Điểm</title>
        <style>
          :root{--primary:#0d6efd;--border:#e3e6ea;--bg:#f2f4f6;--ink:#212529;--muted:#6c757d;--success:#28a745;--info:#17a2b8;--warn:#ffc107;--danger:#dc3545}
          *{box-sizing:border-box} body{margin:0;padding:24px;background:var(--bg);color:var(--ink);font:14px/1.5 'Segoe UI',Tahoma,Arial,sans-serif}
          .paper{width:210mm;min-height:297mm;margin:0 auto;background:#fff;border-radius:12px;box-shadow:0 10px 30px rgba(0,0,0,.08);padding:22mm}
          .brand{display:flex;align-items:center;justify-content:space-between;margin-bottom:18px}
          .brand__left{text-transform:uppercase;letter-spacing:.08em;font-weight:700;color:var(--muted);font-size:13px}
          h1{margin:10px 0 4px;font-size:26px;text-transform:uppercase;color:var(--primary)}
          .subline{color:var(--muted);font-style:italic;font-size:13px}
          .summary{display:flex;gap:10px;flex-wrap:wrap;margin:18px 0 12px}
          .chip{background:#f8f9fb;border:1px solid var(--border);border-radius:999px;padding:6px 12px;font-size:13px}
          .table{width:100%;border-collapse:separate;border-spacing:0;border:1px solid var(--border);border-radius:10px;overflow:hidden}
          thead th{background:var(--primary);color:#fff;padding:12px;text-align:left}
          tbody td{padding:10px 12px;border-top:1px solid var(--border);background:#fff}
          tbody tr:nth-child(even) td{background:#fcfdff} tbody tr:hover td{background:#f2f7ff}
          .center{text-align:center}.bold{font-weight:700}.mono{font-variant-numeric:tabular-nums}
          .badge{display:inline-block;min-width:64px;padding:6px 10px;border-radius:999px;font-size:12px;font-weight:700;color:#fff;text-align:center}
          .gioi{background:var(--success)}.kha{background:var(--info)}.tb{background:var(--warn);color:#000}.yeu{background:var(--danger)}
          .footer{display:flex;justify-content:space-between;margin-top:36px}.sign{width:48%;text-align:center}.sign p{font-weight:700;margin:0 0 70px}
          @media print{body{background:#fff;padding:0}.paper{box-shadow:none;border-radius:0;padding:12mm}}
        </style>
      </head>
      <body>
        <div class=""paper"">
          <div class=""brand"">
            <div class=""brand__left"">Trường Đại Học Sư Phạm Kỹ Thuật</div>
            <div class=""subline"">Ngày in: <xsl:value-of select=""$NgayIn""/></div>
          </div>
          <h1>Danh sách bảng điểm sinh viên</h1>

          <div class=""summary"">
            <div class=""chip""><b>Tổng dòng:</b> <xsl:value-of select=""$tong""/></div>
            <div class=""chip""><b>Điểm TB chung:</b> <span class=""mono""><xsl:value-of select=""format-number($tbchung,'0.00')""/></span></div>
            <div class=""chip""><b>Giỏi/Xuất sắc:</b> <xsl:value-of select=""$cnt_gioi""/></div>
            <div class=""chip""><b>Khá:</b> <xsl:value-of select=""$cnt_kha""/></div>
            <div class=""chip""><b>Trung bình:</b> <xsl:value-of select=""$cnt_tbxl""/></div>
            <div class=""chip""><b>Khác:</b> <xsl:value-of select=""$cnt_yeu""/></div>
          </div>

          <table class=""table"">
            <thead>
              <tr>
                <th class=""center"" style=""width:56px"">STT</th>
                <th style=""width:110px"">Mã SV</th>
                <th>Họ Tên</th>
                <th class=""center"">Lớp</th>
                <th>Môn Học</th>
                <th class=""center"" style=""width:110px"">Điểm TB</th>
                <th class=""center"" style=""width:120px"">Xếp loại</th>
              </tr>
            </thead>
            <tbody>
              <xsl:for-each select=""BangDiem/SinhVien"">
                <tr>
                  <td class=""center""><xsl:value-of select=""position()""/></td>
                  <td class=""bold mono""><xsl:value-of select=""normalize-space(MaSV)""/></td>
                  <td><xsl:value-of select=""normalize-space(HoTen)""/></td>
                  <td class=""center""><xsl:value-of select=""normalize-space(Lop)""/></td>
                  <td><xsl:value-of select=""normalize-space(MonHoc)""/></td>
                  <td class=""center bold mono""><xsl:value-of select=""format-number(number(DiemTB),'0.##')""/></td>
                  <td class=""center"">
                    <xsl:choose>
                      <xsl:when test=""XepLoai='Giỏi' or XepLoai='Xuất sắc'""><span class=""badge gioi""><xsl:value-of select=""XepLoai""/></span></xsl:when>
                      <xsl:when test=""XepLoai='Khá'""><span class=""badge kha""><xsl:value-of select=""XepLoai""/></span></xsl:when>
                      <xsl:when test=""XepLoai='Trung bình'""><span class=""badge tb"">TB</span></xsl:when>
                      <xsl:otherwise><span class=""badge yeu""><xsl:value-of select=""XepLoai""/></span></xsl:otherwise>
                    </xsl:choose>
                  </td>
                </tr>
              </xsl:for-each>
            </tbody>
          </table>

          <div class=""footer"">
            <div class=""sign"">
              <p>Người lập biểu</p>
              <div class=""muted"">(Ký và ghi rõ họ tên)</div>
            </div>
            <div class=""sign"">
              <p>Xác nhận của Khoa</p>
              <div class=""muted"">(Ký và đóng dấu)</div>
            </div>
          </div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>";
            File.WriteAllText(pathXslt, xslt, new UTF8Encoding(false));
        }

        // Tránh lỗi Designer nếu đã gắn sự kiện
        private void webBrowser1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e) { }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}