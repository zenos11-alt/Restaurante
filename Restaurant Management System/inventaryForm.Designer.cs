namespace Restaurant_Management_System
{
    partial class inventaryForm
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
            panel1 = new Panel();
            dataGridView1 = new DataGridView();
            label9 = new Label();
            panel2 = new Panel();
            inventory_clearBtn = new Button();
            inventory_deleteBtn = new Button();
            inventory_updateBtn = new Button();
            inventory_addBtn = new Button();
            inventory_importBtn = new Button();
            panel3 = new Panel();
            pictureBox1 = new PictureBox();
            inventory_status = new ComboBox();
            label4 = new Label();
            inventory_price = new TextBox();
            label5 = new Label();
            inventory_stock = new TextBox();
            label6 = new Label();
            inventory_category = new ComboBox();
            label3 = new Label();
            inventory_productName = new TextBox();
            label2 = new Label();
            inventory_productID = new TextBox();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(label9);
            panel1.Location = new Point(19, 21);
            panel1.Name = "panel1";
            panel1.Size = new Size(947, 342);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(78, 52, 46);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(12, 34);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.Size = new Size(921, 296);
            dataGridView1.TabIndex = 7;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.Black;
            label9.Location = new Point(23, 16);
            label9.Name = "label9";
            label9.Size = new Size(105, 15);
            label9.TabIndex = 4;
            label9.Text = "Todos os Produtos";
            label9.Click += label9_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(inventory_clearBtn);
            panel2.Controls.Add(inventory_deleteBtn);
            panel2.Controls.Add(inventory_updateBtn);
            panel2.Controls.Add(inventory_addBtn);
            panel2.Controls.Add(inventory_importBtn);
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(inventory_status);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(inventory_price);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(inventory_stock);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(inventory_category);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(inventory_productName);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(inventory_productID);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(19, 379);
            panel2.Name = "panel2";
            panel2.Size = new Size(947, 286);
            panel2.TabIndex = 5;
            // 
            // inventory_clearBtn
            // 
            inventory_clearBtn.BackColor = Color.FromArgb(78, 52, 46);
            inventory_clearBtn.FlatAppearance.BorderSize = 0;
            inventory_clearBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(109, 76, 65);
            inventory_clearBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 76, 65);
            inventory_clearBtn.FlatStyle = FlatStyle.Flat;
            inventory_clearBtn.ForeColor = Color.White;
            inventory_clearBtn.Location = new Point(532, 218);
            inventory_clearBtn.Name = "inventory_clearBtn";
            inventory_clearBtn.Size = new Size(108, 33);
            inventory_clearBtn.TabIndex = 22;
            inventory_clearBtn.Text = "LIMPAR";
            inventory_clearBtn.UseVisualStyleBackColor = false;
            inventory_clearBtn.Click += inventory_clearBtn_Click;
            // 
            // inventory_deleteBtn
            // 
            inventory_deleteBtn.BackColor = Color.FromArgb(78, 52, 46);
            inventory_deleteBtn.FlatAppearance.BorderSize = 0;
            inventory_deleteBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(109, 76, 65);
            inventory_deleteBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 76, 65);
            inventory_deleteBtn.FlatStyle = FlatStyle.Flat;
            inventory_deleteBtn.ForeColor = Color.White;
            inventory_deleteBtn.Location = new Point(362, 218);
            inventory_deleteBtn.Name = "inventory_deleteBtn";
            inventory_deleteBtn.Size = new Size(108, 33);
            inventory_deleteBtn.TabIndex = 21;
            inventory_deleteBtn.Text = "DELETAR";
            inventory_deleteBtn.UseVisualStyleBackColor = false;
            inventory_deleteBtn.Click += inventory_deleteBtn_Click;
            // 
            // inventory_updateBtn
            // 
            inventory_updateBtn.BackColor = Color.FromArgb(78, 52, 46);
            inventory_updateBtn.FlatAppearance.BorderSize = 0;
            inventory_updateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(109, 76, 65);
            inventory_updateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 76, 65);
            inventory_updateBtn.FlatStyle = FlatStyle.Flat;
            inventory_updateBtn.ForeColor = Color.White;
            inventory_updateBtn.Location = new Point(193, 218);
            inventory_updateBtn.Name = "inventory_updateBtn";
            inventory_updateBtn.Size = new Size(108, 33);
            inventory_updateBtn.TabIndex = 20;
            inventory_updateBtn.Text = "ATUALIZAR";
            inventory_updateBtn.UseVisualStyleBackColor = false;
            inventory_updateBtn.Click += inventory_updateBtn_Click;
            // 
            // inventory_addBtn
            // 
            inventory_addBtn.BackColor = Color.FromArgb(78, 52, 46);
            inventory_addBtn.FlatAppearance.BorderSize = 0;
            inventory_addBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(109, 76, 65);
            inventory_addBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 76, 65);
            inventory_addBtn.FlatStyle = FlatStyle.Flat;
            inventory_addBtn.ForeColor = Color.White;
            inventory_addBtn.Location = new Point(23, 218);
            inventory_addBtn.Name = "inventory_addBtn";
            inventory_addBtn.Size = new Size(108, 33);
            inventory_addBtn.TabIndex = 19;
            inventory_addBtn.Text = "ADICIONAR";
            inventory_addBtn.UseVisualStyleBackColor = false;
            inventory_addBtn.Click += inventory_addBtn_Click;
            // 
            // inventory_importBtn
            // 
            inventory_importBtn.BackColor = Color.FromArgb(78, 52, 46);
            inventory_importBtn.FlatAppearance.BorderSize = 0;
            inventory_importBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(109, 76, 65);
            inventory_importBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 76, 65);
            inventory_importBtn.FlatStyle = FlatStyle.Flat;
            inventory_importBtn.ForeColor = Color.White;
            inventory_importBtn.Location = new Point(804, 161);
            inventory_importBtn.Name = "inventory_importBtn";
            inventory_importBtn.Size = new Size(108, 33);
            inventory_importBtn.TabIndex = 18;
            inventory_importBtn.Text = "IMPORTAR";
            inventory_importBtn.UseVisualStyleBackColor = false;
            inventory_importBtn.Click += inventory_importBtn_Click;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.Control;
            panel3.Controls.Add(pictureBox1);
            panel3.Location = new Point(804, 36);
            panel3.Name = "panel3";
            panel3.Size = new Size(108, 119);
            panel3.TabIndex = 17;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(108, 119);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // inventory_status
            // 
            inventory_status.Font = new Font("Segoe UI", 11.25F);
            inventory_status.FormattingEnabled = true;
            inventory_status.Items.AddRange(new object[] { "Disponivel", "Indisponivel" });
            inventory_status.Location = new Point(473, 114);
            inventory_status.Name = "inventory_status";
            inventory_status.Size = new Size(167, 28);
            inventory_status.TabIndex = 16;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(428, 121);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 15;
            label4.Text = "Status";
            label4.Click += label4_Click;
            // 
            // inventory_price
            // 
            inventory_price.Font = new Font("Segoe UI", 11.25F);
            inventory_price.Location = new Point(473, 76);
            inventory_price.Name = "inventory_price";
            inventory_price.Size = new Size(167, 27);
            inventory_price.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(410, 88);
            label5.Name = "label5";
            label5.Size = new Size(57, 15);
            label5.TabIndex = 13;
            label5.Text = "Preço ($):";
            // 
            // inventory_stock
            // 
            inventory_stock.Font = new Font("Segoe UI", 11.25F);
            inventory_stock.Location = new Point(473, 36);
            inventory_stock.Name = "inventory_stock";
            inventory_stock.Size = new Size(167, 27);
            inventory_stock.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(412, 48);
            label6.Name = "label6";
            label6.Size = new Size(55, 15);
            label6.TabIndex = 11;
            label6.Text = "Estoque::";
            // 
            // inventory_category
            // 
            inventory_category.Font = new Font("Segoe UI", 11.25F);
            inventory_category.FormattingEnabled = true;
            inventory_category.Location = new Point(134, 114);
            inventory_category.Name = "inventory_category";
            inventory_category.Size = new Size(167, 28);
            inventory_category.TabIndex = 10;
            inventory_category.SelectedIndexChanged += inventory_category_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(69, 127);
            label3.Name = "label3";
            label3.Size = new Size(58, 15);
            label3.TabIndex = 9;
            label3.Text = "Categoria";
            // 
            // inventory_productName
            // 
            inventory_productName.Font = new Font("Segoe UI", 11.25F);
            inventory_productName.Location = new Point(134, 76);
            inventory_productName.Name = "inventory_productName";
            inventory_productName.Size = new Size(167, 27);
            inventory_productName.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 83);
            label2.Name = "label2";
            label2.Size = new Size(106, 15);
            label2.TabIndex = 7;
            label2.Text = "Nome do Produto:";
            // 
            // inventory_productID
            // 
            inventory_productID.Font = new Font("Segoe UI", 11.25F);
            inventory_productID.Location = new Point(134, 36);
            inventory_productID.Name = "inventory_productID";
            inventory_productID.Size = new Size(167, 27);
            inventory_productID.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 48);
            label1.Name = "label1";
            label1.Size = new Size(84, 15);
            label1.TabIndex = 5;
            label1.Text = "ID do Produto:";
            label1.Click += label1_Click;
            // 
            // inventaryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "inventaryForm";
            Size = new Size(987, 704);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label9;
        private Panel panel2;
        private TextBox inventory_productName;
        private Label label2;
        private TextBox inventory_productID;
        private Label label1;
        private ComboBox inventory_category;
        private Label label3;
        private ComboBox inventory_status;
        private Label label4;
        private TextBox inventory_price;
        private Label label5;
        private TextBox inventory_stock;
        private Label label6;
        private Button inventory_importBtn;
        private Panel panel3;
        private PictureBox pictureBox1;
        private Button inventory_updateBtn;
        private Button inventory_addBtn;
        private Button inventory_clearBtn;
        private Button inventory_deleteBtn;
        private DataGridView dataGridView1;
    }
}
