using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HESAP_MAKINESI_ILHAN_KAYA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            string op;
        }

        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void BTN_CE_Click(object sender, EventArgs e)
        {
            TXT_EKRAN.Text = "0";
        }

        private void BTN_C_Click(object sender, EventArgs e)
        {
            TXT_EKRAN.Text = null;
        }

        private void BTN_0_Click(object sender, EventArgs e)
        {
            if (TXT_EKRAN.Text == "0") ;
            {
                TXT_EKRAN.Text += "0";
            }


        }

        private void BTN_1_Click(object sender, EventArgs e)
        {
            if (TXT_EKRAN.Text == "0") ;
            {
                TXT_EKRAN.Text = null;
            }
        TXT_EKRAN.Text += "1";
        }

        private void BTN_2_Click(object sender, EventArgs e)
        {
            if (TXT_EKRAN.Text == "0") ;
            {
                TXT_EKRAN.Text = null;
            }
            TXT_EKRAN.Text += "2";
        }

        private void BTN_3_Click(object sender, EventArgs e)
        {
            if (TXT_EKRAN.Text == "0") ;
            {
                TXT_EKRAN.Text = null;
            }
            TXT_EKRAN.Text += "3";
        }

        private void BTN_4_Click(object sender, EventArgs e)
        {
            if (TXT_EKRAN.Text == "0") ;
            {
                TXT_EKRAN.Text = null;
            }
            TXT_EKRAN.Text += "4";
        }

        private void BTN_5_Click(object sender, EventArgs e)
        {
            if (TXT_EKRAN.Text == "0") ;
            {
                TXT_EKRAN.Text = null;
            }
            TXT_EKRAN.Text += "5";
        }

        private void BTN_6_Click(object sender, EventArgs e)
        {
            if (TXT_EKRAN.Text == "0") ;
            {
                TXT_EKRAN.Text = null;
            }
            TXT_EKRAN.Text += "6";
        }

        private void BTN_7_Click(object sender, EventArgs e)
        {
            if (TXT_EKRAN.Text == "0") ;
            {
                TXT_EKRAN.Text = null;
            }
            TXT_EKRAN.Text += "7";
        }

        private void BTN_8_Click(object sender, EventArgs e)
        {
            if (TXT_EKRAN.Text == "0") ;
            {
                TXT_EKRAN.Text = null;
            }
            TXT_EKRAN.Text += "8";
        }

        private void BTN_9_Click(object sender, EventArgs e)
        {
            if (TXT_EKRAN.Text == "0") ;
            {
                TXT_EKRAN.Text = null;
            }
            TXT_EKRAN.Text += "9";
        }
    }
}
