namespace Group1__INF164
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblusername = new Label();
            lblpassword = new Label();
            txtusername = new TextBox();
            txtpassword = new TextBox();
            btnLogin = new Button();
            btnRegister = new Button();
            label1 = new Label();
            lblnewuser = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // lblusername
            // 
            lblusername.AutoSize = true;
            lblusername.BackColor = Color.Transparent;
            lblusername.Font = new Font("Segoe UI Semibold", 12F);
            lblusername.ForeColor = Color.White;
            lblusername.Location = new Point(116, 194);
            lblusername.Name = "lblusername";
            lblusername.Size = new Size(137, 21);
            lblusername.TabIndex = 1;
            lblusername.Text = "Username(name):";
            // 
            // lblpassword
            // 
            lblpassword.AutoSize = true;
            lblpassword.BackColor = Color.Transparent;
            lblpassword.Font = new Font("Segoe UI Semibold", 12F);
            lblpassword.ForeColor = Color.White;
            lblpassword.Location = new Point(116, 245);
            lblpassword.Name = "lblpassword";
            lblpassword.Size = new Size(83, 21);
            lblpassword.TabIndex = 2;
            lblpassword.Text = "Password:";
            // 
            // txtusername
            // 
            txtusername.Location = new Point(302, 194);
            txtusername.Margin = new Padding(3, 2, 3, 2);
            txtusername.Name = "txtusername";
            txtusername.Size = new Size(130, 23);
            txtusername.TabIndex = 3;
            // 
            // txtpassword
            // 
            txtpassword.Location = new Point(302, 245);
            txtpassword.Margin = new Padding(3, 2, 3, 2);
            txtpassword.Name = "txtpassword";
            txtpassword.PasswordChar = '*';
            txtpassword.Size = new Size(130, 23);
            txtpassword.TabIndex = 4;
            // 
            // btnLogin
            // 
            btnLogin.Font = new Font("Segoe UI Semibold", 10F);
            btnLogin.Location = new Point(213, 302);
            btnLogin.Margin = new Padding(3, 2, 3, 2);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(82, 26);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnRegister
            // 
            btnRegister.Font = new Font("Segoe UI Semibold", 10F);
            btnRegister.Location = new Point(213, 418);
            btnRegister.Margin = new Padding(3, 2, 3, 2);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(82, 26);
            btnRegister.TabIndex = 6;
            btnRegister.Text = "Create Account";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Semibold", 25F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(116, 64);
            label1.Name = "label1";
            label1.Size = new Size(273, 46);
            label1.TabIndex = 8;
            label1.Text = "Project Playback";
            // 
            // lblnewuser
            // 
            lblnewuser.AutoSize = true;
            lblnewuser.BackColor = Color.Transparent;
            lblnewuser.Font = new Font("Segoe UI Semibold", 12F);
            lblnewuser.ForeColor = Color.White;
            lblnewuser.Location = new Point(134, 361);
            lblnewuser.Name = "lblnewuser";
            lblnewuser.Size = new Size(230, 21);
            lblnewuser.TabIndex = 6;
            lblnewuser.Text = "New User? Create an Account!";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 14F);
            label2.ForeColor = Color.White;
            label2.Location = new Point(191, 146);
            label2.Name = "label2";
            label2.Size = new Size(119, 25);
            label2.TabIndex = 9;
            label2.Text = "Please log in";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(509, 515);
            Controls.Add(label2);
            Controls.Add(btnRegister);
            Controls.Add(lblnewuser);
            Controls.Add(label1);
            Controls.Add(txtpassword);
            Controls.Add(btnLogin);
            Controls.Add(lblpassword);
            Controls.Add(txtusername);
            Controls.Add(lblusername);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblusername;
        private Label lblpassword;
        private TextBox txtusername;
        private TextBox txtpassword;
        private Button btnLogin;
        private Button btnRegister;
        private Label label1;
        private Label lblnewuser;
        private Label label2;
    }
}
