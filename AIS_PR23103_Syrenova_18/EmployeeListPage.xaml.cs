using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.IO;
using ExcelApp = Microsoft.Office.Interop.Excel;

namespace AIS_PR23103_Syrenova_18
{
    public partial class EmployeeListPage : System.Windows.Controls.Page
    {
        private Employees currentUser;
        private List<Employees> allEmployees;

        public EmployeeListPage(Employees user)
        {
            currentUser = user;
            InitializeComponent();
            LoadStatuses();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            using (var db = new AIS_PR23103_Syrenova_18Entities1())
            {
                allEmployees = db.Employees
                    .Include("Statuses")
                    .Include("Specialties")
                    .Include("Roles")
                    .ToList();

                dgEmployees.ItemsSource = allEmployees;
            }
        }

        private void LoadStatuses()
        {
            using (var db = new AIS_PR23103_Syrenova_18Entities1())
            {
                var statuses = db.Statuses.ToList();
                foreach (var status in statuses)
                {
                    cmbFilterStatus.Items.Add(status.StatusName);
                }
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void CmbFilterStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgEmployees == null) return;
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            string searchText = txtSearch.Text.Trim().ToLower();
            string selectedStatus = "";

            if (cmbFilterStatus.SelectedItem is ComboBoxItem item)
            {
                selectedStatus = item.Content.ToString();
            }
            else if (cmbFilterStatus.SelectedItem is string str)
            {
                selectedStatus = str;
            }

            using (var db = new AIS_PR23103_Syrenova_18Entities1())
            {
                var query = db.Employees
                    .Include("Statuses")
                    .Include("Specialties")
                    .Include("Roles")
                    .AsQueryable();

                if (!string.IsNullOrEmpty(searchText))
                {
                    query = query.Where(emp =>
                        emp.LastName.ToLower().Contains(searchText) ||
                        emp.FirstName.ToLower().Contains(searchText) ||
                        (emp.MiddleName != null && emp.MiddleName.ToLower().Contains(searchText)));
                }

                if (!string.IsNullOrEmpty(selectedStatus) && selectedStatus != "Все")
                {
                    query = query.Where(emp => emp.Statuses.StatusName == selectedStatus);
                }

                var result = query.ToList();

                if (result.Count == 0)
                {
                    MessageBox.Show("Сотрудники не найдены!", "Поиск",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                dgEmployees.ItemsSource = result;
            }
        }

        private void BtnDeleteEmployee_Click(object sender, RoutedEventArgs e)
        {
            if (dgEmployees.SelectedItem == null)
            {
                MessageBox.Show("Выберите сотрудника для удаления!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selected = dgEmployees.SelectedItem as Employees;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить сотрудника {selected.LastName} {selected.FirstName}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                using (var db = new AIS_PR23103_Syrenova_18Entities1())
                {
                    var employee = db.Employees.Find(selected.EmployeeID);
                    if (employee != null)
                    {
                        db.Employees.Remove(employee);
                        db.SaveChanges();
                    }
                }

                MessageBox.Show("Сотрудник удален!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                LoadEmployees();
            }
        }

        private void DgEmployees_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgEmployees.SelectedItem is Employees selected)
            {
                var editPage = new AddEditEmployeePage(currentUser, selected);
                NavigationService.Navigate(editPage);
            }
        }

        private void BtnAddEmployee_Click(object sender, RoutedEventArgs e)
        {
            var addPage = new AddEditEmployeePage(currentUser, null);
            NavigationService.Navigate(addPage);
        }

        private void BtnExportToExcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var excelApp = new ExcelApp.Application();
                excelApp.Visible = true;

                ExcelApp.Workbook workbook = excelApp.Workbooks.Add();
                ExcelApp.Worksheet worksheet = workbook.Sheets[1];
                worksheet.Name = "Сотрудники";

                string[] headers = { "Фамилия", "Имя", "Отчество", "Email", "Статус", "Специальность", "Роль" };
                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1] = headers[i];
                }

                ExcelApp.Range headerRange = worksheet.Range["A1:G1"];
                headerRange.Font.Bold = true;
                headerRange.Interior.Color = 15790320;

                var employees = dgEmployees.ItemsSource as List<Employees>;
                if (employees == null) return;

                for (int i = 0; i < employees.Count; i++)
                {
                    worksheet.Cells[i + 2, 1] = employees[i].LastName;
                    worksheet.Cells[i + 2, 2] = employees[i].FirstName;
                    worksheet.Cells[i + 2, 3] = employees[i].MiddleName ?? "";
                    worksheet.Cells[i + 2, 4] = employees[i].Email;
                    worksheet.Cells[i + 2, 5] = employees[i].Statuses?.StatusName ?? "";
                    worksheet.Cells[i + 2, 6] = employees[i].Specialties?.SpecialtyName ?? "";
                    worksheet.Cells[i + 2, 7] = employees[i].Roles?.RoleName ?? "";
                }

                worksheet.Columns.AutoFit();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}