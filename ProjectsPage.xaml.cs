using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Controls;

namespace BskbApp
{
    public partial class ProjectsPage : Page
    {
        public ProjectsPage()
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
                    var projects = await db.projects.ToListAsync();
                    dgProjects.ItemsSource = projects;
                }
            }
            catch (Exception)
            {
                dgProjects.ItemsSource = null;
            }
        }
    }
}