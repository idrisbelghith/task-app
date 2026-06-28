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
    public partial class AddTaskForm : Form
    {
        public AddTaskForm()
        {
            InitializeComponent();
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void AddTask()
        {
         string taskname = txtbxtaskname.Text ;
            string priority = "";
            bool check = false;
            if (rdbtnHigh.Checked)
            {
                priority = rdbtnHigh.Tag.ToString();
                check = true;
            }

            else if (rdbtnLow.Checked)
            {
                priority = rdbtnLow.Tag.ToString();
                check = true; 
            }
            else
            {
                priority = rdbtnNormal.Tag.ToString();
                check = true; 
            }
            if(taskname!=""&&check!=false)
            {
               if (ClsTask.AddTask(taskname, priority,ClsLogin.userId))
                    MessageBox.Show("TaskAdd","Task",MessageBoxButtons.OK, MessageBoxIcon.Information); 
               else
                    MessageBox.Show("Failed opperation", "Task", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else
                MessageBox.Show("Wrong , Empty field ", "Task", MessageBoxButtons.OK, MessageBoxIcon.Warning);







        }
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            AddTask(); 
        }

        private void AddTaskForm_Load(object sender, EventArgs e)
        {
         
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtbxtaskname.Text = ""; 
            txtbxtaskname.Focus();
            rdbtnHigh.Checked = false; rdbtnLow.Checked = false;rdbtnNormal.Checked = false; 
        }
    }
}
