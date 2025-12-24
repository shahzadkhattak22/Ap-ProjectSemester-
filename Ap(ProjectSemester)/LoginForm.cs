using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ap_ProjectSemester_
{
    public partial class LoginForm : Form
    {
        string str = @"Data Source=DESKTOP-BF6JJC9\SQLEXPRESS;Initial Catalog=Khattak;Integrated Security=true";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(str);
                con.Open();
                SqlCommand cmd = new SqlCommand("select * from SignUp where Email= '" + txtUserEmail.Text + "'", con);
                SqlDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    string Password = rdr["Password"].ToString();
                    if (Password.Equals(txtPassword.Text))
                    {
                        MainForm m = new MainForm();
                        m.Show();
                        this.Hide();
                    }
                    else if (Password != (txtPassword.Text))
                    {
                        MessageBox.Show("Incorrect Password !Please Insert Correct Password :");
                        SignUpForm sf = new SignUpForm();
                        sf.Show();
                        this.Hide();



                    }

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}


