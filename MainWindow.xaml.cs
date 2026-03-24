using System;
using System.Windows;
using System.Windows.Controls;
using FitnessClub.Services;
using FitnessClub.Views;

namespace FitnessClub.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            try
            {
                InitializeComponent();
                LoadUserInfo();
                SetupMenuByRole();
                ShowDefaultView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации:\n{ex.Message}\n\n{ex.StackTrace}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                System.IO.File.AppendAllText("crash_log.txt",
                    $"MainWindow Error: {ex.Message}\n{ex.StackTrace}\n\n");

                throw;
            }
        }

        private void LoadUserInfo()
        {
            try
            {
                if (AuthService.CurrentUser == null)
                {
                    MessageBox.Show("CurrentUser is null!");
                    return;
                }

                txtUserName.Text = $"{AuthService.CurrentUser.LastName} {AuthService.CurrentUser.FirstName}";
                txtUserRole.Text = AuthService.CurrentUser.RoleName;
            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText("crash_log.txt",
                    $"LoadUserInfo Error: {ex.Message}\n\n");
                throw;
            }
        }

        private void SetupMenuByRole()
        {
            try
            {
                string roleName = AuthService.CurrentUser.RoleName.Trim().ToLower();

                if (roleName == "администратор")
                {
                    btnReports.Visibility = Visibility.Visible;
                    btnEmployees.Visibility = Visibility.Visible;
                }
                else if (roleName == "менеджер")
                {
                    btnReports.Visibility = Visibility.Collapsed;
                    btnEmployees.Visibility = Visibility.Collapsed;
                }
                else if (roleName == "тренер")
                {
                    btnReports.Visibility = Visibility.Collapsed;
                    btnEmployees.Visibility = Visibility.Collapsed;
                    btnClients.Visibility = Visibility.Collapsed;
                    btnSubscriptions.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText("crash_log.txt",
                    $"SetupMenuByRole Error: {ex.Message}\n\n");
                throw;
            }
        }

        private void ShowDefaultView()
        {
            try
            {
                string roleName = AuthService.CurrentUser.RoleName.Trim().ToLower();

                if (roleName == "администратор")
                    MainContent.Content = new ReportsView();
                else if (roleName == "менеджер")
                    MainContent.Content = new ClientsView();
                else if (roleName == "тренер")
                    MainContent.Content = new VisitsView();
            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText("crash_log.txt",
                    $"ShowDefaultView Error: {ex.Message}\n\n");
                throw;
            }
        }

        private void BtnReports_Click(object sender, RoutedEventArgs e) => MainContent.Content = new ReportsView();
        private void BtnEmployees_Click(object sender, RoutedEventArgs e) => MainContent.Content = new EmployeesView();
        private void BtnClients_Click(object sender, RoutedEventArgs e) => MainContent.Content = new ClientsView();
        private void BtnSubscriptions_Click(object sender, RoutedEventArgs e) => MainContent.Content = new SubscriptionsView();
        private void BtnVisitsList_Click(object sender, RoutedEventArgs e) => MainContent.Content = new VisitsView();

        private void BtnMarkVisit_Click(object sender, RoutedEventArgs e)
        {
            var window = new MarkVisitWindow();
            window.ShowDialog();
        }

        private void BtnProfile_Click(object sender, RoutedEventArgs e)
        {
            var profileWindow = new UserProfileWindow();
            profileWindow.Owner = this;
            profileWindow.ShowDialog();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы действительно хотите выйти?", "Выход",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                AuthService.Logout();

                var loginWindow = new LoginWindow();
                if (loginWindow.ShowDialog() == true)
                {
                    LoadUserInfo();
                    SetupMenuByRole();
                    ShowDefaultView();
                }
                else
                {
                    Application.Current.Shutdown();
                }
            }
        }
    }
}