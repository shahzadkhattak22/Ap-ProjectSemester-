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
    public partial class MainForm : Form
    {
        string str = @"Data Source=DESKTOP-BF6JJC9\SQLEXPRESS;Initial Catalog=Khattak;Integrated Security=true";
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnGenerateCard_Click(object sender, EventArgs e)
        {
            int Nic = 0;
            string FullName ="Fullname :"+txtFullName.Text;
            string FatherName= "FatherName :" + txtFatherName.Text;
            string CNIC= "CNIC :" + txtCNIC.Text;
            string DOB= "DOB :" + txtDOB.Text;
            string gender = "Gender: " + (rdoMale.Checked ? "Male" : "Female");
            string Issuse_Date = "Issuse_Date :" + txtIssueDate;
            string Expiry_Date= "Expiry_Date :" + txtExpiryDate.Text;
            string Address= "Address :" + txtAddress.Text;
            string PermanentAddress = "PermanentAddress :" + txtPermanentAddress.Text;
             MessageBox.Show("NIC Card Generated Successfully!");
 
            if (txtCNIC.Text.Length < 13)
            {
                MessageBox.Show("CNIC must be 13 digits. Please re-enter!",
                                "Invalid CNIC",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                txtCNIC.Focus();
                return;
            }
            //string gender;
            if (rdoMale.Checked)
            {
                gender = "Male";
            }
            else
            {
                gender = "Female";
            }
            CNICCardForm c = new CNICCardForm(txtFullName.Text, txtFatherName.Text, txtNationality.Text, txtCNIC.Text, txtDOB.Text ,txtIssueDate.Text, txtExpiryDate.Text, txtAddress.Text, txtPermanentAddress.Text);
            c.Show();
            this.Hide();
        }

        private void btnLoadPhoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            ofd.Title = "Select Photo";
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(ofd.FileName);
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void btnSavedRecord_Click(object sender, EventArgs e)
        {
            try
            {
                string gender = "";
                if(rdoMale.Checked)
                {
                    gender = "Male";

                 }
                else
                {
                    gender = "Female";
                }
                    SqlConnection con = new SqlConnection(str);
                con.Open();
                string q = "Insert into Record values('" + txtFullName.Text + "','" + txtFatherName.Text + "','" + txtCNIC.Text + "','" + txtDOB.Text  + "','"+ gender  +"','" + txtNationality.Text + "','" + txtIssueDate.Text + "','" + txtExpiryDate.Text + "','" + txtAddress.Text + "','" + txtPermanentAddress.Text + "')";
                SqlCommand cmd = new SqlCommand(q, con);
                int count = cmd.ExecuteNonQuery();
                if (count > 0)
                {
                    MessageBox.Show("Inseted Successfully :");
                }
                else
                {
                    MessageBox.Show("Not Inserted !Please Try Again Later :");
                }

            }catch (Exception ex)
            { 
                MessageBox.Show(ex.Message);
            }
             




        }
    }
}
