using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.IO;

namespace Restaurant_Management_System
{
    public partial class shopForm : UserControl
    {
        string connection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\zenos\Documents\RestaurantSystem.mdf;Integrated Security=True;Connect Timeout=30";
        public shopForm()
        {
            InitializeComponent();
            loadProducts();
        }

        public void cardItens(int id, string productname, string stock, string price, Image image, string productid, string category, string quantity)
        {
            var card = new cardProduct()
            {
                Id = id,
                ProductName = productname,
                ProductStock = stock,
                ProductPrice = price,
                ProductImage = image,
                ProductId = productid,
                Category = category,
                productQuantity = quantity,
            };

            flowLayoutPanel1.Controls.Add(card);

            card.selectCard += (q, w) =>
            {
                var selectedCard = (cardProduct)q;
                bool flag = false;

                // Verifica se a quantidade é numérica
                if (!int.TryParse(selectedCard.productQuantity, out int quantity))
                {
                    MessageBox.Show(
                        "Por favor, insira apenas números na quantidade do produto.",
                        "Erro de Entrada",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return; // Interrompe a execução
                }

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Cells["id"].Value != null && (int)row.Cells["id"].Value == selectedCard.Id)
                    {
                        decimal getPrice = Convert.ToDecimal(selectedCard.ProductPrice.Replace("$", ""));
                        int getquantity = Convert.ToInt32(selectedCard.productQuantity);

                        row.Cells["QTY"].Value = quantity;
                        flag = true;
                        break;
                    }
                }

                if (!flag)
                {
                    decimal getPrice = Convert.ToDecimal(selectedCard.ProductPrice.Replace("$", ""));
                    int getquantity = Convert.ToInt32(selectedCard.productQuantity);
                    dataGridView1.Rows.Add(selectedCard.Id, selectedCard.ProductName, getquantity, getPrice * getquantity);
                }
                updateTotalPrice();
            };
        }

