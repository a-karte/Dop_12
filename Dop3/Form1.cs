using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace lab12
{
    public partial class Form1 : Form
    {
        double[] Xe = new double[]
        {
            8.51602E+01, 8.735245E+01,8.929174E+01,9.114671E+01,9.274874E+01,
            9.401349E+01,9.544688E+01,9.578415E+01,9.738617E+01,9.806071E+01,9.881956E+01,
            1.0008432E+02,1.0160202E+02,1.039629E+02,1.0581788E+02,1.0834739E+02,1.118887E+02,
            1.1416526E+02,1.1585160E+02,1.1661046E+02,1.1770658E+02,1.1956155E+02,1.2082631E+02,
            1.2158516E+02,1.2352445E+02,1.2546374E+02,1.2698145E+02,1.2917369E+02,1.3102867E+02,
            1.3229342E+02,1.3465430E+02,1.3591906E+02,1.3844857E+02,1.4072513E+02,1.4401349E+02,
            1.4721754E+02,1.5286678E+02,1.5868465E+02,1.6627319E+02,1.7841484E+02,1.8701518E+02,
            1.9915683E+02,2.1576728E+02,2.3473862E+02,2.6087690E+02,2.9519393E+02
        };
        double[] Ye = new double[]
        {
            2.409070E+00,3.448280E+00,5.999060E+00,9.541800E+00,1.388758E+01,1.761927E+01,
            2.281530E+01,2.678318E+01,3.278224E+01,3.684459E+01,3.930090E+01,4.034010E+01,4.100142E+01,
            4.095418E+01,4.038734E+01,4.152102E+01,4.633916E+01,5.040151E+01,5.592820E+01,6.079358E+01,
            6.447803E+01,7.482286E+01,7.789325E+01,7.987718E+01,8.134152E+01,8.049126E+01,7.817667E+01,
            7.057156E+01,6.017950E+01,4.657534E+01,3.401039E+01,2.616911E+01,1.880019E+01,1.341521E+01,
            8.786020E+00,6.188000E+00,4.251300E+00,3.070380E+00,2.786960E+00,2.172890E+00,1.700520E+00,
            1.794990E+00,1.747760E+00,1.653280E+00,1.417100E+00,1.322630E+00
        };

        int ne;
        int ngr;
        int num_params;
        int m_gauss;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ne = Convert.ToInt32(textBox1.Text);
            ngr = Convert.ToInt32(textBox3.Text);

            if (ne < 2)
            {
                MessageBox.Show("У таблиці недостатньо даних для розрахунку!");
                return;
            }
            if (ngr < 2)
            {
                MessageBox.Show("Кількість точок графіка має бути більше 1!");
                return;
            }

            // Налаштування для Гаусіанів
            m_gauss = Convert.ToInt32(textBox2.Text);
            num_params = m_gauss * 3;
            double[] k = new double[num_params];

            // Початкові наближення
            switch(m_gauss)
            {
                case 2:
                {
                    k[0] = 79;
                    k[1] = 0.005;
                    k[2] = 127;

                    k[3] = 38;
                    k[4] = 0.004;
                    k[5] = 103;
                } break;
                default:
                {
                    MessageBox.Show("Програма розрахована m_gauss=2");
                    return;
                }
            }


            // Виклик нелінійного методу
            bool success = Gauss.AproxGauss(Xe, Ye, ne, ref k, m_gauss);

            if (success)
            {
                double[] x_graph = new double[ngr];
                double[] y_graph = new double[ngr];

                // Межі побудови графіка
                double minX = Xe[0];
                double maxX = Xe[ne - 1];

                // Табулювання
                Gauss.AprTabGauss(minX, maxX, k, m_gauss, ngr, ref x_graph, ref y_graph);

                Draw drawer = new Draw();
                drawer.Build(x_graph, y_graph, Xe, Ye, pictureBox1);

                DataTable dt = new DataTable();

                dt.Columns.Add("Параметр", typeof(string));
                dt.Columns.Add("Гаусіан 1", typeof(double));
                dt.Columns.Add("Гаусіан 2", typeof(double));

                // Рядок 1: Амплітуда
                dt.Rows.Add("Амплітуда", k[0], k[3]);

                // Рядок 2: Ширина 
                dt.Rows.Add("Ширина", k[1], k[4]);

                // Рядок 3: Центр
                dt.Rows.Add("Центр", k[2], k[5]);

                // 4. Прив'язка до DataGridView
                dataGridView2.DataSource = dt;

                if (dataGridView2.Columns.Contains("Гаусіан 1"))
                {
                    dataGridView2.Columns["Гаусіан 1"].DefaultCellStyle.Format = "F12";
                }
                if (dataGridView2.Columns.Contains("Гаусіан 2"))
                {
                    dataGridView2.Columns["Гаусіан 2"].DefaultCellStyle.Format = "F12";
                }

                // Автоматична зміна розміру колонок для зручності
                dataGridView2.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            else
            {
                MessageBox.Show("Ітераційний процес розбігся (не вдалося знайти розв'язок).");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnCount = 2;
            dataGridView1.Columns[0].HeaderText = "Xe";
            dataGridView1.Columns[1].HeaderText = "Ye";

            dataGridView1.RowCount = Xe.Length;
            textBox1.Text = Convert.ToString(Xe.Length);

            for (int i = 0; i < Xe.Length; i++)
            {
                dataGridView1.Rows[i].Cells[0].Value = Xe[i];
                dataGridView1.Rows[i].Cells[1].Value = Ye[i];
            }
        }
    }
}
