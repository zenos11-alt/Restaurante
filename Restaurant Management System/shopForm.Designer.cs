namespace Restaurant_Management_System
{
    partial class shopForm
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(shopForm));
            panel1 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel2 = new Panel();
            dataGridView1 = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            prodName = new DataGridViewTextBoxColumn();
            QTY = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            shop_receiptBtn = new Button();
            shop_placeOrderBtn = new Button();
            shop_change = new TextBox();
            label5 = new Label();
            shop_amount = new Label();
            label4 = new Label();
            shop_total = new Label();
            label1 = new Label();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printPreviewDialog1 = new PrintPreviewDialog();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(flowLayoutPanel1);
            panel1.Location = new Point(19, 31);
            panel1.Name = "panel1";
            panel1.Size = new Size(613, 659);
            panel1.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = SystemColors.Control;
            flowLayoutPanel1.Location = new Point(19, 16);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(575, 615);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(dataGridView1);
            panel2.Controls.Add(shop_receiptBtn);
            panel2.Controls.Add(shop_placeOrderBtn);
            panel2.Controls.Add(shop_change);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(shop_amount);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(shop_total);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(649, 31);
            panel2.Name = "panel2";
            panel2.Size = new Size(318, 659);
            panel2.TabIndex = 1;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(78, 52, 46);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { id, prodName, QTY, Price });
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(10, 16);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.Size = new Size(295, 344);
            dataGridView1.TabIndex = 9;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // id
            // 
            id.HeaderText = "id";
            id.Name = "id";
            id.ReadOnly = true;
            id.Width = 80;
            // 
            // prodName
            // 
            prodName.HeaderText = "NomeProd";
            prodName.Name = "prodName";
            prodName.ReadOnly = true;
            prodName.Width = 80;
            // 
            // QTY
            // 
            QTY.HeaderText = "QTY";
            QTY.Name = "QTY";
            QTY.ReadOnly = true;
            QTY.Width = 80;
            // 
            // Price
            // 
            Price.HeaderText = "Preço";
            Price.Name = "Price";
            Price.ReadOnly = true;
            Price.Width = 80;
            // 
            // shop_receiptBtn
            // 
            shop_receiptBtn.BackColor = Color.FromArgb(78, 52, 46);
            shop_receiptBtn.FlatAppearance.BorderSize = 0;
            shop_receiptBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(109, 76, 65);
            shop_receiptBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 76, 65);
            shop_receiptBtn.FlatStyle = FlatStyle.Flat;
            shop_receiptBtn.ForeColor = Color.White;
            shop_receiptBtn.Location = new Point(17, 589);
            shop_receiptBtn.Name = "shop_receiptBtn";
            shop_receiptBtn.Size = new Size(288, 42);
            shop_receiptBtn.TabIndex = 8;
            shop_receiptBtn.Text = "Recibo";
            shop_receiptBtn.UseVisualStyleBackColor = false;
            shop_receiptBtn.Click += shop_receiptBtn_Click;
            // 
            // shop_placeOrderBtn
            // 
            shop_placeOrderBtn.BackColor = Color.FromArgb(78, 52, 46);
            shop_placeOrderBtn.FlatAppearance.BorderSize = 0;
            shop_placeOrderBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(109, 76, 65);
            shop_placeOrderBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 76, 65);
            shop_placeOrderBtn.FlatStyle = FlatStyle.Flat;
            shop_placeOrderBtn.ForeColor = Color.White;
            shop_placeOrderBtn.Location = new Point(17, 520);
            shop_placeOrderBtn.Name = "shop_placeOrderBtn";
            shop_placeOrderBtn.Size = new Size(288, 42);
            shop_placeOrderBtn.TabIndex = 7;
            shop_placeOrderBtn.Text = "Fazer Pedido";
            shop_placeOrderBtn.UseVisualStyleBackColor = false;
            shop_placeOrderBtn.Click += shop_placeOrderBtn_Click;
            // 
            // shop_change
            // 
            shop_change.Location = new Point(196, 413);
            shop_change.Name = "shop_change";
            shop_change.Size = new Size(109, 23);
            shop_change.TabIndex = 6;
            shop_change.TextChanged += shop_change_TextChanged;
            shop_change.Enter += shop_change_Enter;
            shop_change.KeyDown += shop_change_KeyDown;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(135, 414);
            label5.Name = "label5";
            label5.Size = new Size(55, 17);
            label5.TabIndex = 5;
            label5.Text = "Change:";
            // 
            // shop_amount
            // 
            shop_amount.AutoSize = true;
            shop_amount.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            shop_amount.Location = new Point(196, 445);
            shop_amount.Name = "shop_amount";
            shop_amount.Size = new Size(32, 17);
            shop_amount.TabIndex = 4;
            shop_amount.Text = "0.00";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(136, 445);
            label4.Name = "label4";
            label4.Size = new Size(56, 17);
            label4.TabIndex = 3;
            label4.Text = "Amount:";
            // 
            // shop_total
            // 
            shop_total.AutoSize = true;
            shop_total.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            shop_total.Location = new Point(196, 385);
            shop_total.Name = "shop_total";
            shop_total.Size = new Size(32, 17);
            shop_total.TabIndex = 2;
            shop_total.Text = "0.00";
            shop_total.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(135, 385);
            label1.Name = "label1";
            label1.Size = new Size(58, 17);
            label1.TabIndex = 1;
            label1.Text = "Total: ($)";
            label1.Click += label1_Click;
            // 
            // printDocument1
            // 
            printDocument1.BeginPrint += printDocument1_BeginPrint;
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            // 
            // shopForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "shopForm";
            Size = new Size(987, 704);
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel2;
        private Label label1;
        private Label shop_total;
        private TextBox shop_change;
        private Label label5;
        private Label shop_amount;
        private Label label4;
        private Button shop_placeOrderBtn;
        private Button shop_receiptBtn;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn prodName;
        private DataGridViewTextBoxColumn QTY;
        private DataGridViewTextBoxColumn Price;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintPreviewDialog printPreviewDialog1;
    }
}
