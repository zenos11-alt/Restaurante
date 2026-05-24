using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.IO;

namespace Restaurant_Management_System
{
    public partial class inventaryForm : UserControl
    {
        string connection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\zenos\Documents\RestaurantSystem.mdf;Integrated Security=True;Connect Timeout=30";
        public inventaryForm()
        {
            InitializeComponent();
            displayCategories();
            displayProducts();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        public void displayProducts()
        {
            productsList plist = new productsList();
            List<productsList> listData = plist.productsListsData();
            dataGridView1.DataSource = listData;
        }

        public void displayCategories()
        {
            inventory_category.Items.Clear();

            using (SqlConnection connect = new SqlConnection(connection))
            {
                connect.Open();

                string selectCat = "SELECT * FROM categories WHERE status = 'Ativo'";
                using (SqlCommand cmd = new SqlCommand(selectCat, connect))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        inventory_category.Items.Add(reader["category"]);
                    }
                }
            }
        }
        private void inventory_addBtn_Click(object sender, EventArgs e)
        {
            if (inventory_productID.Text == "" || inventory_productName.Text == "" || inventory_category.SelectedIndex == -1
                || inventory_stock.Text == "" || inventory_price.Text == "" || inventory_status.Text == "" || pictureBox1.Image == null)
            {
                MessageBox.Show("Por favor, preencha todos os campos.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                using (SqlConnection connect = new SqlConnection(connection))
                {
                    connect.Open();

                    string checkProductID = "SELECT * FROM products WHERE productid = @prodid";

                    using (SqlCommand checkproID = new SqlCommand(checkProductID, connect))
                    {
                        checkproID.Parameters.AddWithValue("@prodid", inventory_productID.Text.Trim());
                        SqlDataAdapter adapter = new SqlDataAdapter(checkproID);
                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        if (table.Rows.Count != 0)
                        {
                            MessageBox.Show($"{inventory_productID.Text.Trim()} já existe. Por favor, escolha outro.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;

                            string insertData = "INSERT INTO products (productid, productname, category, stock, price, status, image, date_insert)" +
                                " VALUES (@productid, @productname, @category, @stock, @price, @status, @image, @date)";

                            string relativePath = Path.Combine("products_directory", inventory_productID.Text.Trim() + ".jpg");
                            string path = Path.Combine(baseDirectory, relativePath);

                            using (SqlCommand cmd = new SqlCommand(insertData, connect))
                            {
                                cmd.Parameters.AddWithValue("@productid", inventory_productID.Text.Trim());
                                cmd.Parameters.AddWithValue("@productname", inventory_productName.Text.Trim());
                                cmd.Parameters.AddWithValue("@category", inventory_category.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@stock", Convert.ToInt32(inventory_stock.Text.Trim()));
                                cmd.Parameters.AddWithValue("@price", Convert.ToDouble(inventory_price.Text.Trim()));
                                cmd.Parameters.AddWithValue("@status", inventory_status.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@image", path);

                                DateTime today = DateTime.Now;
                                cmd.Parameters.AddWithValue("@date", today);

                                cmd.ExecuteNonQuery();
                                //
                                MessageBox.Show($"Produto '{inventory_productName.Text.Trim()}' adicionado com sucesso!", "Success message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                clearFields();
                            }
                        }

                    }
                }
            }

            displayProducts();
        }

        private void inventory_category_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void inventory_updateBtn_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tem certeza de que deseja atualizar este produto?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (getID == 0)
                {
                    MessageBox.Show("Clique em um produto para atualizar.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    using (SqlConnection connect = new SqlConnection(connection))
                    {
                        connect.Open();
                        string checkProductID = "SELECT * FROM products WHERE productid = @prodid";

                        using (SqlCommand checkProd = new SqlCommand(checkProductID, connect))
                        {
                            checkProd.Parameters.AddWithValue("@prodid", inventory_productID.Text.Trim());

                            SqlDataAdapter adapter = new SqlDataAdapter(checkProd);
                            DataTable table = new DataTable();

                            adapter.Fill(table);

                            if (table.Rows.Count >= 2)
                            {
                                MessageBox.Show(inventory_productID.Text.Trim() + " já existe. Por favor, escolha outro.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                string updateData = "UPDATE products SET productid = @prodid, productname = @prodname, category = @cat, stock = @stock, price = @price, status = @status,date_update = @data WHERE id = @id";

                                using (SqlCommand cmd = new SqlCommand(updateData, connect))
                                {
                                    cmd.Parameters.AddWithValue("@prodid", inventory_productID.Text.Trim());
                                    cmd.Parameters.AddWithValue("@prodname", inventory_productName.Text.Trim());
                                    cmd.Parameters.AddWithValue("@cat", inventory_category.SelectedItem.ToString());
                                    cmd.Parameters.AddWithValue("@stock", Convert.ToInt32(inventory_stock.Text.Trim()));
                                    cmd.Parameters.AddWithValue("@price", Convert.ToDouble(inventory_price.Text.Trim()));
                                    cmd.Parameters.AddWithValue("@status", inventory_status.SelectedItem.ToString());
                                    DateTime today = DateTime.Now;
                                    cmd.Parameters.AddWithValue("@data", today);
                                    cmd.Parameters.AddWithValue("@id", getID);
                                    cmd.ExecuteNonQuery();
                                    MessageBox.Show($"Produto '{inventory_productName.Text.Trim()}' atualizado com sucesso!", "Success message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    clearFields();
                                }
                            }
                        }
                    }
                }
            }
            displayProducts();
        }
        //
        // DECLARE NO TOPO DA CLASSE
        private string importedImagePath = "";
        private void inventory_importBtn_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    // Caminho original da imagem escolhida
                    importedImagePath = dialog.FileName;

                    // Diretório base do app
                    string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;

                    // Pasta products_directory
                    string productsFolder = Path.Combine(baseDirectory, "products_directory");

                    // Cria a pasta se não existir
                    if (!Directory.Exists(productsFolder))
                    {
                        Directory.CreateDirectory(productsFolder);
                    }

                    // Nome final da imagem usando o ProductID
                    string destinationPath = Path.Combine(
                        productsFolder,
                        inventory_productID.Text.Trim() + Path.GetExtension(importedImagePath)
                    );

                    // Copia automaticamente para products_directory
                    File.Copy(importedImagePath, destinationPath, true);

                    // Atualiza caminho para salvar no banco
                    importedImagePath = destinationPath;

                    // Exibe imagem no PictureBox
                    pictureBox1.Image = Image.FromFile(importedImagePath);

                    MessageBox.Show("Imagem importada com sucesso!", "Sucesso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao importar imagem: {ex.Message}",
                    "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //

        void clearFields()
        {
            inventory_productID.Clear();
            inventory_productName.Clear();
            inventory_category.SelectedIndex = -1;
            inventory_stock.Clear();
            inventory_price.Clear();
            inventory_status.SelectedIndex = -1;
            pictureBox1.Image = null;
            getID = 0;
        }
        private void inventory_clearBtn_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        private int getID = 0;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                getID = (int)row.Cells[0].Value;
                inventory_productID.Text = row.Cells[1].Value.ToString();
                inventory_productName.Text = row.Cells[2].Value.ToString();
                inventory_category.Text = row.Cells[3].Value.ToString();
                inventory_stock.Text = row.Cells[4].Value.ToString();
                inventory_price.Text = row.Cells[5].Value.ToString();
                inventory_status.Text = row.Cells[6].Value.ToString();

                string imagePath = row.Cells[7].Value.ToString();

                try
                {
                    if (imagePath != null)
                    {
                        pictureBox1.Image = Image.FromFile(imagePath);
                    }
                    else
                    {
                        pictureBox1.Image = null;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao carregar a imagem: {ex}", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void inventory_deleteBtn_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tem certeza de que deseja apagar este produto?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (getID == 0)
                {
                    MessageBox.Show("Clique em um produto para atualizar.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    using (SqlConnection connect = new SqlConnection(connection))
                    {
                        connect.Open();
                       
                                string updateData = "DELETE FROM products WHERE id = @id";

                                using (SqlCommand cmd = new SqlCommand(updateData, connect))
                                {                                    
                                    cmd.Parameters.AddWithValue("@id", getID);
                                    cmd.ExecuteNonQuery();
                                    MessageBox.Show($"Produto '{inventory_productName.Text.Trim()}' apagado com sucesso!", "Success message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    clearFields();
                                }
                            }
                        }
                    }
            displayProducts();
        }
    }
}
