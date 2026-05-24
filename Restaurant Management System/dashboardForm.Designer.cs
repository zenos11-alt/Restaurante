namespace Restaurant_Management_System
{
    partial class dashboardForm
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
            panel6 = new Panel();
            label7 = new Label();
            dashboard_totalRevenue = new Label();
            pictureBox4 = new PictureBox();
            panel5 = new Panel();
            label5 = new Label();
            dashboard_todaysRevenue = new Label();
            pictureBox3 = new PictureBox();
            panel4 = new Panel();
            label3 = new Label();
            dashboard_totalProducts = new Label();
            pictureBox2 = new PictureBox();
            panel3 = new Panel();
            label2 = new Label();
            dashboard_totalUsers = new Label();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            label9 = new Label();
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(panel6);
            panel1.Controls.Add(panel5);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel3);
            panel1.Location = new Point(18, 25);
            panel1.Name = "panel1";
            panel1.Size = new Size(944, 176);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(78, 52, 46);
            panel6.Controls.Add(label7);
            panel6.Controls.Add(dashboard_totalRevenue);
            panel6.Controls.Add(pictureBox4);
            panel6.ForeColor = Color.White;
            panel6.Location = new Point(715, 28);
            panel6.Name = "panel6";
            panel6.Size = new Size(216, 117);
            panel6.TabIndex = 4;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(92, 76);
            label7.Name = "label7";
            label7.Size = new Size(89, 15);
            label7.TabIndex = 2;
            label7.Text = "Total de vendas";
            // 
            // dashboard_totalRevenue
            // 
            dashboard_totalRevenue.AutoSize = true;
            dashboard_totalRevenue.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dashboard_totalRevenue.Location = new Point(92, 35);
            dashboard_totalRevenue.Name = "dashboard_totalRevenue";
            dashboard_totalRevenue.Size = new Size(17, 20);
            dashboard_totalRevenue.TabIndex = 1;
            dashboard_totalRevenue.Text = "0";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.money_bag_resized1;
            pictureBox4.Location = new Point(16, 21);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(70, 70);
            pictureBox4.TabIndex = 0;
            pictureBox4.TabStop = false;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(78, 52, 46);
            panel5.Controls.Add(label5);
            panel5.Controls.Add(dashboard_todaysRevenue);
            panel5.Controls.Add(pictureBox3);
            panel5.ForeColor = Color.White;
            panel5.Location = new Point(479, 28);
            panel5.Name = "panel5";
            panel5.Size = new Size(217, 117);
            panel5.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(92, 76);
            label5.Name = "label5";
            label5.Size = new Size(80, 15);
            label5.TabIndex = 2;
            label5.Text = "Vendas do dia";
            // 
            // dashboard_todaysRevenue
            // 
            dashboard_todaysRevenue.AutoSize = true;
            dashboard_todaysRevenue.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dashboard_todaysRevenue.Location = new Point(92, 35);
            dashboard_todaysRevenue.Name = "dashboard_todaysRevenue";
            dashboard_todaysRevenue.Size = new Size(17, 20);
            dashboard_todaysRevenue.TabIndex = 1;
            dashboard_todaysRevenue.Text = "0";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.dollar_resized;
            pictureBox3.Location = new Point(16, 21);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(70, 70);
            pictureBox3.TabIndex = 0;
            pictureBox3.TabStop = false;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(78, 52, 46);
            panel4.Controls.Add(label3);
            panel4.Controls.Add(dashboard_totalProducts);
            panel4.Controls.Add(pictureBox2);
            panel4.ForeColor = Color.White;
            panel4.Location = new Point(243, 28);
            panel4.Name = "panel4";
            panel4.Size = new Size(217, 117);
            panel4.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(92, 76);
            label3.Name = "label3";
            label3.Size = new Size(100, 15);
            label3.TabIndex = 2;
            label3.Text = "Total de produtos";
            // 
            // dashboard_totalProducts
            // 
            dashboard_totalProducts.AutoSize = true;
            dashboard_totalProducts.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dashboard_totalProducts.Location = new Point(92, 35);
            dashboard_totalProducts.Name = "dashboard_totalProducts";
            dashboard_totalProducts.Size = new Size(17, 20);
            dashboard_totalProducts.TabIndex = 1;
            dashboard_totalProducts.Text = "0";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.open_box_resized;
            pictureBox2.Location = new Point(16, 21);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(70, 70);
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(78, 52, 46);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(dashboard_totalUsers);
            panel3.Controls.Add(pictureBox1);
            panel3.ForeColor = Color.White;
            panel3.Location = new Point(14, 28);
            panel3.Name = "panel3";
            panel3.Size = new Size(210, 117);
            panel3.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(92, 76);
            label2.Name = "label2";
            label2.Size = new Size(96, 15);
            label2.TabIndex = 2;
            label2.Text = "Total de usuarios";
            // 
            // dashboard_totalUsers
            // 
            dashboard_totalUsers.AutoSize = true;
            dashboard_totalUsers.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dashboard_totalUsers.Location = new Point(92, 35);
            dashboard_totalUsers.Name = "dashboard_totalUsers";
            dashboard_totalUsers.Size = new Size(17, 20);
            dashboard_totalUsers.TabIndex = 1;
            dashboard_totalUsers.Text = "0";
            dashboard_totalUsers.Click += label1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.group_resized1;
            pictureBox1.Location = new Point(16, 21);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(70, 70);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(dataGridView1);
            panel2.Controls.Add(label9);
            panel2.Location = new Point(18, 218);
            panel2.Name = "panel2";
            panel2.Size = new Size(944, 439);
            panel2.TabIndex = 1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.Black;
            label9.Location = new Point(14, 9);
            label9.Name = "label9";
            label9.Size = new Size(80, 15);
            label9.TabIndex = 3;
            label9.Text = "Vendas do dia";
            label9.Click += label9_Click;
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
            dataGridView1.Location = new Point(30, 40);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.Size = new Size(884, 372);
            dataGridView1.TabIndex = 7;
            // 
            // dashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "dashboardForm";
            Size = new Size(987, 727);
            panel1.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel5;
        private Label label5;
        private Label dashboard_todaysRevenue;
        private PictureBox pictureBox3;
        private Panel panel4;
        private Label label3;
        private Label dashboard_totalProducts;
        private PictureBox pictureBox2;
        private Label label2;
        private Label dashboard_totalUsers;
        private PictureBox pictureBox1;
        private Panel panel6;
        private Label label7;
        private Label dashboard_totalRevenue;
        private PictureBox pictureBox4;
        private Label label9;
        private DataGridView dataGridView1;
    }
}
