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
    public partial class FormMain : Form
    {
        private UCLogin Uclogin = new UCLogin(); 
        private UCMain UCMain = new UCMain();    
        public FormMain()
        {
            InitializeComponent();
            showUserControl(Uclogin);

        }
        public  void showUserControl(UserControl uc)
        {
            mainPanel.Controls.Clear();

            uc.Dock = DockStyle.Fill;

            mainPanel.Controls.Add(uc);
            uc.BringToFront();
        }
     
        private void FormMain_Load(object sender, EventArgs e)
        {
          
        }

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
