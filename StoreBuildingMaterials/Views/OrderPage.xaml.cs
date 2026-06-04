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
    /// Логика взаимодействия для OrderPage.xaml
    /// </summary>
    public partial class OrderPage : Page
    {
        StoreBuildingMaterialsEntities db = new StoreBuildingMaterialsEntities();

        public OrderPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (AppSession.CurrentUser != null && AppSession.CurrentUser.RolesID == 1)
            {
                btnAddOrder.Visibility = Visibility.Visible;
            }

            UpdateData();
        }
        public void UpdateData()
        {
            if (dgOrders == null) return;

            db = new StoreBuildingMaterialsEntities(); // Обновляем контекст
            dgOrders.ItemsSource = db.Orders.ToList();
        }

        private void btnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            OpenEditWindow(null);
        }

        private void dgOrders_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // Только администратор может открывать окно редактирования
            if (AppSession.CurrentUser != null && AppSession.CurrentUser.RolesID == 1)
            {
                if (dgOrders.SelectedItem is Orders selectedOrder)
                {
                    OpenEditWindow(selectedOrder);
                }
            }
        }

        private void OpenEditWindow(Orders order)
        {
            OrderEditWindow openEditWindow = new OrderEditWindow(order, this);
            openEditWindow.Show();
        }
    }
}
