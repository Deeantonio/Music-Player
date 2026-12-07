using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace Group1__INF164
{
    [Serializable]
    public partial class Register : Form
    {

        private string selectedImagePath = "";
        private const string FilePath = "users.txt";

        public Register()
        {
            InitializeComponent();
        }

        //Declare myUser object at form level 
        UserManager myUser = new UserManager();

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterUser();

           //Call the RegisteredUser method  and pass the user input 
           //Send the 4 string values from the user interface into the my user object so it can store the user,s details
            myUser.RegisteredUser(txtName.Text, txtPassword.Text, txtEmail.Text, txtSurname.Text);
        }

        private void pbxpicture_Click(object sender, EventArgs e)
        {
            SelectUserIcon();
        }

        private void SelectUserIcon()
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png)|*.jpg; *.jpeg; *.png";
                openFileDialog.Title = "Select Profile Picture";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = openFileDialog.FileName;
                    pbxicon.ImageLocation = selectedImagePath;
                    pbxicon.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool DoesUserExist(string email)
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    return false;
                }

                using (StreamReader reader = new StreamReader(FilePath))
                {
                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length >= 5 && parts[3].Equals(email, StringComparison.OrdinalIgnoreCase))
                        {
                            return true; // User exists
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error reading user file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }
        private void RegisterUser()
        {
            try
            {
                string name = txtName.Text.Trim();
                string surname = txtSurname.Text.Trim();
                string email = txtEmail.Text.Trim();
                string password = txtPassword.Text.Trim();
                string confirmPassword = txtConfirmPassword.Text.Trim();


                //Icon Validation
                if (string.IsNullOrEmpty(selectedImagePath))
                {
                    MessageBox.Show("Please upload a profile icon before registering.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // checks if the fields are empty ot not
                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(surname) ||
                    string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Disallow ' | ' in the new password since we use it as our delimiter for the file path
                if (password.Contains('|'))
                {
                    MessageBox.Show("Passwords cannot contain the '|' character.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //check if passwords match
                if (password != confirmPassword)
                {
                    MessageBox.Show("Passwords do not match.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // check if the user already exists based on email
                if (DoesUserExist(email))
                {
                    MessageBox.Show("A user with this email already exists.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // saving data as parts splitted by '|'
                using (StreamWriter writer = new StreamWriter(FilePath, true))
                {
                    writer.WriteLine($"{name}|{password}|{surname}|{email}|{selectedImagePath}");
                }

                MessageBox.Show("Registration successful! Redirecting to login...", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Redirect back to Login
                Form1 loginForm = new Form1();
                loginForm.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving user profile: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Register_Load(object sender, EventArgs e)
        {
         
        }

        private void Register_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }
        //Convert a user dataset into formatted Json string 
        public void SaveUsersToJson()
        {
            //Configure the Json serializer to format the output with indentations and line breaks
            var options = new JsonSerializerOptions { WriteIndented = true };
            //Serialize the registered user data from the myUser object into Json-formatted string 
            string jsonString = JsonSerializer.Serialize(myUser.RegisteredUser, options);
            //Prints the resulting Json string to the Debug Console
            Console.WriteLine(jsonString);
        }

    }
}
