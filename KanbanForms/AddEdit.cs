using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kanban501
{
    public partial class AddEdit : Form
    {
        private KabanTask _task;
        public AddEdit(KabanTask task)
        {
            InitializeComponent();
            StatusBox.SelectedIndex = 0;
            _task = task;
            ActivityBox.Text = task.Name;
            ResourceBox.Text = task.Resources;
            DateBox.Value = task.DueDate;
            StatusBox.Text = task.Status;
            PriorityBox.Text = task.Priority.ToString(); ;
            
        }
        private void OkButton_Click(object sender, EventArgs e)
        {
            
            _task.Status = StatusBox.Text;
            _task.Name = ActivityBox.Text;
            _task.Resources = ResourceBox.Text;
            _task.DueDate = DateBox.Value;
            _task.Priority = int.Parse(PriorityBox.Text);
            this.Close();       
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
