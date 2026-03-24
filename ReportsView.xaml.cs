using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using FitnessClub.Data;

namespace FitnessClub.Views
{
    public partial class ReportsView : UserControl
    {
        public ReportsView()
        {
            InitializeComponent();
            LoadReports();
        }

        private void LoadReports()
        {
            try
            {
               
                var totalClients = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Persons WHERE client_data_id IS NOT NULL");
                txtTotalClients.Text = totalClients?.ToString() ?? "0";

               
                var revenue = DatabaseHelper.ExecuteScalar(
                    @"SELECT ISNULL(SUM(total_cost_of_the_subscription), 0) 
                      FROM Purchase_of_a_Subscription 
                      WHERE purchase_date >= DATEADD(month, -1, GETDATE())");
                txtMonthlyRevenue.Text = $"{Math.Round(Convert.ToDecimal(revenue), 2)} ₽";

               
                var todayVisits = DatabaseHelper.ExecuteScalar(
                    @"SELECT COUNT(*) FROM Client_Visits 
                      WHERE CAST(date_of_visit AS DATE) = CAST(GETDATE() AS DATE)");
                txtTodayVisits.Text = todayVisits?.ToString() ?? "0";

                
                var activeSubs = DatabaseHelper.ExecuteScalar(
                    @"SELECT COUNT(*) FROM Subscription_Client sc
                      JOIN Subscription_status ss ON sc.id_subscription_status = ss.id_subscription_status
                      WHERE ss.status_name = N'Активен' 
                      AND sc.end_date_subscription >= GETDATE()");
                txtActiveSubscriptions.Text = activeSubs?.ToString() ?? "0";

                
                var totalCoaches = DatabaseHelper.ExecuteScalar(
                    @"SELECT COUNT(*) FROM Persons WHERE coach_data_id IS NOT NULL");
                txtTotalCoaches.Text = totalCoaches?.ToString() ?? "0";

               
                var expiringSubs = DatabaseHelper.ExecuteScalar(
                    @"SELECT COUNT(*) FROM Subscription_Client sc
                      JOIN Subscription_status ss ON sc.id_subscription_status = ss.id_subscription_status
                      WHERE ss.status_name = N'Активен'
                      AND sc.end_date_subscription BETWEEN GETDATE() AND DATEADD(day, 7, GETDATE())");
                txtExpiringSubscriptions.Text = expiringSubs?.ToString() ?? "0";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки отчётов: " + ex.Message);
            }
        }
    }
}