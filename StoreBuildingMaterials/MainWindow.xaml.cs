using StoreBuildingMaterials.Views;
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

namespace StoreBuildingMaterials
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (AppSession.CurrentUser == null)
            {
                txtFIO.Text = "Гость";

                Orderbut.Visibility = Visibility.Collapsed;
            }
            else
            {
                txtFIO.Text = AppSession.CurrentUser.FIO;
                if (AppSession.CurrentUser.RolesID == 3)
                {
                    Orderbut.Visibility = Visibility.Collapsed;
                }
                else
                {
                    Orderbut.Visibility = Visibility.Visible;
                }
            }
            MainFrame.Navigate(new MainPage());

        }

        private void Catalogbut_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MainPage());
        }

        private void Orderbut_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new OrderPage());
        }

        private void GoBackbut_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }

        private void Exitbut_Click(object sender, RoutedEventArgs e)
        {
            AppSession.CurrentUser = null;
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Hide();
        }
    }
}
