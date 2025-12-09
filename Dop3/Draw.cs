using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace lab12
{
    class Draw
    {
        double krx, kry, maxx, maxy, minx, miny, kx, ky, zx, zy, gx = 0, gy = 0, xx, yy;
        int L, krokx, kroky;

        public void Build(double[] xGraph, double[] yGraph, double[] xExp, double[] yExp, PictureBox pictureBox1)
        {
            Pen p = new Pen(Color.Black);
            p.DashStyle = DashStyle.Dot;
            p.Color = Color.Black;
            Graphics pb1 = pictureBox1.CreateGraphics();
            pb1.Clear(Color.White); // Очищаємо фон
            L = 15;

            minx = Math.Min(xGraph.Min(), xExp.Min());
            maxx = Math.Max(xGraph.Max(), xExp.Max());
            miny = Math.Min(yGraph.Min(), yExp.Min());
            maxy = Math.Max(yGraph.Max(), yExp.Max());

            // Обчислення коефіцієнтів масштабування
            kx = (pictureBox1.Width - 2 * L) / (maxx - minx);
            ky = (pictureBox1.Height - 2 * L) / (miny - maxy);

            // Формули для центру
            zx = (pictureBox1.Width * minx - L * (minx + maxx)) / (minx - maxx);
            zy = (pictureBox1.Height * maxy - L * (miny + maxy)) / (maxy - miny);

            // Обчислення значень параметрів для побудови рухомих осей gx та gy
            if (minx * maxx <= 0) gx = 0;
            if (minx * maxx > 0) gx = minx;
            if ((minx * maxx > 0) && (minx < 0)) gx = maxx;

            if (miny * maxy <= 0) gy = 0;
            if ((miny * maxy > 0) && (miny > 0)) gy = miny;
            if ((miny * maxy > 0) && (miny < 0)) gy = maxy;

            // Обчислення відстаней між лініями гратки х та у
            krokx = (pictureBox1.Width - 2 * L) / 10;
            kroky = (pictureBox1.Height - 2 * L) / 10;

            // Побудова гратки
            int mr1, mr2, mr3, mr4, mr5;

            for (int i = 0; i <= 10; i++)
            {
                mr3 = (int)Math.Round(ky * gy + zy);
                mr4 = (int)Math.Round(ky * gy + zy);
                mr5 = (int)Math.Round(kx * gx + zx);

                // Малюємо лінії відносно центру осей
                pb1.DrawLine(p, L, mr3 - i * kroky, pictureBox1.Width - L, mr4 - i * kroky);
                pb1.DrawLine(p, L, mr3 + i * kroky, pictureBox1.Width - L, mr4 + i * kroky);
                pb1.DrawLine(p, mr5 + i * krokx, L, mr5 + i * krokx, pictureBox1.Height - L);
                pb1.DrawLine(p, mr5 - i * krokx, L, mr5 - i * krokx, pictureBox1.Height - L);
            }

            // Побудова синіх осей
            p.Color = Color.Blue;
            p.DashStyle = DashStyle.Solid;
            p.Width = 2;

            int w1 = (int)Math.Round(ky * gy + zy);
            int w2 = (int)pictureBox1.Width - L;
            int w3 = (int)Math.Round(ky * gy + zy);
            int w4 = (int)Math.Round(kx * gx + zx);
            int w5 = (int)Math.Round(kx * gx + zx);

            pb1.DrawLine(p, L, w1, w2, w3);
            pb1.DrawLine(p, w4, L, w5, pictureBox1.Height - L);

            xx = minx;
            yy = maxy;

            krx = (maxx - minx) / 10;
            kry = (maxy - miny) / 10;

            for (int i = 0; i <= 10; i++)
            {
                mr1 = (int)Math.Round(ky * gy + zy);
                mr2 = (int)Math.Round(kx * gx + zx);

                // Форматування чисел до 1 знаку після коми
                string sX = Math.Round(xx, 1).ToString();
                string sY = Math.Round(yy, 1).ToString();

                pb1.DrawString(sX, new Font(new FontFamily("Arial"), 8), Brushes.Black, new Point(i * krokx, mr1 - L + 15));
                pb1.DrawString(sY, new Font(new FontFamily("Arial"), 8), Brushes.Black, new Point(mr2 - L + 15, L + i * kroky - 4));

                xx = xx + krx;
                yy = yy - kry; // Зменшуємо yy, бо рухаємось вниз по екрану
            }

            // Графік апроксимації
            p.Color = Color.Red;
            p.Width = 2;

            for (int i = 1; i < xGraph.Length; i++)
            {
                int xStart = (int)Math.Round(kx * xGraph[i - 1] + zx);
                int yStart = (int)Math.Round(ky * yGraph[i - 1] + zy);
                int xEnd = (int)Math.Round(kx * xGraph[i] + zx);
                int yEnd = (int)Math.Round(ky * yGraph[i] + zy);

                try
                {
                    pb1.DrawLine(p, xStart, yStart, xEnd, yEnd);
                }
                catch { }
            }

            // Експериментальні точки
            p.Color = Color.Green;

            for (int i = 0; i < xExp.Length; i++)
            {
                int px = (int)Math.Round(kx * xExp[i] + zx);
                int py = (int)Math.Round(ky * yExp[i] + zy);

                pb1.DrawRectangle(p, px - 3, py - 3, 6, 6);
            }
        }
    }
}