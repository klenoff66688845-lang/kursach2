using System;
using System.Windows;
using FitnessClub.Views;

namespace FitnessClub
{
    public partial class App : Application
    {
        // ВАЖНО: храним ссылку на главное окно
        private MainWindow _mainWindow;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                var loginWindow = new FitnessClub.Views.LoginWindow();

                if (loginWindow.ShowDialog() == true)
                {
                    // СОЗДАЕМ и СОХРАНЯЕМ ссылку в поле класса
                    _mainWindow = new FitnessClub.Views.MainWindow();
                    _mainWindow.Show();
                }
                else
                {
                    Shutdown();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Критическая ошибка запуска:\n{ex.Message}\n\n{ex.StackTrace}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                // Пишем в файл для отладки
                System.IO.File.AppendAllText("crash_log.txt",
                    $"{DateTime.Now}: {ex.Message}\n{ex.StackTrace}\n\n");

                Shutdown();
            }
        }
    }
}