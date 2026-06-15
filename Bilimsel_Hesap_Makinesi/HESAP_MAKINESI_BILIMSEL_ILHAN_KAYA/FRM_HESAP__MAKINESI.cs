using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HESAP_MAKINESI_BILIMSEL_ILHAN_KAYA
{
    public partial class FRM_HESAP__MAKINESI : Form
    {
        public FRM_HESAP__MAKINESI()
        {
            InitializeComponent();
        }
        public bool ONDALIK = false;
        public bool ONDALIK_OK = true;
        public int DIGIT_COUNT = 0;

        public bool PARAMETRE_A_OK = false;
        public bool PARAMETRE_B_OK = false;
        public bool PARAMETRE_A_EK = false;
        public bool PARAMETRE_B_EK = false;

        public decimal PARAMETRE_A, PARAMETRE_B, SONUC;

        private void BTN_CE_Click(object sender, EventArgs e)
        {
            TXT_EKRAN.Text = "0";
            ONDALIK_OK = true;
        }

        private void BTN_C_Click(object sender, EventArgs e)
        {
            PARAMETRE_A_OK = false;
            PARAMETRE_A_EK = false;
            ISLEM_OPERATORU = "NOP";
            LBL_ISLEM_OPERATORU.Text = ISLEM_OPERATORU;

            this.BTN_CE_Click((object)sender, e);
        }

        private void BTN_0_Click(object sender, EventArgs e)
        {
            Button GelenButton = (Button)sender;

            try
            {
                if (PARAMETRE_A_EK)
                {
                    TXT_EKRAN.Text = "0";
                    PARAMETRE_A_EK = false;
                }

                if (TXT_EKRAN.Text.Length - DIGIT_COUNT < 20)
                {
                    if (ONDALIK)
                    {
                        TXT_EKRAN.Text = TXT_EKRAN.Text + "," + GelenButton.Text;
                        DIGIT_COUNT++;
                        ONDALIK = false;
                    }
                    else
                    {
                        if (decimal.Parse(TXT_EKRAN.Text) == 0)
                        {
                            if (ONDALIK_OK)
                                TXT_EKRAN.Text = GelenButton.Text;
                            else
                                TXT_EKRAN.Text += GelenButton.Text;
                        }
                        else
                        {
                            TXT_EKRAN.Text += GelenButton.Text;
                        }
                    }
                }
            }
            catch
            {
                this.BTN_C_Click((object)sender, e);
                TXT_EKRAN.Text = GelenButton.Text;
            }
        }

        private void BTN_ONDALIK_Click(object sender, EventArgs e)
        {
            if(ONDALIK_OK)
            {
                ONDALIK=true;
                ONDALIK_OK=false;
            }
        }

        private void BTN_NEGATIF_Click(object sender, EventArgs e)
        {
            try
            {
                if (decimal.Parse(TXT_EKRAN.Text) != 0)
                {
                    TXT_EKRAN.Text = (decimal.Parse(TXT_EKRAN.Text) * -1).ToString();

                    if (decimal.Parse(TXT_EKRAN.Text) < 0)
                    {
                        DIGIT_COUNT++;
                    }
                    else
                    {
                        DIGIT_COUNT--;
                    }
                }
            }
            catch
            {
                this.BTN_C_Click((object)sender, e);
                
            }
        }

        private void BTN_GERI_SIL_Click(object sender, EventArgs e)
        {
            String TXT_EKRAN_TMP = "";

            for (int I = 0; I < TXT_EKRAN.Text.Length - 1; I++)
            {
                TXT_EKRAN_TMP += TXT_EKRAN.Text[I];
            }

            TXT_EKRAN.Text = TXT_EKRAN_TMP;

            if (TXT_EKRAN.Text.Length == 0)
            {
                TXT_EKRAN.Text = "0";
            }
        }

        private void FRM_HESAP_MAKINESI_ILHAN_KAYA_KeyDown(object sender, KeyEventArgs e)
        {
            MessageBox.Show(e.KeyValue.ToString());
        }

        private void BTN_X_KARE_Click(object sender, EventArgs e)
        {
            try
            {
                PARAMETRE_A = decimal.Parse(TXT_EKRAN.Text);
                SONUC = (decimal)Math.Pow((double)PARAMETRE_A, 2.0);
                TXT_EKRAN.Text = SONUC.ToString();
            }
            catch
            {
                TXT_EKRAN.Text = "HATA !";
            }
        }

        private void BTN_10_X_Click(object sender, EventArgs e)
        {
            try
            {
                PARAMETRE_A = decimal.Parse(TXT_EKRAN.Text);
                SONUC = (decimal)Math.Pow(10, (double)PARAMETRE_A);
                TXT_EKRAN.Text = SONUC.ToString();
            }
            catch
            {
                TXT_EKRAN.Text = "HATA !";
            }
        }

        private void BTN_X_Y_Click(object sender, EventArgs e)
        {
            try
            {
                PARAMETRE_A = decimal.Parse(TXT_EKRAN.Text);
                PARAMETRE_A_OK = true;
                PARAMETRE_A_EK = true;

                ISLEM_OPERATORU = "X_USSU_Y";
                LBL_ISLEM_OPERATORU.Text = TXT_EKRAN.Text + " " + ISLEM_OPERATORU;

                ONDALIK_OK = true;
            }
            catch
            {
                this.BTN_C_Click((object)sender, e);
            }
        }

        private void BTN_KARE_KOK_X_Click(object sender, EventArgs e)
        {
            try
            {
                PARAMETRE_A = decimal.Parse(TXT_EKRAN.Text);
                SONUC = (decimal)Math.Pow((double)PARAMETRE_A, 0.5);
                TXT_EKRAN.Text = SONUC.ToString();
            }
            catch
            {
                TXT_EKRAN.Text = "HATA !";
            }
        }

        private void BTN_Y_KOK_X_Click(object sender, EventArgs e)
        {
            try
            {
                PARAMETRE_A = decimal.Parse(TXT_EKRAN.Text);
                PARAMETRE_A_OK = true;
                PARAMETRE_A_EK = true;

                ISLEM_OPERATORU = "Y_KOK_X";
                LBL_ISLEM_OPERATORU.Text = TXT_EKRAN.Text + " " + ISLEM_OPERATORU;

                ONDALIK_OK = true;
            }
            catch
            {
                this.BTN_C_Click((object)sender, e);
            }
        }

        private void BTN_PI_Click(object sender, EventArgs e)
        {
            TXT_EKRAN.Text=Math.PI.ToString();
        }

        private void BTN_1_BOLU_X_Click(object sender, EventArgs e)
        {
            try
            {
                PARAMETRE_A=decimal.Parse(TXT_EKRAN.Text);
                SONUC = 1 / PARAMETRE_A;
                TXT_EKRAN.Text=SONUC.ToString();
            }
            catch
            {
                TXT_EKRAN.Text = "HATA!";
            }
        }

        private void BTN_MUTLAK_DEGER_X_Click(object sender, EventArgs e)
        {
            try
            {
                PARAMETRE_A = decimal.Parse(TXT_EKRAN.Text);

                if (PARAMETRE_A < 0)
                    SONUC = -1 * PARAMETRE_A;
                else
                    SONUC = PARAMETRE_A;
                TXT_EKRAN.Text = SONUC.ToString();
            }
            catch
            {
                TXT_EKRAN.Text = "HATA";
            }
        }

        private void BTN_X_FAKTORIYEL_Click(object sender, EventArgs e)
        {
            try
            {
                PARAMETRE_A = decimal.Parse(TXT_EKRAN.Text);
                SONUC = 1;
                for (decimal SAYAC = 2; SAYAC <= PARAMETRE_A; SAYAC++)
                    SONUC *= SAYAC;                                

                TXT_EKRAN.Text = SONUC.ToString();
            }
            catch
            {
                TXT_EKRAN.Text = "HATA !";
            }
        }

        private void BTN_MOD_Click(object sender, EventArgs e)
        {
            try
            {
                PARAMETRE_A = decimal.Parse(TXT_EKRAN.Text);
                PARAMETRE_A_OK = true;
                PARAMETRE_A_EK = true;

                ISLEM_OPERATORU = "MOD";
                LBL_ISLEM_OPERATORU.Text = TXT_EKRAN.Text + " " + ISLEM_OPERATORU;

                ONDALIK_OK = true;
            }
            catch
            {
                this.BTN_C_Click((object)sender, e);
            }
        }

        private void BTN_EXP_Click(object sender, EventArgs e)
        {
            try
            {
                PARAMETRE_A = decimal.Parse(TXT_EKRAN.Text);
                SONUC = (decimal)Math.Exp((double)PARAMETRE_A);
                TXT_EKRAN.Text = SONUC.ToString();
            }
            catch
            {
                TXT_EKRAN.Text = "HATA !";
            }
        }

        private void BTN_LOG_Click(object sender, EventArgs e)
        {
            try
            {
                PARAMETRE_A = decimal.Parse(TXT_EKRAN.Text);
                SONUC = (decimal)Math.Log10((double)PARAMETRE_A);
                TXT_EKRAN.Text = SONUC.ToString();
            }
            catch
            {
                TXT_EKRAN.Text = "HATA !";
            }
        }

        private void BTN_LN_Click(object sender, EventArgs e)
        {
            try
            {
                PARAMETRE_A = decimal.Parse(TXT_EKRAN.Text);
                SONUC = (decimal)Math.Log((double)PARAMETRE_A);
                TXT_EKRAN.Text = SONUC.ToString();
            }
            catch
            {
                TXT_EKRAN.Text = "HATA !";
            }
        }

        private void BTN_E_Click(object sender, EventArgs e)
        {
            TXT_EKRAN.Text = Math.E.ToString();
        }

        private void BTN_ESITTIR_Click(object sender, EventArgs e)
        {
            if (PARAMETRE_A_OK)
            {
                if (ISLEM_OPERATORU == "+")
                {
                    try
                    {
                        PARAMETRE_B = decimal.Parse(TXT_EKRAN.Text);
                        SONUC = PARAMETRE_A + PARAMETRE_B;
                        TXT_EKRAN.Text = SONUC.ToString();
                    }
                    catch
                    {
                        TXT_EKRAN.Text = "HATA !";
                    }

                }

                if (ISLEM_OPERATORU == "-")
                {
                    try
                    {
                        PARAMETRE_B = decimal.Parse(TXT_EKRAN.Text);
                        SONUC = PARAMETRE_A - PARAMETRE_B;
                        TXT_EKRAN.Text = SONUC.ToString();
                    }
                    catch
                    {
                        TXT_EKRAN.Text = "HATA !";
                    }
                }

                if (ISLEM_OPERATORU == "×")
                {
                    try
                    {
                        PARAMETRE_B = decimal.Parse(TXT_EKRAN.Text);
                        SONUC = PARAMETRE_A * PARAMETRE_B;
                        TXT_EKRAN.Text = SONUC.ToString();
                    }
                    catch
                    {
                        TXT_EKRAN.Text = "HATA !";
                    }
                }

                if (ISLEM_OPERATORU == "÷")
                {
                    try
                    {
                        PARAMETRE_B = decimal.Parse(TXT_EKRAN.Text);
                        SONUC = PARAMETRE_A / PARAMETRE_B;
                        TXT_EKRAN.Text = SONUC.ToString();
                    }
                    catch
                    {
                        TXT_EKRAN.Text = "HATA !";
                    }

                }

                if (ISLEM_OPERATORU == "X_USSU_Y")
                {
                    try
                    {
                        PARAMETRE_B = decimal.Parse(TXT_EKRAN.Text);
                        SONUC = (decimal)Math.Pow((double)PARAMETRE_A, (double)PARAMETRE_B);
                        TXT_EKRAN.Text = SONUC.ToString();
                    }
                    catch
                    {
                        TXT_EKRAN.Text = "HATA !";
                    }

                }

                if (ISLEM_OPERATORU == "Y_KOK_X")
                {
                    try
                    {
                        PARAMETRE_B = decimal.Parse(TXT_EKRAN.Text);
                        SONUC = (decimal)Math.Pow((double)PARAMETRE_B, (double)(1 / PARAMETRE_A));
                        TXT_EKRAN.Text = SONUC.ToString();
                    }
                    catch
                    {
                        TXT_EKRAN.Text = "HATA !";
                    }

                }

                if (ISLEM_OPERATORU == "MOD")
                {
                    try
                    {
                        PARAMETRE_B = decimal.Parse(TXT_EKRAN.Text);
                        SONUC = PARAMETRE_A % PARAMETRE_B;
                        TXT_EKRAN.Text = SONUC.ToString();
                    }
                    catch
                    {
                        TXT_EKRAN.Text = "HATA !";
                    }

                }

                PARAMETRE_A_OK = false;
                PARAMETRE_A_EK = false;
                ONDALIK_OK = true;
                LBL_ISLEM_OPERATORU.Text = PARAMETRE_A.ToString() + " " + ISLEM_OPERATORU + " " + PARAMETRE_B.ToString() + " = ";
                ISLEM_OPERATORU = "NOP";
            }
        }

        private void BTN_ARTI_Click(object sender, EventArgs e)
        {
            try
            {
                PARAMETRE_A = decimal.Parse(TXT_EKRAN.Text);
                PARAMETRE_A_OK = true;
                PARAMETRE_A_EK = true;

                Button GelenButton = (Button)sender;

                ISLEM_OPERATORU = GelenButton.Text;
                LBL_ISLEM_OPERATORU.Text = TXT_EKRAN.Text + " " + ISLEM_OPERATORU;

                ONDALIK_OK = true;
            }
            catch
            {
                this.BTN_C_Click((object)sender, e);
            }
        }

        public String ISLEM_OPERATORU = "NOP";

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
