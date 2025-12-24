using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ap_ProjectSemester_
{
    public partial class SignUpForm : Form
    {
        string str = @"Data Source=DESKTOP-BF6JJC9\SQLEXPRESS;Initial Catalog=Khattak;Integrated Security=true";
        public SignUpForm()
        {
            InitializeComponent();
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(str);
                con.Open();
                String q = "Insert Into  SignUp Values('" + txtName.Text + "','" + txtEmail.Text + "','" + txtPassword.Text + "','" + txtConfirmPassword.Text + "')";
                SqlCommand cmd = new SqlCommand(q, con);
                int count = cmd.ExecuteNonQuery();
                if (count > 0)
                {
                    MessageBox.Show("Successfully Executed ! ");
                }
                else
                {
                    MessageBox.Show("Not Executed !");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            // 1. Empty Field Check
            if (txtName.Text == "" || txtEmail.Text == "" ||
                txtPassword.Text == "" || txtConfirmPassword.Text == "")
            {
                MessageBox.Show("Please fill all fields!", "Missing Data",
                                 MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Email Format Check
            if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Invalid Email Format!", "Email Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Focus();
                return;
            }

            // 3. Password Match Check
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match!", "Password Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtConfirmPassword.Focus();
                return;
            }

            // 4. Password Length Check
            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters!", "Weak Password",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            // SUCCESS
            MessageBox.Show("SignUp Successfuly!\nWelcome: " + txtName.Text,
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    }
}

