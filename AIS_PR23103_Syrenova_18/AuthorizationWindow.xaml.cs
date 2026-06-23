using System;
using System.Linq;
using System.Windows;
using System.Windows.Threading;

namespace AIS_PR23103_Syrenova_18
{
    public partial class AuthorizationWindow : Window
    {
        private int failedAttempts = 0;
        private string currentCaptcha = "";
        private bool isBlocked = false;
        private DispatcherTimer blockTimer;
        private int remainingSeconds = 10; 

        public AuthorizationWindow()
        {
            InitializeComponent();

            blockTimer = new DispatcherTimer();
            blockTimer.Interval = TimeSpan.FromSeconds(1);
            blockTimer.Tick += BlockTimer_Tick;
        }

        private void BtnShowPassword_Click(object sender, RoutedEventArgs e)
        {
            if (pwdPassword.Visibility == Visibility.Visible)
            {
                txtPassword.Text = pwdPassword.Password;
                pwdPassword.Visibility = Visibility.Collapsed;
                txtPassword.Visibility = Visibility.Visible;
            }
            else
            {
                pwdPassword.Password = txtPassword.Text;
                pwdPassword.Visibility = Visibility.Visible;
                txtPassword.Visibility = Visibility.Collapsed;
            }
        }

        private void GenerateCaptcha()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random random = new Random();
            currentCaptcha = new string(Enumerable.Repeat(chars, 6)
                .Select(s => s[random.Next(s.Length)]).ToArray());

            txtCaptchaCode.Text = currentCaptcha;
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (isBlocked)
            {
                txtError.Text = "Вход заблокирован. Подождите...";
                return;
            }

            string login = txtLogin.Text.Trim();
            string password = pwdPassword.Visibility == Visibility.Visible
                ? pwdPassword.Password
                : txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                txtError.Text = "Введите логин и пароль";
                return;
            }

            using (var db = new AIS_PR23103_Syrenova_18Entities1())
            {
                var user = db.Employees
                    .FirstOrDefault(u => u.Login == login && u.Password == password);

                if (user != null)
                {
                    if (pnlCaptcha.Visibility == Visibility.Visible)
                    {
                        if (txtCaptchaInput.Text.Trim().ToUpper() != currentCaptcha)
                        {
                            txtError.Text = "Неверная CAPTCHA!";
                            failedAttempts++;
                            if (failedAttempts >= 2)
                            {
                                BlockLogin();
                            }
                            return;
                        }
                    }

                    MessageBox.Show($"Добро пожаловать, {user.LastName} {user.FirstName}!",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    MainWindow mainWindow = new MainWindow(user);
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    failedAttempts++;

                    if (failedAttempts == 1)
                    {
                        txtError.Text = "Неверный логин или пароль. Введите CAPTCHA:";
                        pnlCaptcha.Visibility = Visibility.Visible;
                        GenerateCaptcha();
                    }
                    else
                    {
                        BlockLogin();
                    }
                }
            }
        }

        private void BlockLogin()
        {
            isBlocked = true;
            remainingSeconds = 10;

            btnLogin.IsEnabled = false;

            blockTimer.Start();

            txtError.Text = "";

            UpdateTimerDisplay();
        }

        private void UpdateTimerDisplay()
        {
            if (remainingSeconds > 0)
            {
                txtTimer.Text = $"Вход заблокирован. Повторная попытка через {remainingSeconds} сек.";
                txtTimer.Visibility = Visibility.Visible;
            }
            else
            {
                txtTimer.Visibility = Visibility.Collapsed;
            }
        }

        private void BlockTimer_Tick(object sender, EventArgs e)
        {
            remainingSeconds--;
            UpdateTimerDisplay();

            if (remainingSeconds <= 0)
            {
                isBlocked = false;
                blockTimer.Stop();

                btnLogin.IsEnabled = true;

                GenerateCaptcha();
                txtCaptchaInput.Clear();
                txtCaptchaInput.Focus();

                failedAttempts = 0;
                txtError.Text = "";
            }
        }
    }
}