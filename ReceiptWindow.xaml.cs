using System;
using System.IO;
using System.Windows;

namespace FitnessClub.Views
{
    public partial class ReceiptWindow : Window
    {
        public ReceiptWindow(string clientName, string subscriptionName,
            string period, decimal amount, string paymentType)
        {
            InitializeComponent();

            txtReceiptNumber.Text = "№ чека: " + DateTime.Now.ToString("yyyyMMdd") + "-" + new Random().Next(1000, 9999).ToString();
            txtDate.Text = "Дата: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            txtClient.Text = clientName;
            txtSubscription.Text = subscriptionName;
            txtPeriod.Text = period;
            txtPaymentType.Text = paymentType;
            txtAmount.Text = amount.ToString("C");
            txtCashier.Text = "Кассир: " + (Services.AuthService.CurrentUser?.LastName ?? "Менеджер");
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string fileName = $"Чек_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                string fullPath = Path.Combine(desktopPath, fileName);

                string receiptText = $@"
════════════════════════════════════════
           FITNESS CLUB
════════════════════════════════════════

{txtReceiptNumber.Text}
{txtDate.Text}

────────────────────────────────────────
Клиент: {txtClient.Text}
Абонемент: {txtSubscription.Text}
Период: {txtPeriod.Text}
────────────────────────────────────────

Способ оплаты: {txtPaymentType.Text}
СУММА: {txtAmount.Text}

────────────────────────────────────────
{txtCashier.Text}

════════════════════════════════════════
      Спасибо за покупку!
════════════════════════════════════════
";

                File.WriteAllText(fullPath, receiptText, System.Text.Encoding.UTF8);
                MessageBox.Show($"Чек сохранён на рабочий стол!\n{fullPath}", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка");
            }
        }

        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Для печати откройте сохранённый файл чека и распечатайте его через текстовый редактор.",
                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}