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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Task_Tracker_App
{
    public partial class UCMain : UserControl
    {
        public UCMain()
        {
            InitializeComponent();
        }
        private  void ShowAllTask()
        {
            dataGridView1.DataSource = ClsTask.getalltask(ClsLogin.userId);  
        }
        
        private void UCMain_Load(object sender, EventArgs e)
        {
            labelTitle.Text = "HI " + ClsLogin.username  + "\t this Your Task  : "; 
            if (ClsLogin.userId==1)
                btnadduser.Visible = true;
            else 
                btnadduser.Visible = false;
            ShowAllTask(); 
        }

        private void labelTitle_Click(object sender, EventArgs e)
        {

        }
       
        private void btnaddTask_Click(object sender, EventArgs e)
        {
          AddTaskForm frm = new AddTaskForm();
            frm.ShowDialog(); 

        }

        private void btnadduser_Click(object sender, EventArgs e)
        {
            AdduserForm frm = new AdduserForm();
            frm.ShowDialog(); 
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormMain frm = (FormMain)this.Parent.Parent;
            UCLogin uc = new UCLogin();
            
            frm.showUserControl(uc); 
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
