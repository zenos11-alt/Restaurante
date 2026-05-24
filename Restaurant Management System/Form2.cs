using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Restaurant_Management_System
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            dashboardForm1.Visible = false;
            shopForm1.Visible = false;
            inventaryForm1.Visible = true;
            categoriesForm1.Visible = false;
            customersForm1.Visible = false;
        }

        private void close_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tem certeza de que deseja fechar o app?", "Mensagem de confirmacao", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tem certeza de que deseja deslogar a conta?", "Mensagem de confirmacao", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Hide();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dashboardForm1.Visible = true;
            shopForm1.Visible = false;
            inventaryForm1.Visible = false;
            categoriesForm1.Visible = false;
            customersForm1.Visible = false;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dashboardForm1_Load(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void inventaryForm1_Load(object sender, EventArgs e)
        {

        }

        private void shop_btn_Click(object sender, EventArgs e)
        {
            dashboardForm1.Visible = false;
            shopForm1.Visible = true;
            inventaryForm1.Visible = false;
            categoriesForm1.Visible = false;
            customersForm1.Visible = false;
        }

        private void categories_btn_Click(object sender, EventArgs e)
        {
            dashboardForm1.Visible = false;
            shopForm1.Visible = false;
            inventaryForm1.Visible = false;
            categoriesForm1.Visible = true;
            customersForm1.Visible = false;
        }

        private void customers_btn_Click(object sender, EventArgs e)
        {
            dashboardForm1.Visible = false;
            shopForm1.Visible = false;
            inventaryForm1.Visible = false;
            categoriesForm1.Visible = false;
            customersForm1.Visible = true;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void shopForm1_Load(object sender, EventArgs e)
        {

        }
    }
}
