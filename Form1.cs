using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace C_RikiRahmanDhiyaUlhaq
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            string name = "";

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Silakan masukkan username dan password.", "Input Kosong", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-MOUI7DH\SQLEXPRESS;Initial Catalog=loginapp;Integrated Security=True;TrustServerCertificate=True"))
                {
                    string query = "SELECT * FROM [Users] WHERE username = @username AND password = @password";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        conn.Open();
                        int count = Convert.ToInt32(cmd.ExecuteScalar());


                        if (count > 0)
                        {
                            MessageBox.Show("Login berhasil!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    name = reader.GetString(3);
                                    Home f2 = new Home(name);
                                    this.Hide();
                                    f2.ShowDialog();
                                    this.Show();

                                    txtUsername.Clear();
                                    txtPassword.Clear();
                                }
                            }

                        }
                        else
                        {
                            MessageBox.Show("Username atau password salah.", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}