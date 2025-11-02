using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RPM_Laba_13__2_
{
    public partial class Form1 : Form
    {
        Random rand = new Random();
        int mineNumber;
        public Form1()
        {
            InitializeComponent();
            mineNumber = rand.Next(1, 10);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            if (mineNumber == 1)
            {
                button1.Text = "мина!";
                this.BackColor = Color.Red;
            }
            else
            {
                button1.Text = "0";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            button2.Enabled = false;
            if (mineNumber == 2)
            {
                button2.Text = "мина!";
                this.BackColor = Color.Red;
            }
            else
            {
                button2.Text = "0";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            button3.Enabled = false;
            if (mineNumber == 3)
            {
                button3.Text = "мина!";
                this.BackColor = Color.Red;
            }
            else
            {
                button3.Text = "0";
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            button4.Enabled = false;
            if (mineNumber == 4)
            {
                button4.Text = "мина!";
                this.BackColor = Color.Red;
            }
            else
            {
                button4.Text = "0";
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            button5.Enabled = false;
            if (mineNumber == 5)
            {
                button5.Text = "мина!";
                this.BackColor = Color.Red;
            }
            else
            {
                button5.Text = "0";
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            button6.Enabled = false;
            if (mineNumber == 6)
            {
                button6.Text = "мина!";
                this.BackColor = Color.Red;
            }
            else
            {
                button6.Text = "0";
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            button7.Enabled = false;
            if (mineNumber == 7)
            {
                button7.Text = "мина!";
                this.BackColor = Color.Red;
            }
            else
            {
                button7.Text = "0";
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            button8.Enabled = false;
            if (mineNumber == 8)
            {
                button8.Text = "мина!";
                this.BackColor = Color.Red;
            }
            else
            {
                button8.Text = "0";
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            button9.Enabled = false;
            if (mineNumber == 9)
            {
                button9.Text = "мина!";
                this.BackColor = Color.Red;
            }
            else
            {
                button9.Text = "0";
            }
        }
    }
}
