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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace StoreBuildingMaterials.Views
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        StoreBuildingMaterialsEntities db = new StoreBuildingMaterialsEntities();

        public MainPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            var postavshiks = db.Postavshikes.ToList();
            postavshiks.Insert(0, new Postavshikes { PostavshikesName = "Все поставщики" });
            cbFilter.ItemsSource = postavshiks;
            cbFilter.SelectedIndex = 0;

            if (AppSession.CurrentUser != null && AppSession.CurrentUser.RolesID == 1)
            {
                btnAdd.Visibility = Visibility.Visible;
                SearchFilterSort.Visibility = Visibility.Visible;
            }
            else if (AppSession.CurrentUser != null && AppSession.CurrentUser.RolesID == 2)
            {
                SearchFilterSort.Visibility = Visibility.Visible;
            }

            UpdateData();
        }

        public void UpdateData()
        {
            // Защита от срабатывания событий до полной инициализации окна
            if (ListMain == null || cbFilter == null || cbSort == null || txtSearch == null)
                return;

            db = new StoreBuildingMaterialsEntities(); 
            var currentTovars = db.Tovars
                .Include("TovarNames")
                .Include("Postavshikes")
                .Include("Categories")
                .Include("Manufactures")
                .ToList();

            // ФИЛЬТРАЦИЯ
            if (cbFilter.SelectedIndex > 0)
            {
                var selectedPostavshik = cbFilter.SelectedItem as Postavshikes;
                if (selectedPostavshik != null)
                {
                    currentTovars = currentTovars.Where(t => t.PostavshikesID == selectedPostavshik.PostavshikesID).ToList();
                }
            }

            // ПОИСК
            string search = txtSearch.Text.ToLower();
            if (!string.IsNullOrWhiteSpace(search))
            {
                currentTovars = currentTovars.Where(t =>
                    (t.Article != null && t.Article.ToLower().Contains(search)) ||
                    (t.Opisanie != null && t.Opisanie.ToLower().Contains(search)) ||
                    (t.TovarNames != null && t.TovarNames.TovarName.ToLower().Contains(search)) ||
                    (t.Manufactures != null && t.Manufactures.ManufacturesName.ToLower().Contains(search))
                ).ToList();
            }

            // СОРТИРОВКА
            if (cbSort.SelectedIndex == 1)
                currentTovars = currentTovars.OrderBy(t => t.Ostatok).ToList();
            else if (cbSort.SelectedIndex == 2)
                currentTovars = currentTovars.OrderByDescending(t => t.Ostatok).ToList();

            ListMain.ItemsSource = currentTovars;
        }

        private void FilterElements_Changed(object sender, SelectionChangedEventArgs e) => UpdateData();
        private void FilterElements_Changed(object sender, TextChangedEventArgs e) => UpdateData();

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            OpenEditWindow(null);
        }

        private void dgTovars_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (AppSession.CurrentUser != null && AppSession.CurrentUser.RolesID == 1)
            {
                if (ListMain.SelectedItem is Tovars selectedTovar)
                {
                    OpenEditWindow(selectedTovar);
                }
            }
        }

        private void OpenEditWindow(Tovars tovar)
        {
            TovarEditWindow openEditWindow = new TovarEditWindow(tovar, this);
            openEditWindow.Show();
        }
    }
}
