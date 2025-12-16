using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vehicle_Registration_System
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnShowCreatePanel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            panelCreate.Visible = true;
            panelLogin.Visible = false;
        }

        private void createAccountBack_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            panelCreate.Visible = false;
            panelLogin.Visible = true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            using (var db = new VehicleRegistrationDBEntities1())  
            {
                var user = db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

                if (user != null)
                {
                   
                    this.Hide();
                    dashboard dashboard = new dashboard(user.Username);
                    dashboard.Show();
                   
                }
                else
                {
                    MessageBox.Show("Invalid username or password.",
                                "Invalid Username or Password",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                }
            }
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            string username = txtNewUser.Text.Trim();
            string password = txtNewPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter a username and password.",
                                "Enter details",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            using (var db = new VehicleRegistrationDBEntities1())
            {
                // check if username already exist
                if (db.Users.Any(u => u.Username == username || u.Password == password))
                {
                    MessageBox.Show("Username or password already exists. Choose another one.",
                                "Please choose another one",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                    return;
                }
             
                //create new user
                Users newUser = new Users
                {
                    Username = username,
                    Password = password
                };

                db.Users.Add(newUser);
                db.SaveChanges();

                MessageBox.Show("Account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                txtNewUser.Clear();
                txtNewPassword.Clear();
                panelCreate.Visible = false;
                panelLogin.Visible = true;
            }
        }
    }
}
