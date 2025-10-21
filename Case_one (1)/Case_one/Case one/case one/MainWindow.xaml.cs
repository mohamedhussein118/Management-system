using case_one.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace case_one
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Context Context=new Context();
        public static string CurrentUserName { get; set; }

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string name =username.Text;
            string password=(pass.Password).ToString();
            if(string.IsNullOrEmpty(name) || string.IsNullOrEmpty(password))
            {
                Error.Text = "Please enter both username and password.";
                return;
            }
            var stradmin = (from s in Context.users where s.Name == name && s.Password == password && s.Role == "admin" select s).FirstOrDefault();
           var stremployee =( from s in Context.users where s.Name == name && s.Password == password && s.Role == "employee" select s).FirstOrDefault();

            if (stradmin != null )
            {
               CurrentUserName=username.Text ;
                Admin admin = new Admin();
                admin.Show();
                this.Close();
            }
            else if(stremployee != null )
            {
                CurrentUserName = username.Text;
                Employee employee = new Employee(); 
                employee.Show();
                this.Close();
            }
            else
            {
                Error.Text = "Invalid Passsword or Username!! ";
            }
        }
    }
}