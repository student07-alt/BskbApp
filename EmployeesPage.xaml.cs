using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Controls;

namespace BskbApp
{
    public partial class EmployeesPage : Page
    {
        public EmployeesPage()
        {
            InitializeComponent();
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                using (var db = new НехтехимавтоматикаEntities())
                {
                    var employees = await db.employees
                        .Include(e => e.departments)
                        .ToListAsync();
                    dgEmployees.ItemsSource = employees;
                }
            }
            catch (Exception)
            {
                dgEmployees.ItemsSource = null;
            }
        }
    }
}