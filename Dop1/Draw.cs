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
        double h, krx, kry, maxx, maxy, minx, miny, maxxg, maxyg, minxg, minyg, kx, ky, zx, zy, gx = 0,
        gy = 0, xx, yy;
        int L, krokx, kroky;
        double[] xe = new double[1000];
        double[] ye = new double[1000];
        double[] xg = new double[1000];
        double[] yg = new double[1000];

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
        public void Build(double al, double bl, int ne, PictureBox pictureBox1, Func<double, double> func)
        {
            Pen p = new Pen(Color.Black);
            p.DashStyle = DashStyle.Dot;
            p.Color = Color.Black;
            Graphics pb1 = pictureBox1.CreateGraphics();
            L = 15;
            // Табулювання полярної функції r = f1(theta)
            h = (bl - al) / (ne - 1);
            xe[0] = al;

            for (int i = 0; i < ne; i++)
            {
                double theta = xe[i];      // Поточний кут
                double r = func(theta);      // Радіус відповідно до полярної функції

                // Перехід у декартові координати
                ye[i] = r * Math.Sin(theta);
                xe[i] = r * Math.Cos(theta);

                // Підготовка наступного кута
                if (i < ne - 1)
                    xe[i + 1] = theta + h; // Табулюємо саме theta, а не x!
            }

            maxx = xe.Max();
            minx = xe.Min();
            getmaxmin(out maxy, out miny, ne, ye);

            // З урахуванням ще якихось глобальних значень
            if (maxyg > maxy) maxy = maxyg;
            if (minyg < miny) miny = minyg;
            // Обчислення коефіцієнтів масштабування
            kx = (pictureBox1.Width - 2 * L) / (maxx - minx);
            ky = (pictureBox1.Height - 2 * L) / (miny - maxy);
            zx = (pictureBox1.Width * minx - L * (minx + maxx)) / (minx - maxx);
            zy = (pictureBox1.Height * maxy - L * (miny + maxy)) / (maxy - miny);
            // Обчислення значень параметрів для побудови рухомих осей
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
            int mxe1, mxe2, mxe3, mxe4;
            int mxg1, mxg2;
            for (int i = 0; i <= 10; i++)
            {
                mr1 = (int)Math.Round(ky * gy + zy);
                mr2 = (int)Math.Round(ky * gy + zy);
                mr3 = (int)Math.Round(ky * gy + zy);
                mr4 = (int)Math.Round(ky * gy + zy);
                mr5 = (int)Math.Round(kx * gx + zx);
                pb1.DrawLine(p, L, mr3 - i * kroky, pictureBox1.Width - L, mr4 - i * kroky);
                pb1.DrawLine(p, L, mr3 + i * kroky, pictureBox1.Width - L, mr4 + i * kroky);
                pb1.DrawLine(p, mr5 + i * krokx, L, mr5 + i * krokx, pictureBox1.Height - L);
                pb1.DrawLine(p, mr5 - i * krokx, L, mr5 - i * krokx, pictureBox1.Height - L);
            }
            // Побудова рухомих осей координат
            p.Color = Color.Blue;
            p.DashStyle = DashStyle.Solid;
            p.Width = 2;
            int w1 = (int)Math.Round(ky * gy + zy),
            w2 = (int)pictureBox1.Width - L,
            w3 = (int)Math.Round(ky * gy + zy),
            w4 = (int)Math.Round(kx * gx + zx),
            w5 = (int)Math.Round(kx * gx + zx);
            pb1.DrawLine(p, L, w1, w2, w3);
            pb1.DrawLine(p, w4, L, w5, pictureBox1.Height - L);
            xx = minx;
            yy = maxy;
            // Обчислення відстаней між масштабними підписами на графіку
            krx = (maxx - minx) / 10;
            kry = (maxy - miny) / 10;
            // Виведення маcштабних підписів
            for (int i = 0; i <= 10; i++)
            {
                mr1 = (int)Math.Round(ky * gy + zy);
                mr2 = (int)Math.Round(kx * gx + zx);
                pb1.DrawString(Convert.ToString(Math.Round(xx, 1)),
                new Font(new FontFamily("Arial"), 8), Brushes.Black, new Point(i * krokx, mr1 - L + 15));
                pb1.DrawString(Convert.ToString(Math.Round(yy, 1)),
                new Font(new FontFamily("Arial"), 8), Brushes.Black, new Point(mr2 - L + 15, L + i * kroky - 4));
                xx = xx + krx; yy = yy - kry;
            }
            p.Color = Color.Red;
            p.Width = 2;
            // Побудова 1-го графіка відрізками ліній
            for (int i = 1; i < ne - 1; i++)
            {
                Thread.Sleep(100 / ne); // сповільнення процесу візуалізації побудови графіка
                mxe1 = (int)Math.Round(kx * xe[i - 1] + zx);
                mxe2 = (int)Math.Round(ky * ye[i - 1] + zy);
                mxe3 = (int)Math.Round(kx * xe[i] + zx);
                mxe4 = (int)Math.Round(ky * ye[i] + zy);
                pb1.DrawLine(p, new Point(mxe1, mxe2), new Point(mxe3, mxe4));
            }
        }
    }
}
