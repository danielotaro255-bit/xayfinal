using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _4COM3Project1.includeClass
{
    class GroupBoxPainter
    {
        public static void DrawRoundedGroupBox(GroupBox box, PaintEventArgs e, Color borderColor, int borderRadius = 15, int borderWidth = 2)
        {
            if (box == null) return;

            var textSize = TextRenderer.MeasureText(box.Text, box.Font);
            Rectangle rect = new Rectangle(
                0,
                textSize.Height / 2,
                box.Width - 1,
                box.Height - textSize.Height / 2 - 1
            );

            using (Pen pen = new Pen(borderColor, borderWidth))
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                int r = borderRadius;

                // Draw rounded border
                e.Graphics.DrawArc(pen, rect.X, rect.Y, r * 2, r * 2, 180, 90);
                e.Graphics.DrawLine(pen, rect.X + r, rect.Y, rect.Right - r, rect.Y);
                e.Graphics.DrawArc(pen, rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90);
                e.Graphics.DrawLine(pen, rect.Right, rect.Y + r, rect.Right, rect.Bottom - r);
                e.Graphics.DrawArc(pen, rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90);
                e.Graphics.DrawLine(pen, rect.Right - r, rect.Bottom, rect.X + r, rect.Bottom);
                e.Graphics.DrawArc(pen, rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90);
                e.Graphics.DrawLine(pen, rect.X, rect.Bottom - r, rect.X, rect.Y + r);
            }

            // Clear text background
            e.Graphics.FillRectangle(new SolidBrush(box.BackColor), 6, 0, textSize.Width, textSize.Height);

            // Draw text
            TextRenderer.DrawText(e.Graphics, box.Text, box.Font, new Point(6, 0), box.ForeColor);
        }
    }
}
