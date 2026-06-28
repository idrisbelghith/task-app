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
    public partial class UCLogin : UserControl
    {
        public UCLogin()
        {
            InitializeComponent();
        }

        private void txtbusername_TextChanged(object sender, EventArgs e)
        {

        }
        public void Login()
        {
            string username = EnteredUsername() ;
            string password = EnteredPassword()  ;
            int UserId = ClsAuth.VerifAuth(username, password); 
            if (UserId!= -1 )
            {
                FormMain frm = (FormMain)this.Parent.Parent; 
                UCMain ucMain = new UCMain(); 
                ClsLogin.username = username; 
                ClsLogin.userId = UserId; 
               frm.showUserControl(ucMain);    

            }
            else
            {
                MessageBox.Show("Login Failed ", "login", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

        }

        private void UCLogin_Load(object sender, EventArgs e)
        {

        }
        public string EnteredUsername()
        {
             return txtbusername.Text; 
        }

        public string EnteredPassword()

        {  return txtbpassword.Text;} 
        private void txtbpassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
             Login(); 
        }
    }
}
