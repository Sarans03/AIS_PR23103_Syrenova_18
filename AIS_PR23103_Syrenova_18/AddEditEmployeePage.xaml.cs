using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace AIS_PR23103_Syrenova_18
{
    public partial class AddEditEmployeePage : System.Windows.Controls.Page
    {
        private Employees currentUser;
        private Employees editingEmployee;
        private string selectedPhotoPath = "";
        private bool isEditMode;

        // Папка для хранения фотографий
        private string photosFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Photos");

        public AddEditEmployeePage(Employees currentUser, Employees employeeToEdit)
        {
            InitializeComponent();
            this.currentUser = currentUser;
            this.editingEmployee = employeeToEdit;
            this.isEditMode = employeeToEdit != null;

            if (!Directory.Exists(photosFolder))
            {
                Directory.CreateDirectory(photosFolder);
            }

            LoadComboBoxes();

            if (isEditMode)
            {
                txtTitle.Text = "Редактирование сотрудника";
                FillForm();
            }
            else
            {
                txtTitle.Text = "Добавление сотрудника";
            }
        }

        private void LoadComboBoxes()
        {
            using (var db = new AIS_PR23103_Syrenova_18Entities1())
            {
                cmbStatus.ItemsSource = db.Statuses.ToList();
                cmbStatus.DisplayMemberPath = "StatusName";
                cmbStatus.SelectedValuePath = "StatusID";

                cmbSpecialty.ItemsSource = db.Specialties.ToList();
                cmbSpecialty.DisplayMemberPath = "SpecialtyName";
                cmbSpecialty.SelectedValuePath = "SpecialtyID";

                cmbRole.ItemsSource = db.Roles.ToList();
                cmbRole.DisplayMemberPath = "RoleName";
                cmbRole.SelectedValuePath = "RoleID";
            }
        }

        private void FillForm()
        {
            txtLastName.Text = editingEmployee.LastName;
            txtFirstName.Text = editingEmployee.FirstName;
            txtMiddleName.Text = editingEmployee.MiddleName;
            txtEmail.Text = editingEmployee.Email;
            txtLogin.Text = editingEmployee.Login;
            pwdPassword.Password = editingEmployee.Password;

            cmbStatus.SelectedValue = editingEmployee.StatusID;
            cmbSpecialty.SelectedValue = editingEmployee.SpecialtyID;
            cmbRole.SelectedValue = editingEmployee.Role;

            if (!string.IsNullOrEmpty(editingEmployee.PhotoPath) && File.Exists(editingEmployee.PhotoPath))
            {
                selectedPhotoPath = editingEmployee.PhotoPath;
                imgPhoto.Source = new BitmapImage(new Uri(editingEmployee.PhotoPath));
                txtPhotoPath.Text = editingEmployee.PhotoPath;
            }
        }

        private void BtnSelectPhoto_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
            dialog.Title = "Выберите фотографию сотрудника";

            if (dialog.ShowDialog() == true)
            {
                selectedPhotoPath = dialog.FileName;
                imgPhoto.Source = new BitmapImage(new Uri(selectedPhotoPath));
                txtPhotoPath.Text = selectedPhotoPath;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            var tempEmployee = new Employees
            {
                LastName = txtLastName.Text.Trim(),
                FirstName = txtFirstName.Text.Trim(),
                MiddleName = txtMiddleName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Login = txtLogin.Text.Trim(),
                Password = pwdPassword.Password,
                StatusID = cmbStatus.SelectedItem != null ? (int)cmbStatus.SelectedValue : 0,
                SpecialtyID = cmbSpecialty.SelectedItem != null ? (int)cmbSpecialty.SelectedValue : 0,
                Role = cmbRole.SelectedItem != null ? (int?)cmbRole.SelectedValue : null
            };

            if (!tempEmployee.IsValid(out string errorMessage))
            {
                MessageBox.Show(errorMessage, "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string savedPhotoPath = null;
            if (!string.IsNullOrEmpty(selectedPhotoPath) && File.Exists(selectedPhotoPath))
            {
                try
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(selectedPhotoPath);
                    savedPhotoPath = Path.Combine(photosFolder, fileName);
                    File.Copy(selectedPhotoPath, savedPhotoPath, true);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения фото: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            try
            {
                using (var db = new AIS_PR23103_Syrenova_18Entities1())
                {
                    if (isEditMode)
                    {
                        var employee = db.Employees.Find(editingEmployee.EmployeeID);
                        if (employee != null)
                        {
                            employee.LastName = tempEmployee.LastName;
                            employee.FirstName = tempEmployee.FirstName;
                            employee.MiddleName = tempEmployee.MiddleName;
                            employee.Email = tempEmployee.Email;
                            employee.Login = tempEmployee.Login;
                            employee.Password = tempEmployee.Password;
                            employee.StatusID = tempEmployee.StatusID;
                            employee.SpecialtyID = tempEmployee.SpecialtyID;
                            employee.Role = tempEmployee.Role;

                            if (savedPhotoPath != null)
                            {
                                employee.PhotoPath = savedPhotoPath;
                            }

                            db.SaveChanges();
                        }
                    }
                    else
                    {
                        tempEmployee.PhotoPath = savedPhotoPath;
                        db.Employees.Add(tempEmployee);
                        db.SaveChanges();
                    }
                }

                MessageBox.Show(
                    isEditMode ? "Сотрудник обновлен!" : "Сотрудник добавлен!",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                NavigationService.Navigate(new EmployeeListPage(currentUser));
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                string errorText = "Ошибка валидации данных:\n\n";
                foreach (var entityErrors in ex.EntityValidationErrors)
                {
                    foreach (var validationError in entityErrors.ValidationErrors)
                    {
                        errorText += $"• {validationError.ErrorMessage}\n";
                    }
                }
                MessageBox.Show(errorText, "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EmployeeListPage(currentUser));
        }
    }
}