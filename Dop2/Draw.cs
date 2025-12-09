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
        // Метод для знаходження максимального і мінімального значень у векторі y
        public void getmaxmin(out double max, out double min, int n, double[] y)
        {
            max = y[0];
            min = y[0];
            for (int i = 0; i <= n - 1; i++)
            {
                if (max < y[i]) max = y[i];
                if (min > y[i]) min = y[i];
            }
        }
        // Метод для побудови графіка
        public void Build(PictureBox pictureBox1,
            Dictionary<double, double> graphData,
            Dictionary<double, double> experimentalData)
        {
            Pen p = new Pen(Color.Black);
            p.DashStyle = DashStyle.Dot;
            p.Color = Color.Black;
            Graphics pb1 = pictureBox1.CreateGraphics();
            int L = 15;

            // Отримуємо дані з словників
            double[] xe = experimentalData.Keys.ToArray();
            double[] ye = experimentalData.Values.ToArray();
            int ne = xe.Length;

            double[] xg = graphData.Keys.ToArray();
            double[] yg = graphData.Values.ToArray();
            int ngr = xg.Length;

            // Знаходження мінімальних та максимальних значень для experimentalData
            double maxx = xe.Max();
            double minx = xe.Min();
            double maxy = ye.Max();
            double miny = ye.Min();

            // Знаходження мінімальних та максимальних значень для graphData
            double maxxg = xg.Max();
            double minxg = xg.Min();
            double maxyg = yg.Max();
            double minyg = yg.Min();

            // Оновлення загальних меж
            if (maxyg > maxy) maxy = maxyg;
            if (minyg < miny) miny = minyg;
            if (maxxg > maxx) maxx = maxxg;
            if (minxg < minx) minx = minxg;

            // Обчислення коефіцієнтів масштабування
            double kx = (pictureBox1.Width - 2 * L) / (maxx - minx);
            double ky = (pictureBox1.Height - 2 * L) / (miny - maxy);
            double zx = (pictureBox1.Width * minx - L * (minx + maxx)) / (minx - maxx);
            double zy = (pictureBox1.Height * maxy - L * (miny + maxy)) / (maxy - miny);

            // Обчислення значень параметрів для побудови рухомих осей
            double gx, gy;
            if (minx * maxx <= 0) gx = 0;
            else if (minx < 0) gx = maxx;
            else gx = minx;

            if (miny * maxy <= 0) gy = 0;
            else if (miny > 0) gy = miny;
            else gy = maxy;

            // Обчислення відстаней між лініями гратки х та у
            int krokx = (pictureBox1.Width - 2 * L) / 10;
            int kroky = (pictureBox1.Height - 2 * L) / 10;

            // Побудова гратки
            for (int i = 0; i <= 10; i++)
            {
                int mr = (int)Math.Round(ky * gy + zy);
                int mr5 = (int)Math.Round(kx * gx + zx);
                pb1.DrawLine(p, L, mr - i * kroky, pictureBox1.Width - L, mr - i * kroky);
                pb1.DrawLine(p, L, mr + i * kroky, pictureBox1.Width - L, mr + i * kroky);
                pb1.DrawLine(p, mr5 + i * krokx, L, mr5 + i * krokx, pictureBox1.Height - L);
                pb1.DrawLine(p, mr5 - i * krokx, L, mr5 - i * krokx, pictureBox1.Height - L);
            }

            // Побудова рухомих осей координат
            p.Color = Color.Blue;
            p.DashStyle = DashStyle.Solid;
            p.Width = 2;
            int w1 = (int)Math.Round(ky * gy + zy);
            int w2 = pictureBox1.Width - L;
            int w3 = (int)Math.Round(ky * gy + zy);
            int w4 = (int)Math.Round(kx * gx + zx);
            int w5 = (int)Math.Round(kx * gx + zx);
            pb1.DrawLine(p, L, w1, w2, w3);
            pb1.DrawLine(p, w4, L, w5, pictureBox1.Height - L);

            double xx = minx;
            double yy = maxy;

            // Обчислення відстаней між масштабними підписами на графіку
            double krx = (maxx - minx) / 10;
            double kry = (maxy - miny) / 10;

            // Виведення маcштабних підписів
            for (int i = 0; i <= 10; i++)
            {
                int mr1 = (int)Math.Round(ky * gy + zy);
                int mr2 = (int)Math.Round(kx * gx + zx);
                pb1.DrawString(Convert.ToString(Math.Round(xx, 1)),
                new Font(new FontFamily("Arial"), 8), Brushes.Black, new Point(i * krokx, mr1 - L + 15));
                pb1.DrawString(Convert.ToString(Math.Round(yy, 1)),
                new Font(new FontFamily("Arial"), 8), Brushes.Black, new Point(mr2 - L + 15, L + i * kroky - 4));
                xx = xx + krx;
                yy = yy - kry;
            }

            p.Color = Color.Red;
            p.Width = 2;
            // Побудова 1-го графіка відрізками ліній (experimentalData)
            for (int i = 1; i < ne; i++)
            {
                Thread.Sleep(100 / ne);
                int mxe1 = (int)Math.Round(kx * xe[i - 1] + zx);
                int mxe2 = (int)Math.Round(ky * ye[i - 1] + zy);
                int mxe3 = (int)Math.Round(kx * xe[i] + zx);
                int mxe4 = (int)Math.Round(ky * ye[i] + zy);
                pb1.DrawLine(p, new Point(mxe1, mxe2), new Point(mxe3, mxe4));
            }

            p.Color = Color.Green;
            // Побудова 2-го графіка квадратиками (graphData)
            for (int i = 0; i < ngr; i++)
            {
                Thread.Sleep(100 / ngr);
                int mxg1 = Convert.ToInt32(kx * xg[i] + zx);
                int mxg2 = Convert.ToInt32(ky * yg[i] + zy);
                pb1.DrawRectangle(p, mxg1 - 3, mxg2 - 3, 6, 6);
            }
        }
    }
}
