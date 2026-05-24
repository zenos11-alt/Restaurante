using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Restaurant_Management_System
{
    public partial class categoriesForm : UserControl
    {
        string connection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\zenos\Documents\RestaurantSystem.mdf;Integrated Security=True;Connect Timeout=30";
        public categoriesForm()
        {
            InitializeComponent();
            displayCategories();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (categories_category.Text == "" || categories_status.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor, preencha todos os campos.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                using (SqlConnection connect = new SqlConnection(connection))
                {

                    connect.Open();
                    string selectCategory = "SELECT * FROM categories WHERE category = @cat";

                    using (SqlCommand checkCat = new SqlCommand(selectCategory, connect))
                    {

                        checkCat.Parameters.AddWithValue("@cat", categories_category.Text.Trim());

                        SqlDataAdapter adapter = new SqlDataAdapter(checkCat);
                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        if (table.Rows.Count > 0)
                        {
                            MessageBox.Show($"Categoria '{categories_category.Text.Trim()}' já existe. Por favor, escolha outro nome.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            string insertData = "INSERT INTO categories (category, status, date_insert) VALUES(@cat, @status, @date)";

                            using (SqlCommand cmd = new SqlCommand(insertData, connect))
                            {
                                cmd.Parameters.AddWithValue("@cat", categories_category.Text.Trim());
                                cmd.Parameters.AddWithValue("@status", categories_status.SelectedItem.ToString());

                                DateTime today = DateTime.Now;
                                cmd.Parameters.AddWithValue("@date", today);

                                cmd.ExecuteNonQuery();

                                MessageBox.Show("A categoria foi adicionada com sucesso!", "Success message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                clearFields();

                            }
                        }
                    }
                }
            }
            displayCategories();

        }

        void clearFields()
        {
            categories_category.Clear();
            categories_status.SelectedIndex = -1;
            getID = 0;
        }

        private void categories_clearBtn_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        public void displayCategories()
        {
            categoriesList cData = new categoriesList();
            List<categoriesList> listData = cData.categoriesListsData();

            dataGridView1.DataSource = listData;
        }

        private int getID = 0;

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                getID = (int)row.Cells[0].Value;
                categories_category.Text = row.Cells[1].Value.ToString();
                categories_status.Text = row.Cells[2].Value.ToString();
            }
        }

        private void categories_updateBtn_Click(object sender, EventArgs e)
        {
            if (getID == 0)
            {

                MessageBox.Show("Selecione o primeiro item.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (MessageBox.Show($"Tem certeza que deseja atualizar este ID: {getID}?", "Confirmation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (SqlConnection connect = new SqlConnection(connection))
                    {
                        connect.Open();
                        string updateData = "UPDATE categories SET category = @cat, status = @status WHERE id = @id";
                        using (SqlCommand cmd = new SqlCommand(updateData, connect))
                        {
                            cmd.Parameters.AddWithValue("@id", getID);
                            cmd.Parameters.AddWithValue("@cat", categories_category.Text.Trim());
                            cmd.Parameters.AddWithValue("@status", categories_status.SelectedItem.ToString());
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("item atualizado com sucesso!", "Success message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            clearFields();
                        }
                        connect.Close();
                    }

                }
            }
            displayCategories();
        }

        private void categories_deleteBtn_Click(object sender, EventArgs e)
        {
            if(getID == 0)
            {
                MessageBox.Show("Selecione o primeiro item.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (MessageBox.Show($"Tem certeza que deseja excluir este ID: {getID}?", "Confirmation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (SqlConnection connect = new SqlConnection(connection))
                    {
                        connect.Open();
                        string updateData = "DELETE FROM categories WHERE id = @id";
                        using (SqlCommand cmd = new SqlCommand(updateData, connect))
                        {
                            cmd.Parameters.AddWithValue("@id", getID);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("A categoria foi excluída com sucesso!", "Success message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            clearFields();
                        }
                        connect.Close();
                    }
                }
            }
            displayCategories();
        }
    }
}