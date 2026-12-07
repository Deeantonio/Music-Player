namespace Group1__INF164
{
    partial class Register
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Register));
            lbladdicon = new Label();
            pbxicon = new PictureBox();
            btnRegister = new Button();
            txtPassword = new TextBox();
            txtConfirmPassword = new TextBox();
            txtSurname = new TextBox();
            txtEmail = new TextBox();
            txtName = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pbxicon).BeginInit();
            SuspendLayout();
            // 
            // lbladdicon
            // 
            lbladdicon.AutoSize = true;
            lbladdicon.BackColor = Color.Transparent;
            lbladdicon.Font = new Font("Segoe UI Semibold", 14F);
            lbladdicon.ForeColor = Color.White;
            lbladdicon.Location = new Point(208, 41);
            lbladdicon.Name = "lbladdicon";
            lbladdicon.Size = new Size(89, 25);
            lbladdicon.TabIndex = 0;
            lbladdicon.Text = "Add Icon";
            // 
            // pbxicon
            // 
            pbxicon.Image = Properties.Resources.images;
            pbxicon.Location = new Point(187, 68);
            pbxicon.Margin = new Padding(3, 2, 3, 2);
            pbxicon.Name = "pbxicon";
            pbxicon.Size = new Size(138, 192);
            pbxicon.SizeMode = PictureBoxSizeMode.CenterImage;
            pbxicon.TabIndex = 6;
            pbxicon.TabStop = false;
            pbxicon.Click += pbxpicture_Click;
            // 
            // btnRegister
            // 
            btnRegister.Font = new Font("Segoe UI Semibold", 10F);
            btnRegister.Location = new Point(120, 418);
            btnRegister.Margin = new Padding(3, 2, 3, 2);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(279, 34);
            btnRegister.TabIndex = 5;
            btnRegister.Text = "Register Now";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(120, 330);
            txtPassword.Margin = new Padding(3, 2, 3, 2);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(280, 23);
            txtPassword.TabIndex = 4;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(120, 363);
            txtConfirmPassword.Margin = new Padding(3, 2, 3, 2);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '*';
            txtConfirmPassword.PlaceholderText = "Confirm Password";
            txtConfirmPassword.Size = new Size(280, 23);
            txtConfirmPassword.TabIndex = 5;
            // 
            // txtSurname
            // 
            txtSurname.Location = new Point(262, 264);
            txtSurname.Margin = new Padding(3, 2, 3, 2);
            txtSurname.Name = "txtSurname";
            txtSurname.PlaceholderText = "Surname";
            txtSurname.Size = new Size(137, 23);
            txtSurname.TabIndex = 2;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(120, 298);
            txtEmail.Margin = new Padding(3, 2, 3, 2);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email Address";
            txtEmail.Size = new Size(280, 23);
            txtEmail.TabIndex = 3;
            // 
            // txtName
            // 
            txtName.BackColor = Color.White;
            txtName.Location = new Point(120, 264);
            txtName.Margin = new Padding(3, 2, 3, 2);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "Name";
            txtName.Size = new Size(137, 23);
            txtName.TabIndex = 1;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(509, 515);
            Controls.Add(btnRegister);
            Controls.Add(pbxicon);
            Controls.Add(txtConfirmPassword);
            Controls.Add(txtPassword);
            Controls.Add(lbladdicon);
            Controls.Add(txtEmail);
            Controls.Add(txtSurname);
            Controls.Add(txtName);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 2, 3, 2);
            Name = "Register";
            Load += Register_Load;
            Shown += Register_Shown;
            ((System.ComponentModel.ISupportInitialize)pbxicon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnRegister;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private TextBox txtSurname;
        private TextBox txtEmail;
        private TextBox txtName;
        private Label lbladdicon;
        private PictureBox pbxicon;
    }
}