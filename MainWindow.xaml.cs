using System.Windows;

namespace BskbApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new EmployeesPage());
            StatusText.Text = "Загружена страница сотрудников";
        }

        private void btnEmployees_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new EmployeesPage());
            StatusText.Text = "Показаны сотрудники";
        }

        private void btnProjects_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProjectsPage());
            StatusText.Text = "Показаны проекты";
        }

        private void btnDepartments_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new DepartmentsPage());
            StatusText.Text = "Показаны отделы";
        }
    }
}