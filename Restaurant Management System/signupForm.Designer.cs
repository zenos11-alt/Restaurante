namespace Restaurant_Management_System
{
    partial class signupForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(signupForm));
            panel1 = new Panel();
            close = new Button();
            label4 = new Label();
            signup_btn = new Button();
            signup_showPassword = new CheckBox();
            signup_password = new TextBox();
            label3 = new Label();
            signup_username = new TextBox();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            signup_confirmPassword = new TextBox();
            label5 = new Label();
            folderBrowserDialog1 = new FolderBrowserDialog();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(close);
            panel1.Dock = DockStyle.Top;
            panel1.ForeColor = Color.White;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(343, 35);
            panel1.TabIndex = 10;
            // 
            // close
            // 
            close.BackColor = Color.Firebrick;
            close.FlatAppearance.BorderSize = 0;
            close.FlatStyle = FlatStyle.Flat;
            close.ImeMode = ImeMode.NoControl;
            close.Location = new Point(265, 3);
            close.Name = "close";
            close.Size = new Size(75, 23);
            close.TabIndex = 0;
            close.Text = "x";
            close.UseVisualStyleBackColor = false;
            close.Click += close_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ImeMode = ImeMode.NoControl;
            label4.Location = new Point(74, 560);
            label4.Name = "label4";
            label4.Size = new Size(192, 15);
            label4.TabIndex = 19;
            label4.Text = "Já tem uma conta? Faça login aqui.";
            label4.Click += label4_Click;
            // 
            // signup_btn
            // 
            signup_btn.BackColor = Color.FromArgb(78, 56, 48);
            signup_btn.FlatAppearance.BorderSize = 0;
            signup_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(109, 76, 65);
            signup_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 76, 65);
            signup_btn.FlatStyle = FlatStyle.Flat;
            signup_btn.ForeColor = Color.White;
            signup_btn.ImeMode = ImeMode.NoControl;
            signup_btn.Location = new Point(28, 503);
            signup_btn.Name = "signup_btn";
            signup_btn.Size = new Size(292, 34);
            signup_btn.TabIndex = 18;
            signup_btn.Text = "Registre-se";
            signup_btn.UseVisualStyleBackColor = false;
            signup_btn.Click += signup_btn_Click;
            // 
            // signup_showPassword
            // 
            signup_showPassword.AutoSize = true;
            signup_showPassword.ImeMode = ImeMode.NoControl;
            signup_showPassword.Location = new Point(28, 445);
            signup_showPassword.Name = "signup_showPassword";
            signup_showPassword.Size = new Size(101, 19);
            signup_showPassword.TabIndex = 17;
            signup_showPassword.Text = "Mostrar senha";
            signup_showPassword.UseVisualStyleBackColor = true;
            signup_showPassword.CheckedChanged += signup_showPassword_CheckedChanged;
            // 
            // signup_password
            // 
            signup_password.Font = new Font("Segoe UI", 15.75F);
            signup_password.Location = new Point(28, 327);
            signup_password.Name = "signup_password";
            signup_password.Size = new Size(292, 35);
            signup_password.TabIndex = 16;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ImeMode = ImeMode.NoControl;
            label3.Location = new Point(28, 309);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 15;
            label3.Text = "Senha";
            // 
            // signup_username
            // 
            signup_username.Font = new Font("Segoe UI", 15.75F);
            signup_username.Location = new Point(28, 258);
            signup_username.Name = "signup_username";
            signup_username.Size = new Size(292, 35);
            signup_username.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ImeMode = ImeMode.NoControl;
            label2.Location = new Point(28, 240);
            label2.Name = "label2";
            label2.Size = new Size(99, 15);
            label2.TabIndex = 13;
            label2.Text = "Nome de Usuario";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F);
            label1.ImeMode = ImeMode.NoControl;
            label1.Location = new Point(108, 183);
            label1.Name = "label1";
            label1.Size = new Size(127, 20);
            label1.TabIndex = 12;
            label1.Text = "Olá novo Usuario!";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.ImeMode = ImeMode.NoControl;
            pictureBox1.Location = new Point(120, 80);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 100);
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // signup_confirmPassword
            // 
            signup_confirmPassword.Font = new Font("Segoe UI", 15.75F);
            signup_confirmPassword.Location = new Point(28, 404);
            signup_confirmPassword.Name = "signup_confirmPassword";
            signup_confirmPassword.Size = new Size(292, 35);
            signup_confirmPassword.TabIndex = 20;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ImeMode = ImeMode.NoControl;
            label5.Location = new Point(28, 386);
            label5.Name = "label5";
            label5.Size = new Size(95, 15);
            label5.TabIndex = 21;
            label5.Text = "Confirmar senha";
            // 
            // signupForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(343, 621);
            Controls.Add(label5);
            Controls.Add(signup_confirmPassword);
            Controls.Add(panel1);
            Controls.Add(label4);
            Controls.Add(signup_btn);
            Controls.Add(signup_showPassword);
            Controls.Add(signup_password);
            Controls.Add(label3);
            Controls.Add(signup_username);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "signupForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "signupForm";
            Load += signupForm_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button close;
        private Label label4;
        private Button signup_btn;
        private CheckBox signup_showPassword;
        private TextBox signup_password;
        private Label label3;
        private TextBox signup_username;
        private Label label2;
        private Label label1;
        private PictureBox pictureBox1;
        private TextBox signup_confirmPassword;
        private Label label5;
        private FolderBrowserDialog folderBrowserDialog1;
    }
}