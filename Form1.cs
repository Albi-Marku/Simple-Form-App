using System;
using System.Windows.Forms;

namespace SimpleFormsApp
{
    public class Form1 : Form
    {
        private Label lblName, lblEmail, lblPassword, lblMessage;
        private TextBox txtName, txtEmail, txtPassword;
        private Button btnRegister;

        public Form1()
        {
            this.Text = "Registration Form";
            this.Width = 400;
            this.Height = 300;

            // Name
            lblName = new Label { Text = "Name:", Left = 30, Top = 30, AutoSize = true };
            txtName = new TextBox { Left = 120, Top = 25, Width = 200 };

            // Email
            lblEmail = new Label { Text = "Email:", Left = 30, Top = 70, AutoSize = true };
            txtEmail = new TextBox { Left = 120, Top = 65, Width = 200 };

            // Password
            lblPassword = new Label { Text = "Password:", Left = 30, Top = 110, AutoSize = true };
            txtPassword = new TextBox { Left = 120, Top = 105, Width = 200, PasswordChar = '*' };

            // Register button
            btnRegister = new Button { Text = "Register", Left = 120, Top = 150, Width = 100 };
            btnRegister.Click += BtnRegister_Click;

            // Message label
            lblMessage = new Label { Left = 120, Top = 190, AutoSize = true, ForeColor = System.Drawing.Color.Green };

            // Add controls
            this.Controls.Add(lblName);
            this.Controls.Add(txtName);
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnRegister);
            this.Controls.Add(lblMessage);
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblMessage.Text = "Please fill all fields!";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                lblMessage.Text = $"Registered {txtName.Text} successfully!";
                lblMessage.ForeColor = System.Drawing.Color.Green;
            }
        }
    }
}
