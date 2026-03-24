using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using FitnessClub.Data;
using FitnessClub.Models;

namespace FitnessClub.Services
{
    public static class AuthService
    {
        public static User CurrentUser { get; private set; }

        public static bool Authenticate(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            string passwordHash = SecurityHelper.HashPassword(password);

            // ДОБАВЛЕНО: полная информация о хэше
            System.IO.File.AppendAllText("debug.txt",
                $"Generated Hash: {passwordHash}\n" +
                $"Hash Length: {passwordHash.Length}\n\n");

            try
            {
                // Сначала получим хэш из базы для этого логина
                string sqlCheck = @"
            SELECT ea.password_employee 
            FROM Employee_authorization_data ea
            WHERE ea.login_employee = @login";

                SqlParameter[] checkParams = new SqlParameter[]
                {
            new SqlParameter("@login", login)
                };

                var result = DatabaseHelper.ExecuteScalar(sqlCheck, checkParams);

                if (result != null)
                {
                    string dbHash = result.ToString();
                    System.IO.File.AppendAllText("debug.txt",
                        $"DB Hash: {dbHash}\n" +
                        $"DB Hash Length: {dbHash.Length}\n" +
                        $"Match: {passwordHash == dbHash}\n");
                }
                else
                {
                    System.IO.File.AppendAllText("debug.txt",
                        $"User '{login}' NOT FOUND in database!\n");
                }

                // Основной запрос
                string sql = @"
            SELECT 
                p.person_id,
                p.name,
                p.last_name,
                p.phone_number,
                ea.login_employee,
                r.id_role,
                r.role_name
            FROM Employee_authorization_data ea
            JOIN Persons p ON ea.employee_authorization_data_id = p.employee_authorization_data_id
            JOIN Role r ON p.id_role = r.id_role
            WHERE ea.login_employee = @login 
            AND ea.password_employee = @passwordHash";

                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@login", login),
            new SqlParameter("@passwordHash", passwordHash)
                };

                DataTable dataTable = DatabaseHelper.ExecuteQuery(sql, parameters);

                if (dataTable == null) return false;

                if (dataTable.Rows.Count > 0)
                {
                    DataRow row = dataTable.Rows[0];
                    CurrentUser = new User
                    {
                        PersonId = Convert.ToInt32(row["person_id"]),
                        Login = row["login_employee"].ToString(),
                        FirstName = row["name"].ToString(),
                        LastName = row["last_name"].ToString(),
                        RoleId = Convert.ToInt32(row["id_role"]),
                        RoleName = row["role_name"].ToString().Trim(),
                        Phone = row["phone_number"].ToString()
                    };
                    return true;
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}