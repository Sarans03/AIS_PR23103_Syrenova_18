using System;
using System.Windows;
using System.Linq;

namespace AIS_PR23103_Syrenova_18
{
    public partial class MainWindow : Window
    {
        private Employees currentUser;

        public MainWindow(Employees user)
        {
            InitializeComponent();
            currentUser = user;

            txtUserName.Text = $"{user.LastName} {user.FirstName} {user.MiddleName}";

            SetGreeting();

            NavigateToRolePage();
        }

        private void SetGreeting()
        {
            int hour = DateTime.Now.Hour;
            int minute = DateTime.Now.Minute;
            double time = hour + minute / 60.0;

            string greeting;

            if (time >= 8.5 && time < 12.0)
            {
                greeting = "Доброе утро";
            }
            else if (time >= 12.0 && time < 18.0)
            {
                greeting = "Добрый день";
            }
            else if (time >= 18.0 && time < 19.83)
            {
                greeting = "Добрый вечер";
            }
            else
            {
                greeting = "Добро пожаловать";
            }

            txtGreeting.Text = greeting;
        }

        private void NavigateToRolePage()
        {
            using (var db = new AIS_PR23103_Syrenova_18Entities1())
            {
                var user = db.Employees
                    .Include("Roles")
                    .FirstOrDefault(u => u.EmployeeID == currentUser.EmployeeID);

                string roleName = user?.Roles?.RoleName ?? "";

                if (roleName == "Admin")
                {
                    MainFrame.Navigate(new EmployeeListPage(currentUser));
                }
                else if (roleName == "Teacher")
                {
                    MainFrame.Navigate(new UnfinishDevelop("Преподаватель"));
                }
                else if (roleName == "DepartmentHead")
                {
                    MainFrame.Navigate(new UnfinishDevelop(""));
                }
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            AuthorizationWindow authWindow = new AuthorizationWindow();
            authWindow.Show();
            this.Close();
        }
    }
}