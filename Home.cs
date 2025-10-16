using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C_RikiRahmanDhiyaUlhaq
{
    public partial class Home : Form
    {
        private string nama;
        public Home(string name)
        {
            InitializeComponent();
            nama = name;
        }

        private void Home_Load(object sender, EventArgs e)
        {
            label2.Text = nama;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Apakah Anda yakin ingin logout?",
                "Konfirmasi Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                this.Hide();

                Form1 loginForm = new Form1();
                loginForm.Show();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