        private void updateTotalPrice()
        {
            decimal totalprice = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["id"].Value != null)
                {
                    decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
                    totalprice += price;
                }
            }
            shop_total.Text = $"${totalprice:F2}";
        }

        public void loadProducts()
        {
            try
            {
                using (SqlConnection connect = new SqlConnection(connection))
                {
                    connect.Open();
                    string selectData = "SELECT * FROM products";

                    using (SqlCommand cmd = new SqlCommand(selectData, connect))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        flowLayoutPanel1.Controls.Clear();

                        foreach (DataRow row in table.Rows)
                        {
                            int id = row["id"] != DBNull.Value ? (int)row["id"] : 0;
                            string productname = row["productname"] != DBNull.Value ? row["productname"].ToString() : "N/A";
                            string stock = row["stock"] != DBNull.Value ? row["stock"].ToString() : "0";
                            string price = row["price"] != DBNull.Value ? $"${row["price"].ToString()}" : "0.00";
                            string productid = row["productid"] != DBNull.Value ? row["productid"].ToString() : "N/A";
                            string category = row["category"] != DBNull.Value ? row["category"].ToString() : "N/A";

                            Image image = null;

                            if (row["image"] != DBNull.Value)
                            {
                                string imagePath = row["image"].ToString();
                                if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                                {
                                    try
                                    {
                                        image = Image.FromFile(imagePath);
                                    }
                                    catch (Exception exx)
                                    {
                                        image = null;
                                    }
                                }

                                cardItens(id, productname, stock, price, image, productid, category, "");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:{ex}", "Mensagem de erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void shop_change_Enter(object sender, EventArgs e)
        {
            try
            {
                // Evita validar quando o campo estiver vazio ao clicar
                if (string.IsNullOrWhiteSpace(shop_change.Text))
                {
                    check = false;
                    return;
                }

                // Remove símbolo de moeda, espaços e usa cultura correta
                string totalText = shop_total.Text.Replace("$", "").Trim();
                string changeText = shop_change.Text.Trim();

                // Tenta converter valores
                if (decimal.TryParse(totalText, out decimal getTotal) &&
                    decimal.TryParse(changeText, out decimal getChange))
                {
                    // O valor pago precisa ser MAIOR ou IGUAL ao total
                    if (getChange < getTotal)
                    {
                        MessageBox.Show("Valor inválido", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        check = false;
                    }
                    else
                    {
                        shop_amount.Text = $"${(getChange - getTotal):0.00}";
                        check = true;
                    }
                }
                else
                {
                    check = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro: {ex.Message}", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                check = false;
            }
        }

        bool check = false;

        private void shop_change_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    decimal getTotal;
                    decimal getChange;

                    // Validação sem alterar estrutura
                    bool totalValid = decimal.TryParse(shop_total.Text.Replace("$", "").Trim(), out getTotal);
                    bool changeValid = decimal.TryParse(shop_change.Text.Trim(), out getChange);

                    if (totalValid && changeValid)
                    {
                        // Valor pago precisa cobrir o total
                        if (getChange < getTotal)
                        {
                            MessageBox.Show("Valor Invalido", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            check = false;
                        }
                        else
                        {
                            check = true;
                            shop_amount.Text = $"${(getChange - getTotal):0.00}";
                        }
                    }
                    else
                    {
                        MessageBox.Show("Digite apenas números válidos.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        check = false;
                    }

                    e.SuppressKeyPress = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    check = false;
                }
            }
        }

        private void shop_placeOrderBtn_Click(object sender, EventArgs e)
        {
            // Revalida automaticamente ao confirmar
            decimal getTotal;
            decimal getChange;

            bool totalValid = decimal.TryParse(shop_total.Text.Replace("$", "").Trim(), out getTotal);
            bool changeValid = decimal.TryParse(shop_change.Text.Trim(), out getChange);

            if (!totalValid || !changeValid || getChange < getTotal)
            {
                check = false;
            }
            else
            {
                check = true;
                shop_amount.Text = $"${(getChange - getTotal):0.00}";
            }

            if (!check)
            {
                MessageBox.Show("Valor Invalido", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (MessageBox.Show("Deseja confirmar o pedido?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (SqlConnection connect = new SqlConnection(connection))
                    {
                        connect.Open();

                        string countData = "SELECT COUNT(*) FROM orders";

                        int count = 1;

                        using (SqlCommand cData = new SqlCommand(countData, connect))
                        {
                            count = Convert.ToInt32(cData.ExecuteScalar()) + 1;
                        }

                        List<String> productIds = new List<String>();
                        List<String> quantities = new List<String>();
                        List<String> prices = new List<String>();

                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            if (row.Cells["id"] != null && row.Cells["QTY"] != null && row.Cells["price"] != null &&
                                row.Cells["id"].Value != null && row.Cells["QTY"].Value != null && row.Cells["price"].Value != null)
                            {
                                productIds.Add(row.Cells["id"].Value.ToString());
                                quantities.Add(row.Cells["QTY"].Value.ToString());
                                prices.Add(row.Cells["price"].Value.ToString());
                            }
                        }

                        string productIdsStr = string.Join(",", productIds);
                        string quantitiesStr = string.Join(",", quantities);
                        string pricesStr = string.Join(",", prices);

                        decimal totalAmount = Convert.ToDecimal(shop_total.Text.Replace("$", ""));

                        string insertData = "INSERT INTO orders (customerid, productids, quantities, prices, total, data_order) VALUES(@cid, @pid, @qty, @price, @total, @data)";

                        using (SqlCommand cmd = new SqlCommand(insertData, connect))
                        {
                            cmd.Parameters.AddWithValue("@cid", $"CID-{count}");
                            cmd.Parameters.AddWithValue("@pid", productIdsStr);
                            cmd.Parameters.AddWithValue("@qty", quantitiesStr);
                            cmd.Parameters.AddWithValue("@price", pricesStr);
                            cmd.Parameters.AddWithValue("@total", totalAmount);

                            DateTime today = DateTime.Now;

                            cmd.Parameters.AddWithValue("@data", today);

                            int rowAffected = cmd.ExecuteNonQuery();

                            if (rowAffected > 0)
                            {
                                for (int q = 0; q < productIds.Count; q++)
                                {
                                    string selectStock = "SELECT stock FROM products WHERE id = @id";
                                    int currentStock = 0;

                                    using (SqlCommand getSD = new SqlCommand(selectStock, connect))
                                    {
                                        getSD.Parameters.AddWithValue("@id", productIds[q]);

                                        object result = getSD.ExecuteScalar();

                                        if (result != null)
                                        {
                                            currentStock = Convert.ToInt32(result);
                                        }
                                    }

                                    int newStock = currentStock - Convert.ToInt32(quantities[q]);

                                    if (newStock < 0)
                                    {
                                        MessageBox.Show($"Estoque insuficiente para o produto {productIds[q]}. Estoque atual: {currentStock}, Quantidade solicitada: {quantities[q]}", "Erro de Estoque", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return;
                                    }

                                    {
                                        newStock = 0; // Evita estoque negativo
                                    }

                                    string updateData = "UPDATE products SET stock = @qty WHERE id = @id";
                                    using (SqlCommand updateCmd = new SqlCommand(updateData, connect))
                                    {
                                        updateCmd.Parameters.AddWithValue("@qty", newStock);
                                        updateCmd.Parameters.AddWithValue("@id", productIds[q]);
                                        updateCmd.ExecuteNonQuery();
                                    }
                                }

                                MessageBox.Show("Pedido realizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Falha ao realizar o pedido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
        }

        private void shop_change_TextChanged(object sender, EventArgs e)
        {

        }

        private int rowIndex = 0;
        private void shop_receiptBtn_Click(object sender, EventArgs e)
        {
            printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(printDocument1_PrintPage);
            printDocument1.BeginPrint += new System.Drawing.Printing.PrintEventHandler(printDocument1_BeginPrint);

            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            rowIndex = 0;
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            float y = 0;
            int count = 0;
            int colWidth = 120;
            int headerMagin = 10;
            int tableMargin = 20;

            Font font = new Font("Arial", 12);
            Font bold = new Font("Arial", 12, FontStyle.Bold);
            Font headerFont = new Font("Arial", 16, FontStyle.Bold);
            Font labelFont = new Font("Arial", 14, FontStyle.Bold);

            float margin = e.MarginBounds.Top;

            StringFormat alignCenter = new StringFormat();
            alignCenter.Alignment = StringAlignment.Center;
            alignCenter.LineAlignment = StringAlignment.Center;

            string headerText = "Restaurante";
            y = (margin + count * headerFont.GetHeight(e.Graphics) + headerMagin);
            e.Graphics.DrawString(headerText, headerFont, Brushes.Black, e.MarginBounds.Left + (dataGridView1.Columns.Count / 2) * colWidth, y , alignCenter);

            count++;
            y += tableMargin;

            string[] header = {"PID", "Nome", "Quantidade", "Preço"};

            for(int q = 0; q < header.Length; q++)
            {
                y = margin + count * bold.GetHeight(e.Graphics) + tableMargin;
                e.Graphics.DrawString(header[q], bold, Brushes.Black, e.MarginBounds.Left + q * colWidth, y , alignCenter);
            }
            count++;

            float rSpace = e.MarginBounds.Bottom - y;

            while(rowIndex < dataGridView1.Rows.Count)
            {
                DataGridViewRow row = dataGridView1.Rows[rowIndex];

                for(int q = 0; q < dataGridView1.Columns.Count; q++)
                {
                    object cellValue = row.Cells[q].Value;
                    string cell = (cellValue != null) ? cellValue.ToString() : string.Empty;

                    y = margin + count * font.GetHeight(e.Graphics) + tableMargin;
                    e.Graphics.DrawString(cell, font, Brushes.Black, e.MarginBounds.Left + q * colWidth, y , alignCenter);
                }
                count++;
                rowIndex++;

                if (y + font.GetHeight(e.Graphics) > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }
            }
            int labelMargin = (int)Math.Min(rSpace, 200);

            DateTime today = DateTime.Now;

            float labelX = e.MarginBounds.Right - e.Graphics.MeasureString("-----------------------", labelFont).Width;

            y = e.MarginBounds.Bottom - labelMargin - labelFont.GetHeight(e.Graphics);
            e.Graphics.DrawString($"Valor total: \t{shop_total.Text.Trim()}\nValor Pago:\t${shop_change.Text.Trim()}\n\t\t--------------\nTroco:\t{shop_amount.Text.Trim()}", labelFont, Brushes.Black, labelX, y);

            labelMargin = (int)Math.Min(rSpace, -40);

            string labelText = today.ToString();

            y = e.MarginBounds.Bottom - labelMargin - labelFont.GetHeight(e.Graphics);
            e.Graphics.DrawString(labelText, labelFont, Brushes.Black, e.MarginBounds.Right - e.Graphics.MeasureString("-----------------------", labelFont).Width, y);
        }
    }
}