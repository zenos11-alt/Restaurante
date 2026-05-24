namespace Restaurant_Management_System
{
    partial class categoriesForm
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
            categories_deleteBtn = new Button();
            categories_clearBtn = new Button();
            categories_updateBtn = new Button();
            categories_addBtn = new Button();
            categories_status = new ComboBox();
            label2 = new Label();
            categories_category = new TextBox();
            label1 = new Label();
            panel2 = new Panel();
            dataGridView1 = new DataGridView();
            label9 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(categories_deleteBtn);
            panel1.Controls.Add(categories_clearBtn);
            panel1.Controls.Add(categories_updateBtn);
            panel1.Controls.Add(categories_addBtn);
            panel1.Controls.Add(categories_status);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(categories_category);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(21, 21);
            panel1.Name = "panel1";
            panel1.Size = new Size(225, 648);
            panel1.TabIndex = 0;
            // 
            // categories_deleteBtn
            // 
            categories_deleteBtn.BackColor = Color.FromArgb(78, 52, 46);
            categories_deleteBtn.FlatAppearance.BorderSize = 0;
            categories_deleteBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(109, 76, 65);
            categories_deleteBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 76, 65);
            categories_deleteBtn.FlatStyle = FlatStyle.Flat;
            categories_deleteBtn.ForeColor = Color.White;
            categories_deleteBtn.Location = new Point(120, 213);
            categories_deleteBtn.Name = "categories_deleteBtn";
            categories_deleteBtn.Size = new Size(90, 28);
            categories_deleteBtn.TabIndex = 15;
            categories_deleteBtn.Text = "APAGAR";
            categories_deleteBtn.UseVisualStyleBackColor = false;
            categories_deleteBtn.Click += categories_deleteBtn_Click;
            // 
            // categories_clearBtn
            // 
            categories_clearBtn.BackColor = Color.FromArgb(78, 52, 46);
            categories_clearBtn.FlatAppearance.BorderSize = 0;
            categories_clearBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(109, 76, 65);
            categories_clearBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 76, 65);
            categories_clearBtn.FlatStyle = FlatStyle.Flat;
            categories_clearBtn.ForeColor = Color.White;
            categories_clearBtn.Location = new Point(24, 213);
            categories_clearBtn.Name = "categories_clearBtn";
            categories_clearBtn.Size = new Size(90, 28);
            categories_clearBtn.TabIndex = 14;
            categories_clearBtn.Text = "LIMPAR";
            categories_clearBtn.UseVisualStyleBackColor = false;
            categories_clearBtn.Click += categories_clearBtn_Click;
            // 
            // categories_updateBtn
            // 
            categories_updateBtn.BackColor = Color.FromArgb(78, 52, 46);
            categories_updateBtn.FlatAppearance.BorderSize = 0;
            categories_updateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(109, 76, 65);
            categories_updateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 76, 65);
            categories_updateBtn.FlatStyle = FlatStyle.Flat;
            categories_updateBtn.ForeColor = Color.White;
            categories_updateBtn.Location = new Point(120, 164);
            categories_updateBtn.Name = "categories_updateBtn";
            categories_updateBtn.Size = new Size(90, 28);
            categories_updateBtn.TabIndex = 13;
            categories_updateBtn.Text = "ATUALIZAR";
            categories_updateBtn.UseVisualStyleBackColor = false;
            categories_updateBtn.Click += categories_updateBtn_Click;
            // 
            // categories_addBtn
            // 
            categories_addBtn.BackColor = Color.FromArgb(78, 52, 46);
            categories_addBtn.FlatAppearance.BorderSize = 0;
            categories_addBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(109, 76, 65);
            categories_addBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 76, 65);
            categories_addBtn.FlatStyle = FlatStyle.Flat;
            categories_addBtn.ForeColor = Color.White;
            categories_addBtn.Location = new Point(24, 164);
            categories_addBtn.Name = "categories_addBtn";
            categories_addBtn.Size = new Size(90, 28);
            categories_addBtn.TabIndex = 12;
            categories_addBtn.Text = "ADICIONAR";
            categories_addBtn.UseVisualStyleBackColor = false;
            categories_addBtn.Click += button1_Click;
            // 
            // categories_status
            // 
            categories_status.Font = new Font("Segoe UI", 11.25F);
            categories_status.FormattingEnabled = true;
            categories_status.Items.AddRange(new object[] { "Ativo", "Inativo" });
            categories_status.Location = new Point(24, 114);
            categories_status.Name = "categories_status";
            categories_status.Size = new Size(186, 28);
            categories_status.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 96);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 9;
            label2.Text = "Status:";
            // 
            // categories_category
            // 
            categories_category.Font = new Font("Segoe UI", 11.25F);
            categories_category.Location = new Point(24, 52);
            categories_category.Name = "categories_category";
            categories_category.Size = new Size(186, 27);
            categories_category.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 34);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 7;
            label1.Text = "Categoria:";
            label1.Click += label1_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(dataGridView1);
            panel2.Controls.Add(label9);
            panel2.Location = new Point(267, 21);
            panel2.Name = "panel2";
            panel2.Size = new Size(701, 648);
            panel2.TabIndex = 1;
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
            dataGridView1.Location = new Point(22, 34);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.Size = new Size(661, 596);
            dataGridView1.TabIndex = 6;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.Black;
            label9.Location = new Point(22, 16);
            label9.Name = "label9";
            label9.Size = new Size(111, 15);
            label9.TabIndex = 5;
            label9.Text = "Todas as Categorias";
            label9.Click += label9_Click;
            // 
            // categoriesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "categoriesForm";
            Size = new Size(987, 704);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label9;
        private DataGridView dataGridView1;
        private TextBox categories_category;
        private Label label1;
        private Label label2;
        private Button categories_addBtn;
        private ComboBox categories_status;
        private Button categories_deleteBtn;
        private Button categories_clearBtn;
        private Button categories_updateBtn;
    }
}
