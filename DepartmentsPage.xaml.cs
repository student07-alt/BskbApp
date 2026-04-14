using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Controls;

namespace BskbApp
{
    public partial class DepartmentsPage : Page
    {
        public DepartmentsPage()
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
                    var departments = await db.departments.ToListAsync();
                    dgDepartments.ItemsSource = departments;
                }
            }
            catch (Exception)
            {
                dgDepartments.ItemsSource = null;
            }
        }
    }
}