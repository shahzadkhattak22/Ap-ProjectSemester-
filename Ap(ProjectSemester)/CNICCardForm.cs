using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ap_ProjectSemester_
{
    public partial class CNICCardForm : Form
    {

        public CNICCardForm(
            string fullName,
            string fatherName,
            string nationality,
            string cnic,
            string dob,
            string gender,
            string issueDate,
            string expiryDate,
            string address)
        {
            InitializeComponent();

         lblFulname.Text = fullName;
            lblfathername.Text = fatherName;
            lblNationality.Text = nationality;
            lblNationality1.Text = nationality;
            labCINC.Text= cnic;
           lablDOB.Text=  dob;
            lblGend.Text = gender;
            lablissudate.Text =  issueDate;
            labelexpridate.Text =  expiryDate;
            //lblAddress.Text = "Address: " + address;
        }

        
    }

}
