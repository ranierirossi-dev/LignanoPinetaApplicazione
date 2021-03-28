using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Cassa
{

    internal class AreaSelection : Control
    {
        private Rectangle Selection
        {
            get { return new Rectangle(Point.Empty, Size.Subtract(this.Size, new Size(1, 1))); }
        }

        private Size mouseStartLocation;

        public AreaSelection()
        {
            this.Size = new Size(150, 150);
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = Color.FromArgb(70, 200, 200, 200);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            this.Cursor = Cursors.SizeAll;

            base.OnMouseEnter(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            this.mouseStartLocation = new Size(e.Location);

            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Point offset = e.Location - this.mouseStartLocation;
                this.Left += offset.X;
                this.Top += offset.Y;
            }

            base.OnMouseMove(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(new Pen(Color.Black) { DashStyle = DashStyle.Dash }, this.Selection);
            Debug.WriteLine("Selection redrawn");
        }
    }
}


