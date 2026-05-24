namespace Restaurant_Management_System
{
    partial class cardProduct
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
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            productname = new Label();
            price = new Label();
            label3 = new Label();
            stock = new Label();
            quantity = new TextBox();
            add_btn = new Button();
            label5 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(171, 139);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(181, 139);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // productname
            // 
            productname.AutoSize = true;
            productname.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            productname.Location = new Point(0, 142);
            productname.Name = "productname";
            productname.Size = new Size(103, 15);
            productname.TabIndex = 1;
            productname.Text = "Nome do Produto";
            // 
            // price
            // 
            price.AutoSize = true;
            price.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            price.Location = new Point(0, 157);
            price.Name = "price";
            price.Size = new Size(34, 13);
            price.TabIndex = 2;
            price.Text = "$0.00";
            price.Click += price_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(0, 170);
            label3.Name = "label3";
            label3.Size = new Size(52, 13);
            label3.TabIndex = 3;
            label3.Text = "Estoque:";
            // 
            // stock
            // 
            stock.AutoSize = true;
            stock.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            stock.Location = new Point(51, 170);
            stock.Name = "stock";
            stock.Size = new Size(13, 13);
            stock.TabIndex = 4;
            stock.Text = "0";
            // 
            // quantity
            // 
            quantity.Location = new Point(34, 193);
            quantity.Name = "quantity";
            quantity.Size = new Size(66, 23);
            quantity.TabIndex = 5;
            quantity.TextChanged += quantity_TextChanged;
            // 
            // add_btn
            // 
            add_btn.BackColor = Color.FromArgb(78, 52, 46);
            add_btn.FlatAppearance.BorderSize = 0;
            add_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(109, 76, 65);
            add_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 76, 65);
            add_btn.FlatStyle = FlatStyle.Flat;
            add_btn.ForeColor = Color.White;
            add_btn.Location = new Point(106, 192);
            add_btn.Name = "add_btn";
            add_btn.Size = new Size(62, 23);
            add_btn.TabIndex = 6;
            add_btn.Text = "ADD";
            add_btn.UseVisualStyleBackColor = false;
            add_btn.Click += add_btn_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(1, 197);
            label5.Name = "label5";
            label5.Size = new Size(31, 13);
            label5.TabIndex = 7;
            label5.Text = "QTD:";
            label5.Click += label5_Click;
            // 
            // cardProduct
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(label5);
            Controls.Add(add_btn);
            Controls.Add(quantity);
            Controls.Add(stock);
            Controls.Add(label3);
            Controls.Add(price);
            Controls.Add(productname);
            Controls.Add(panel1);
            Name = "cardProduct";
            Size = new Size(171, 228);
            Load += cardProduct_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Label productname;
        private Label price;
        private Label label3;
        private Label stock;
        private TextBox quantity;
        private Button add_btn;
        private Label label5;
    }
}
