using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace Restaurant_Management_System
{
    public partial class signupForm : Form
    {
        string connection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\zenos\Documents\RestaurantSystem.mdf;Integrated Security=True;Connect Timeout=30";
        public signupForm()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();

            this.Hide();
        }

        private void signupForm_Load(object sender, EventArgs e)
        {

        }

        private void close_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tem certeza de que deseja fechar o app?", "Mensagem de confirmacao", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void signup_btn_Click(object sender, EventArgs e)
        {
            using (SqlConnection connect = new SqlConnection(connection))
            {
                connect.Open();

                string checkUsername = "SELECT * FROM users WHERE username = @usern";

                using (SqlCommand checkUsern = new SqlCommand(checkUsername, connect))
                {
                     checkUsern.Parameters.AddWithValue("@usern", signup_username.Text.Trim());

                    SqlDataAdapter adapter = new SqlDataAdapter(checkUsern);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    if (table.Rows.Count != 0)
                    {
                        MessageBox.Show($"Username '{signup_username.Text.Trim()}' já existe. Por favor, escolha outro.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    } 
                    else if (signup_password.Text.Trim().Length < 8)
                    {
                        MessageBox.Show("Senha invalida. Deve possuir 8 caracteres.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else if (signup_password.Text.Trim() != signup_confirmPassword.Text.Trim())
                    {
                        MessageBox.Show("As senhas não coincidem. Por favor, tente novamente.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        string insertData ="INSERT INTO users (username,password,status, data_created ) VALUES (@username, @password, @status, @data_created)";

                        using(SqlCommand cmd = new SqlCommand(insertData, connect))
                        {
                            cmd.Parameters.AddWithValue("@username", signup_username.Text.Trim());
                            cmd.Parameters.AddWithValue("@password", signup_password.Text.Trim());
                            cmd.Parameters.AddWithValue("@status", "Active");

                            DateTime today = DateTime.Now;
                            cmd.Parameters.AddWithValue("@data_created", today);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Cadastro feito com sucesso!", "Mensagem Informativa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            
                            Form1 loginForm = new Form1();
                            loginForm.Show();
                            this.Hide();
                        }
                    }
                }
        }
        }
        private void signup_showPassword_CheckedChanged(object sender, EventArgs e)
        {
            signup_password.PasswordChar = signup_showPassword.Checked ? '\0' : '•';
            signup_confirmPassword.PasswordChar = signup_showPassword.Checked ? '\0' : '•';
        }
    }
}
