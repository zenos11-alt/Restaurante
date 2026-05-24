namespace Restaurant_Management_System
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            panel1 = new Panel();
            logout_btn = new Button();
            close = new Button();
            customers_btn = new Button();
            categories_btn = new Button();
            inventary_btn = new Button();
            shop_btn = new Button();
            dashboard_btn = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            panel3 = new Panel();
            label2 = new Label();
            dashboardForm1 = new dashboardForm();
            shopForm1 = new shopForm();
            customersForm1 = new customersForm();
            categoriesForm1 = new categoriesForm();
            inventaryForm1 = new inventaryForm();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(109, 76, 65);
            panel1.Controls.Add(logout_btn);
            panel1.Controls.Add(customers_btn);
            panel1.Controls.Add(categories_btn);
            panel1.Controls.Add(inventary_btn);
            panel1.Controls.Add(shop_btn);
            panel1.Controls.Add(dashboard_btn);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(0, 33);
            panel1.Name = "panel1";
            panel1.Size = new Size(270, 694);
            panel1.TabIndex = 2;
            // 
            // logout_btn
            // 
            logout_btn.BackColor = Color.FromArgb(78, 52, 46);
            logout_btn.FlatAppearance.BorderSize = 0;
            logout_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(169, 130, 98);
            logout_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(169, 130, 98);
            logout_btn.FlatStyle = FlatStyle.Flat;
            logout_btn.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            logout_btn.ForeColor = Color.White;
            logout_btn.Location = new Point(18, 628);
            logout_btn.Name = "logout_btn";
            logout_btn.Size = new Size(244, 29);
            logout_btn.TabIndex = 7;
            logout_btn.Text = "Sair";
            logout_btn.UseVisualStyleBackColor = false;
            logout_btn.Click += button6_Click;
            // 
            // close
            // 
            close.BackColor = Color.Firebrick;
            close.FlatAppearance.BorderSize = 0;
            close.FlatStyle = FlatStyle.Flat;
            close.ForeColor = Color.White;
            close.ImeMode = ImeMode.NoControl;
            close.Location = new Point(1196, 7);
            close.Name = "close";
            close.Size = new Size(47, 19);
            close.TabIndex = 1;
            close.Text = "X";
            close.UseVisualStyleBackColor = false;
            close.Click += close_Click;
            // 
            // customers_btn
            // 
            customers_btn.BackColor = Color.FromArgb(78, 52, 46);
            customers_btn.FlatAppearance.BorderSize = 0;
            customers_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(169, 130, 98);
            customers_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(169, 130, 98);
            customers_btn.FlatStyle = FlatStyle.Flat;
            customers_btn.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            customers_btn.ForeColor = Color.White;
            customers_btn.Location = new Point(13, 428);
            customers_btn.Name = "customers_btn";
            customers_btn.Size = new Size(244, 29);
            customers_btn.TabIndex = 6;
            customers_btn.Text = "Customizacao";
            customers_btn.UseVisualStyleBackColor = false;
            customers_btn.Click += customers_btn_Click;
            // 
            // categories_btn
            // 
            categories_btn.BackColor = Color.FromArgb(78, 52, 46);
            categories_btn.FlatAppearance.BorderSize = 0;
            categories_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(169, 130, 98);
            categories_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(169, 130, 98);
            categories_btn.FlatStyle = FlatStyle.Flat;
            categories_btn.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            categories_btn.ForeColor = Color.White;
            categories_btn.Location = new Point(12, 377);
            categories_btn.Name = "categories_btn";
            categories_btn.Size = new Size(244, 29);
            categories_btn.TabIndex = 5;
            categories_btn.Text = "Categorias";
            categories_btn.UseVisualStyleBackColor = false;
            categories_btn.Click += categories_btn_Click;
            // 
            // inventary_btn
            // 
            inventary_btn.BackColor = Color.FromArgb(78, 52, 46);
            inventary_btn.FlatAppearance.BorderSize = 0;
            inventary_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(169, 130, 98);
            inventary_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(169, 130, 98);
            inventary_btn.FlatStyle = FlatStyle.Flat;
            inventary_btn.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            inventary_btn.ForeColor = Color.White;
            inventary_btn.Location = new Point(12, 330);
            inventary_btn.Name = "inventary_btn";
            inventary_btn.Size = new Size(244, 29);
            inventary_btn.TabIndex = 4;
            inventary_btn.Text = "Inventario";
            inventary_btn.UseVisualStyleBackColor = false;
            inventary_btn.Click += button3_Click;
            // 
            // shop_btn
            // 
            shop_btn.BackColor = Color.FromArgb(78, 52, 46);
            shop_btn.FlatAppearance.BorderSize = 0;
            shop_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(169, 130, 98);
            shop_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(169, 130, 98);
            shop_btn.FlatStyle = FlatStyle.Flat;
            shop_btn.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            shop_btn.ForeColor = Color.White;
            shop_btn.Location = new Point(13, 281);
            shop_btn.Name = "shop_btn";
            shop_btn.Size = new Size(244, 29);
            shop_btn.TabIndex = 3;
            shop_btn.Text = "Loja";
            shop_btn.UseVisualStyleBackColor = false;
            shop_btn.Click += shop_btn_Click;
            // 
            // dashboard_btn
            // 
            dashboard_btn.BackColor = Color.FromArgb(78, 52, 46);
            dashboard_btn.FlatAppearance.BorderSize = 0;
            dashboard_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(169, 130, 98);
            dashboard_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(169, 130, 98);
            dashboard_btn.FlatStyle = FlatStyle.Flat;
            dashboard_btn.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dashboard_btn.ForeColor = Color.White;
            dashboard_btn.Location = new Point(12, 231);
            dashboard_btn.Name = "dashboard_btn";
            dashboard_btn.Size = new Size(244, 29);
            dashboard_btn.TabIndex = 2;
            dashboard_btn.Text = "Dashboard";
            dashboard_btn.UseVisualStyleBackColor = false;
            dashboard_btn.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(67, 165);
            label1.Name = "label1";
            label1.Size = new Size(137, 20);
            label1.TabIndex = 1;
            label1.Text = "Bem-vindo, Admin!";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(84, 50);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 100);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(dashboardForm1);
            panel2.Controls.Add(shopForm1);
            panel2.Controls.Add(customersForm1);
            panel2.Controls.Add(categoriesForm1);
            panel2.Controls.Add(inventaryForm1);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1255, 727);
            panel2.TabIndex = 8;
            panel2.Paint += panel2_Paint;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(label2);
            panel3.Controls.Add(close);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(1255, 35);
            panel3.TabIndex = 10;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 7);
            label2.Name = "label2";
            label2.Size = new Size(229, 15);
            label2.TabIndex = 3;
            label2.Text = "Sistema de Gerenciamento de Restaurante";
            label2.Click += label2_Click;
            // 
            // dashboardForm1
            // 
            dashboardForm1.Location = new Point(265, 33);
            dashboardForm1.Name = "dashboardForm1";
            dashboardForm1.Size = new Size(990, 724);
            dashboardForm1.TabIndex = 4;
            // 
            // shopForm1
            // 
            shopForm1.Location = new Point(268, 0);
            shopForm1.Name = "shopForm1";
            shopForm1.Size = new Size(993, 727);
            shopForm1.TabIndex = 5;
            shopForm1.Load += shopForm1_Load;
            // 
            // customersForm1
            // 
            customersForm1.Location = new Point(268, 33);
            customersForm1.Name = "customersForm1";
            customersForm1.Size = new Size(987, 704);
            customersForm1.TabIndex = 9;
            // 
            // categoriesForm1
            // 
            categoriesForm1.Location = new Point(268, 25);
            categoriesForm1.Name = "categoriesForm1";
            categoriesForm1.Size = new Size(987, 686);
            categoriesForm1.TabIndex = 7;
            // 
            // inventaryForm1
            // 
            inventaryForm1.Location = new Point(268, 25);
            inventaryForm1.Name = "inventaryForm1";
            inventaryForm1.Size = new Size(987, 704);
            inventaryForm1.TabIndex = 6;
            inventaryForm1.Load += inventaryForm1_Load;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1255, 712);
            Controls.Add(panel1);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form2";
            Load += Form2_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label1;
        private Button dashboard_btn;
        private Button categories_btn;
        private Button inventary_btn;
        private Button shop_btn;
        private Button logout_btn;
        private Button customers_btn;
        private Panel panel2;
        private dashboardForm dashboardForm1;
        private shopForm shopForm1;
        private inventaryForm inventaryForm1;
        private categoriesForm categoriesForm1;
        private customersForm customersForm1;
        private Button close;
        private Label label2;
        private Panel panel3;
    }
}