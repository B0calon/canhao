using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace catapulta
{
    public partial class Form1 : Form
    {
        double tempo = 0;
        double x0, y0, vx, vy;
        double g = 9.81;

        public Form1()
        {
            InitializeComponent();
        }

        void calculaLancamento()
        {
            try
            {
                vx = Convert.ToDouble(textBox1.Text);
                vy = Convert.ToDouble(textBox2.Text);

                if (tempo == 0)
                {
                    x0 = pictureBoxBala.Left;
                    y0 = pictureBoxBala.Top;
                }

                timer1.Start();
            }
            catch (System.FormatException bug)
            {
                MessageBox.Show("Não é possível converter literal para número");
            }
            catch (System.OverflowException bug)
            {
                MessageBox.Show("Número muito grande");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tempo = 0;
            calculaLancamento();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            tempo += 0.1;

            double x = x0 + (vx * tempo);
            double y = y0 - (vy * tempo) + (0.5 * g * Math.Pow(tempo, 2));

            pictureBoxBala.Left = Convert.ToInt32(x);
            pictureBoxBala.Top = Convert.ToInt32(y);

            if (pictureBoxBala.Top > this.ClientSize.Height || pictureBoxBala.Left > this.ClientSize.Width)
            {
                timer1.Stop();
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}