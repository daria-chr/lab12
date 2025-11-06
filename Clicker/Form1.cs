using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace Clicker
{
    public partial class Form1 : Form
    {
        private int time = 10;
        private int count = 0;
        private bool game = false;
        public Form1()
        
        {
            InitializeComponent();
            UpdateLabels();
        }

        private void UpdateLabels()
        {
            label1.Text = $"Время: {time}";

            label3.Text = $"Нажатий: {count}";
        }
        

        private void button2_Click(object sender, EventArgs e)
        {
            if (!game)
            {
                game= true;
                timer1.Start();
            }
            count++;
            UpdateLabels();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            time = 10;
            count = 0;
            game = false;
            label3.Enabled = true;
            UpdateLabels();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            time--;
            UpdateLabels();

            if (time <= 0)
            {
                timer1.Stop();
                button2.Enabled = false;
                MessageBox.Show($"Время вышло. Pезультат: {count}");
            }
        }
    }
}
