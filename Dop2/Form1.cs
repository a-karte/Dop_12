using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace lab12
{
    public partial class Form1 : Form
    {
        public Dictionary<double, double> BuildApproximation(
            Dictionary<double, double> exp,
            int power,
            int ngr)
        {
            int m = power;               // степінь полінома
            int n = exp.Count;           // к-ть експериментальних точок

            double[] Xp = exp.Keys.ToArray();
            double[] Yp = exp.Values.ToArray();

            // --- 1. Будуємо матрицю нормальних рівнянь ---
            // Матриця A має розмір (m+1)x(m+1)
            double[,] A = new double[m + 1, m + 1];
            double[] B = new double[m + 1];
            double[] X = new double[m + 1]; // тут будуть коефіцієнти a0..am

            // Обчислюємо всі необхідні суми Σ x^k та Σ (x^k * y)
            double[] Sx = new double[2 * m + 1];
            for (int k = 0; k <= 2 * m; k++)
            {
                Sx[k] = 0;
                for (int i = 0; i < n; i++)
                    Sx[k] += Math.Pow(Xp[i], k);
            }

            for (int k = 0; k <= m; k++)
            {
                B[k] = 0;
                for (int i = 0; i < n; i++)
                    B[k] += Yp[i] * Math.Pow(Xp[i], k);
            }

            for (int i = 0; i <= m; i++)
                for (int j = 0; j <= m; j++)
                    A[i, j] = Sx[i + j];

            // --- 2. Розв'язуємо систему A * X = B методом Ґауса ---
            double det;
            bool ok = Gauss(A, B, m + 1, X, out det);
            if (!ok)
                throw new Exception("Метод Гауса не зміг знайти розвʼязок!");

            // X тепер містить коефіцієнти полінома: a0, a1, ..., am

            // --- 3. Будуємо табуляцію апроксимуючого полінома ---
            Dictionary<double, double> result = new Dictionary<double, double>();

            double xmin = Xp.Min();
            double xmax = Xp.Max();
            double h = (xmax - xmin) / (ngr - 1);

            for (int i = 0; i < ngr; i++)
            {
                double x = xmin + i * h;
                double y = 0;

                // Обчислення значення полінома
                for (int k = 0; k <= m; k++)
                    y += X[k] * Math.Pow(x, k);

                result[x] = y;
            }

            return result;
        }



        bool Gauss(double[,] A, double[] B, int N, double[] X, out double det)
        {
            double temp, R;

            // --- Прямий хід ---
            for (int y = 0; y < N - 1; y++)
            {
                // Нормалізація рядка (робимо діагональний елемент рівним 1)
                temp = A[y, y];
                B[y] /= temp;
                for (int i = y; i < N; i++)
                    A[y, i] /= temp;

                // Елімінація
                for (int i = y + 1; i < N; i++)
                {
                    temp = A[i, y];
                    B[i] = B[y] * temp - B[i];

                    for (int j = y; j < N; j++)
                        A[i, j] = A[y, j] * temp - A[i, j];
                }
            }

            // --- Ранг матриці ---
            int rangA = 0;
            for (int i = 0; i < N; i++)
            {
                bool nonzero = false;
                for (int j = 0; j < N; j++)
                {
                    if (A[i, j] != 0)
                    {
                        nonzero = true;
                        break;
                    }
                }
                if (nonzero) rangA++;
            }

            // --- Визначник ---
            det = A[0, 0];
            for (int i = 1; i < N; i++)
                det *= A[i, i];

            if (rangA < N)
            {
                MessageBox.Show("Система має безліч розв'язків!");
                return false;
            }

            if (Math.Abs(det) <= 1E-7)
            {
                MessageBox.Show("Система вироджена!");
                return false;
            }

            // --- Зворотній хід ---
            X[N - 1] = B[N - 1] / A[N - 1, N - 1];

            for (int i = N - 2; i >= 0; i--)
            {
                R = B[i];
                for (int j = i + 1; j < N; j++)
                    R -= A[i, j] * X[j];

                X[i] = R;
            }

            return true;
        }




        public Form1()
        {
            InitializeComponent();
        }

        int power = 0;
        int ne = 0;
        int ngr = 0;

        private void button1_Click(object sender, EventArgs e)
        {
            Dictionary<double, double> exp = new Dictionary<double, double>();

            pictureBox1.Refresh();
            try
            {
                ne = Convert.ToInt32(textBox3.Text);
                ngr = Convert.ToInt32(textBox4.Text);
                power = Convert.ToInt32(textBox1.Text);

                for (int i = 0; i < ne; i++)
                {
                    exp.Add(Convert.ToDouble(dataGridView1.Rows[i].Cells[0].Value),
                        Convert.ToDouble(dataGridView1.Rows[i].Cells[1].Value));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Межі задано не правильно", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox3.Text = "";
                textBox4.Text = "";
                textBox1.Text = "";
                return;
            }

            try
            {
                Dictionary<double, double> appr = BuildApproximation(
                    exp,
                    power,
                    ngr
                );

                Draw draw = new Draw();
                draw.Build(pictureBox1, exp, appr);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Дійсно бажаєте вийти?", "Вихід",
                   MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Close();
            }

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.RowCount = Convert.ToInt32(textBox3.Text);
            } catch { }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnCount = 2;
        }
    }
}
