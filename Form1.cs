using Group1__INF164;
using System.Xml.Linq;

namespace Group1__INF164
{
    public partial class Form1 : Form
    {
        private const string FilePath = "users.txt";
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            PerformLogin();

        }
        private void PerformLogin()
        {
            try
            {
                string username = txtusername.Text.Trim();
                string password = txtpassword.Text.Trim();

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Please enter both Username and Password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Typed method verification
                string? loggedInUserIcon = ValidateCredentials(username, password);

                if (loggedInUserIcon != null)
                {
                    MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Redirect to Home Form (Passing details to Home Form)
                    // Note: Ensure your Home form constructor accepts username and icon path parameters
                    HomeForm homeForm = new HomeForm(username, loggedInUserIcon);
                    homeForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred during login: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private string? ValidateCredentials(string username, string password)
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    return null;
                }

                using (StreamReader reader = new StreamReader(FilePath))
                {
                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length >= 5)
                        {
                            string fileUsername = parts[0]; // Name
                            string filePassword = parts[1]; // Password
                            string fileEmail = parts[3];    // Email
                            string iconPath = parts[4];     // Icon Path

                            // Checks match against either Name OR Email
                            if ((fileUsername.Equals(username, StringComparison.OrdinalIgnoreCase) ||
                                 fileEmail.Equals(username, StringComparison.OrdinalIgnoreCase)) &&
                                filePassword == password)
                            {
                                return iconPath;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error reading credential file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return null;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            Register registerForm = new Register();
            registerForm.Show();
            this.Hide();
        }
    }
}
