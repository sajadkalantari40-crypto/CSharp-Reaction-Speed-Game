using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace object_sender
{
    public partial class Form3 : Form
    {
        int s = 0;
        public Form3()
        {
            InitializeComponent();
        }

        private void hardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 frm1 = new Form1();
            frm1.Show();
        }

        private void middleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form3 frm3 = new Form3();
            frm3.Show();
        }

        private void eazyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 frm2 = new Form2();
            frm2.Show();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            Random rand = new Random();
            int bomb = 0;
            foreach (Button btn in panel1.Controls)
            {
                if (rand.Next(0, 2) == 0)
                {
                    btn.BackColor = Color.Red;
                    bomb++;
                }
            }
            label2.Text = bomb.ToString();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            s++;
            label4.Text = s.ToString();
        }

        private void button101_MouseClick(object sender, MouseEventArgs e)
        {
            timer1.Enabled = true;
            Button btn = (Button)sender;

            if (btn.BackColor == Color.Red)
            {
                btn.Visible = false;
                label2.Text = (int.Parse(label2.Text) - 1).ToString();
            }
            else
            {
                timer1.Enabled = false;
                MessageBox.Show("bakhti");
                Close();
            }
            if (label2.Text == "0")
            {
                timer1.Enabled = false;
                MessageBox.Show("bordii");
                Close();
            }
        }
    }
}
