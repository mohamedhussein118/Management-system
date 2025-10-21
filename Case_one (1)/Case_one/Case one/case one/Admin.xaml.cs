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
using case_one.Data;
using Microsoft.EntityFrameworkCore;

namespace case_one
{
    /// <summary>
    /// Interaction logic for Admin.xaml
    /// </summary>
    public partial class Admin : Window
    {
        Context db = new Context();
        public Admin()
        {
            InitializeComponent();
            distasks();
        }
        public void distasks()
        {
            var displaytask = from t in db.tasks
                              join u in db.users on t.EmployeeId equals u.Id
                              select new
                              {
                                  t.Id,
                                  t.Title,
                                  t.Description,
                                  t.Status,
                                 EmployeeName = u.Name
                              };
            dgTasks.ItemsSource = displaytask.ToList();
        }
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            int taskid = int.Parse(txtTaskId.Text);
            string tittle = txtTitle.Text;
            string description = txtDescription.Text;
            string status = cmbStatus.Text;
            string emp = Employee.Text;
            int id = 0;
            var empnid = (from s in db.users
                          where s.Name == emp && s.Role=="employee"
                          select s.Id).FirstOrDefault();
            id = empnid;
            if (id == 0) { MessageBox.Show("Not found the employee", "Not Found", MessageBoxButton.OK,MessageBoxImage.Warning); }
            tasks task = new tasks()
            {
                Id = taskid,
                Title = tittle,
                Description = description,
                Status = status,
                EmployeeId = id
            };
            db.tasks.Add(task);
            db.SaveChanges();
        distasks();
            ClearForm();
            MessageBox.Show("Task added successfully!");



        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("If you want to Edit What You Should do:" +
                "1-Write the task Id which You want To Edit It " +
                "2- You should Select The Task From List");
            if (dgTasks.SelectedItem == null)
            {
                MessageBox.Show("Please select a task to edit!");
                return;
            }
            if (string.IsNullOrEmpty( txtTaskId.Text) || string.IsNullOrEmpty(txtDescription.Text) || string.IsNullOrEmpty(txtTitle.Text) || string.IsNullOrEmpty(cmbStatus.Text) || string.IsNullOrEmpty(Employee.Text))
            {
                MessageBox.Show("Please Enter All Data!!", "no Data", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int taskid = int.Parse(txtTaskId.Text);
            string title = txtTitle.Text;
            string description = txtDescription.Text;
            string status = cmbStatus.Text;
            string emp = Employee.Text;

            var empnid = (from s in db.users
                          where s.Name == emp
                          select s.Id).FirstOrDefault();
          

            var existingTask = db.tasks.Find(taskid);
            existingTask.Id = taskid;
            existingTask.Title = title;
            existingTask.Description = description;
            existingTask.Status = status;
            existingTask.EmployeeId = empnid;

            db.SaveChanges();
            ClearForm();
            distasks();




            MessageBox.Show("Task updated successfully!");
        }
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgTasks.SelectedItem == null )
            {
                MessageBox.Show("Please select a task to delete!");
                return;
            }
            if(txtTaskId==null)
            {
                MessageBox.Show("Please enter a valid Task ID Which You Selected to delete!");
                return;
            }

            ``
            int taskid = int.Parse(txtTaskId.Text);

            
            var taskToDelete = db.tasks.FirstOrDefault(t => t.Id == taskid);
            if (taskToDelete != null)
            {
                db.tasks.Remove(taskToDelete);
                db.SaveChanges();
                
                MessageBox.Show("Task deleted successfully!");
            }
            distasks();
            ClearForm();
        }

        private void ClearForm()
        {
            txtTaskId.Clear();
            txtTitle.Clear();
            txtDescription.Clear();
            cmbStatus.SelectedIndex = 0;
            Employee.Clear(); ;
        }
    }
}
