using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using FitnessClub.Data;

namespace FitnessClub.Views
{
    public partial class EmployeesView : UserControl
    {
        public EmployeesView()
        {
            InitializeComponent();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            try
            {
                string sql = @"
                    SELECT 
                        p.person_id,
                        p.last_name,
                        p.name,
                        p.patronymic,
                        p.phone_number,
                        p.date_of_birth,
                        ea.login_employee,
                        r.role_name
                    FROM Persons p
                    JOIN Employee_authorization_data ea ON p.employee_authorization_data_id = ea.employee_authorization_data_id
                    JOIN Role r ON p.id_role = r.id_role
                    ORDER BY p.last_name";

                DataTable dt = DatabaseHelper.ExecuteQuery(sql);
                if (dt != null)
                {
                    dgEmployees.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            string search = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                LoadEmployees();
                return;
            }

            try
            {
                string sql = @"
                    SELECT 
                        p.person_id,
                        p.last_name,
                        p.name,
                        p.patronymic,
                        p.phone_number,
                        p.date_of_birth,
                        ea.login_employee,
                        r.role_name
                    FROM Persons p
                    JOIN Employee_authorization_data ea ON p.employee_authorization_data_id = ea.employee_authorization_data_id
                    JOIN Role r ON p.id_role = r.id_role
                    WHERE p.last_name LIKE @search OR p.name LIKE @search OR ea.login_employee LIKE @search
                    ORDER BY p.last_name";

                SqlParameter param = new SqlParameter("@search", "%" + search + "%");
                DataTable dt = DatabaseHelper.ExecuteQuery(sql, param);
                if (dt != null)
                {
                    dgEmployees.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message);
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Добавление сотрудника будет реализовано в следующей версии", "Информация");
        }
    }
}