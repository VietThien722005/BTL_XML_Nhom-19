using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBangDiemXML
{
    /// <summary>
    /// Tự căn form con (MDI child) vừa khít vùng MDI, không hở viền/scroll.
    /// Gọi MdiAutoSizer.EnableAutoFit(this) trong ctor của mỗi form con sau InitializeComponent().
    /// </summary>
    public static class MdiAutoSizer
    {
        private const int PaddingPx = 6;

        public static void EnableAutoFit(Form child)
        {
            if (child == null) return;

            child.AutoScroll = false;
            child.StartPosition = FormStartPosition.Manual;
            child.WindowState = FormWindowState.Normal;
            child.FormBorderStyle = FormBorderStyle.FixedSingle;
            child.MaximizeBox = false;
            child.MinimizeBox = true;

            // Khi form hiển thị lần đầu -> fit và gắn theo dõi Resize của MDI parent
            child.Shown += (s, e) =>
            {
                Fit(child);

                if (child.MdiParent != null)
                {
                    // Khi vùng MDI đổi kích thước -> fit lại
                    child.MdiParent.Resize += (s2, e2) => Fit(child);
                    child.MdiParent.ClientSizeChanged += (s3, e3) => Fit(child);
                }
            };
        }

        public static void Fit(Form child)
        {
            if (child == null || child.MdiParent == null) return;

            var mc = child.MdiParent.Controls.OfType<MdiClient>().FirstOrDefault();
            if (mc == null) return;

            int w = Math.Max(600, mc.ClientSize.Width - PaddingPx);
            int h = Math.Max(400, mc.ClientSize.Height - PaddingPx);

            child.Location = new Point(0, 0);
            child.ClientSize = new Size(w, h);

            // Khóa thay đổi kích thước để bố cục ổn định
            child.MinimumSize = child.Size;
            child.MaximumSize = child.Size;
        }
    }
}
