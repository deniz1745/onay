using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace modul3_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGoster_Click(object sender, EventArgs e)
        {
            lstPlan.Items.Clear();

            int kat;

            if (int.TryParse(txtKat.Text, out kat))
            {
                if (kat == 0)
                {
                    lstPlan.Items.Add("Zemin Kat:");
                    lstPlan.Items.Add("Muhasebe Laboratuvarı");
                }
                else if (kat == 1)
                {
                    lstPlan.Items.Add("1. Kat:");
                    lstPlan.Items.Add("10-A Sınıfı");
                    lstPlan.Items.Add("10-B Sınıfı");
                }
                else if (kat == 2)
                {
                    lstPlan.Items.Add("2. Kat:");
                    lstPlan.Items.Add("10-C Sınıfı");
                }
                else if (kat == 3)
                {
                    lstPlan.Items.Add("3. Kat:");
                    lstPlan.Items.Add("Kütüphane");
                    lstPlan.Items.Add("Rehberlik Odası");
                }
                else
                {
                    MessageBox.Show("Lütfen 0-3 arasında bir kat numarası giriniz...");
                }
            }
            else
            {
                MessageBox.Show("Lütfen geçerli bir sayı giriniz...");
            }
        }
    }
}
