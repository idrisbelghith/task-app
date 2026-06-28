using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using taskItem;

namespace Task_Tracker_App
{
    public partial class AdduserForm : Form
    {
        public AdduserForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void adduser()
        {
            string username=txtbxtadduser.Text;
            string pass = textBoxpass.Text; 
            string confirmpass=textBoxconfirmpass.Text;
            if(username!=""&&pass==confirmpass)
            {
                if (ClsAuth.adduser(username,pass))
                    MessageBox.Show("User Add Successfully ", "add user",MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("failed","",MessageBoxButtons.OK,MessageBoxIcon.Error);
        }
        private void AdduserForm_Load(object sender, EventArgs e)
        {

        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            adduser(); 
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            textBoxpass.Text = "";
            txtbxtadduser.Text = "";
            textBoxconfirmpass.Text= "";  

        }
    }
}
