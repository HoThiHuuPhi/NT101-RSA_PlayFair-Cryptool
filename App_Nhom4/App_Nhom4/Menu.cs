using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace App_Nhom4
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void btn_playfair_Click(object sender, EventArgs e)
        {
            Playfair playfair = new Playfair();
            playfair.FormClosed += (s, args) => this.Show();
            playfair.Show();
            this.Hide();
        }


        private void Menu_Load(object sender, EventArgs e)
        {

        }

        private void btn_rsa_Click_1(object sender, EventArgs e)
        {
            RSA rSA = new RSA();
            rSA.FormClosed += (s, args) => this.Show();
            rSA.Show();
            this.Hide();
        }
    }
}
