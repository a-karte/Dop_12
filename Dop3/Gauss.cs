using System;
using System.Collections.Generic;
using System.Linq;

namespace lab12
{
    internal class Gauss
    {
        public static bool method_Gauss(double[,] A, double[] B, int N, ref double[] X)
        {
            int k;
            double R;
            double eps = 1e-7;

            // Перевірка на виродженість для N=1
            if (N == 1)
            {
                if (Math.Abs(A[0, 0]) < eps) return false;
                X[0] = B[0] / A[0, 0];
                return true;
            }

            // Прямий хід
            for (int i = 0; i < N - 1; i++)
            {
                k = i;
                R = Math.Abs(A[i, i]);
                // Пошук головного елемента
                for (int j = i + 1; j < N; j++)
                {
                    if (Math.Abs(A[j, i]) >= R)
                    {
                        k = j;
                        R = Math.Abs(A[j, i]);
                    }
                }

                if (R <= eps) return false; // Система вироджена

                // Перестановка рядків
                if (k != i)
                {
                    double tempB = B[k];
                    B[k] = B[i];
                    B[i] = tempB;

                    for (int j = i; j < N; j++)
                    {
                        double tempA = A[k, j];
                        A[k, j] = A[i, j];
                        A[i, j] = tempA;
                    }
                }

                // Нормалізація рядка
                double diag = A[i, i];
                B[i] = B[i] / diag;
                for (int j = i; j < N; j++)
                    A[i, j] = A[i, j] / diag;

                // Віднімання рядків
                for (k = i + 1; k < N; k++)
                {
                    R = A[k, i];
                    B[k] -= R * B[i];
                    A[k, i] = 0; // Обнуляємо елемент під діагоналлю

                    for (int j = i + 1; j < N; j++)
                        A[k, j] -= R * A[i, j];
                }
            }

            if (Math.Abs(A[N - 1, N - 1]) <= eps) return false;

            // Зворотний хід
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
        // Обчислення значення суми Гаусіанів в точці x
        public static double GetGaussianValue(double x, double[] k, int m)
        {
            double y = 0;
            for (int j = 0; j < m; j++)
            {
                int idx = j * 3;
                y += k[idx] * Math.Exp(-k[idx + 1] * Math.Pow(x - k[idx + 2], 2));
            }
            return y;
        }

        // Нелінійний МНК
        public static bool AproxGauss(double[] xe, double[] ye, int ne, ref double[] k, int m_gauss)
        {
            int numParams = m_gauss * 3;
            int maxIter = 50;       // Обмеження кількості ітерацій
            double eps = 1e-6;      // Точність
            double alpha = 0.5;     // Демпфуючий коефіцієнт, для кращої збіжності

            double[] dk = new double[numParams];            // Вектор поправок
            double[,] JtJ = new double[numParams, numParams]; // Матриця нормальних рівнянь
            double[] JtR = new double[numParams];           // Вектор правих частин

            for (int iter = 0; iter < maxIter; iter++)
            {
                // Очищення масивів
                Array.Clear(JtJ, 0, JtJ.Length);
                Array.Clear(JtR, 0, JtR.Length);

                // Формування матриці Якобі та вектора нев'язок
                for (int i = 0; i < ne; i++)
                {
                    double f_val = GetGaussianValue(xe[i], k, m_gauss);
                    double diff = ye[i] - f_val; // Різниця між експериментом і моделлю

                    double[] derivatives = new double[numParams];

                    // Обчислення похідних
                    for (int j = 0; j < m_gauss; j++)
                    {
                        int idx = j * 3;
                        double amp = k[idx];
                        double b = k[idx + 1];
                        double c = k[idx + 2];

                        double expPart = Math.Exp(-b * Math.Pow(xe[i] - c, 2));

                        // Похідна по Амплітуді (k1)
                        derivatives[idx] = expPart;
                        // Похідна по Ширині (k2)
                        derivatives[idx + 1] = -amp * Math.Pow(xe[i] - c, 2) * expPart;
                        // Похідна по Центру (k3)
                        derivatives[idx + 2] = amp * expPart * 2 * b * (xe[i] - c);
                    }

                    // Накопичення сум
                    for (int r = 0; r < numParams; r++)
                    {
                        JtR[r] += diff * derivatives[r];
                        for (int c = 0; c < numParams; c++)
                        {
                            JtJ[r, c] += derivatives[r] * derivatives[c];
                        }
                    }
                }

                // Розв'язок СЛАР для знаходження поправок dk
                if (!method_Gauss(JtJ, JtR, numParams, ref dk)) return false;

                // Перевірка на зупинку, якщо поправки дуже малі
                double norm = 0;
                for (int i = 0; i < numParams; i++) norm += dk[i] * dk[i];
                if (Math.Sqrt(norm) < eps) break;

                // Оновлення коефіцієнтів
                for (int i = 0; i < numParams; i++)
                {
                    k[i] += alpha * dk[i];
                }
            }
            return true;
        }

        // Табулювання Гаусіанів
        public static void AprTabGauss(double minX, double maxX, double[] k, int m_gauss, int ngr, ref double[] xg, ref double[] yg)
        {
            double h = (maxX - minX) / (ngr - 1);
            double x = minX;
            for (int i = 0; i < ngr; i++)
            {
                xg[i] = x;
                yg[i] = GetGaussianValue(x, k, m_gauss);
                x += h;
            }
        }
    }
}
