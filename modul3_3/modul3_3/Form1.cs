using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace modul3_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            int a = Convert.ToInt32(txtBirinci.Text);
            int b = Convert.ToInt32(txtIkinci.Text);

            int toplam = 0;
            int i = a;

           
            for (i = a; i <= b; i++)
            {
                toplam += i;
            }

            txtSonuc.Text = toplam.ToString();

        }
    }
}
