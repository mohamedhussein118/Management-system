using case_one.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace case_one
{
    /// <summary>
    /// Interaction logic for Employee.xaml
    /// </summary>
    public partial class Employee : Window
    {
        Context db = new Context();
        public Employee()
        {
            InitializeComponent();
            name.Text = $"[{MainWindow.CurrentUserName}]";
            disptasks();
            disctasks();

        }
        public void disptasks()
        {
            var displaytask = from t in db.tasks where t.Status!= "Completed"
                              
                              select new
                              {
                                  t.Id,
                                  t.Title,
                                  t.Description,
                                  t.Status,
                                 
                              };
           dgPendingTasks.ItemsSource = displaytask.ToList();
        }
        public void disctasks()
        {
            var displaytask = from t in db.tasks
                              where t.Status == "Completed"
                              
                              select new
                              {
                                  t.Id,
                                  t.Title,
                                  t.Description,
                                  t.Status,
                                  
                              };
            dgCompletedTasks.ItemsSource = displaytask.ToList();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int taskid = int.Parse(txtTaskId.Text);
            string status = cmbStatus.Text;
            var task = db.tasks.Find(taskid);
            if (task != null)
            {
                if(status=="Completed")
                {
                    MessageBox.Show("Task Updata.");
                    
                    task.Status = "Completed";
                    db.SaveChanges();
                    disptasks();
                    disctasks();
                }
                else
                {
                    MessageBox.Show("Task Updata.");
                    task.Status = status;
                    db.SaveChanges();
                    disptasks();
                    disctasks();
                }

            }
            else
            {
                MessageBox.Show("Task not found.");
            }
            txtTaskId.Clear();
            cmbStatus.SelectedIndex = -1;
        }
    }
}