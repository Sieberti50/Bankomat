using System;
using System.Windows;
using System.Windows.Controls;

namespace BankomatSimulator
{
    public partial class MainWindow : Window
    {
        private const string CorrectPin = "123456"; 
        private decimal Balance = 1000.00m;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string pin = PinBox.Password;

            if (pin.Length != 6 || !int.TryParse(pin, out _))
            {
                ErrorLabel.Content = "PIN musi być 6-cyfrowy i składać się tylko z cyfr.";
                return;
            }

            if (pin == CorrectPin)
            {
                LoginPanel.Visibility = Visibility.Collapsed;
                MainPanel.Visibility = Visibility.Visible;
                MessageLabel.Content = $"Saldo: {Balance:C}";
            }
            else
            {
                ErrorLabel.Content = "Nieprawidłowy PIN.";
            }
        }

        private void CheckBalanceButton_Click(object sender, RoutedEventArgs e)
        {
            MessageLabel.Content = $"Aktualne saldo: {Balance:C}";
        }

        private void WithdrawButton_Click(object sender, RoutedEventArgs e)
        {
            MainPanel.Visibility = Visibility.Collapsed;
            WithdrawPanel.Visibility = Visibility.Visible;
            WithdrawErrorLabel.Content = "";
            WithdrawAmountBox.Text = "";
        }

        private void ConfirmWithdrawButton_Click(object sender, RoutedEventArgs e)
        {
            if (decimal.TryParse(WithdrawAmountBox.Text, out decimal amount) && amount > 0)
            {
                if (amount <= Balance)
                {
                    Balance -= amount;
                    MessageLabel.Content = $"Wypłacono {amount:C}. Nowe saldo: {Balance:C}";
                    WithdrawPanel.Visibility = Visibility.Collapsed;
                    MainPanel.Visibility = Visibility.Visible;
                }
                else
                {
                    WithdrawErrorLabel.Content = "Niewystarczające środki na koncie.";
                }
            }
            else
            {
                WithdrawErrorLabel.Content = "Nieprawidłowa kwota.";
            }
        }

        private void CancelWithdrawButton_Click(object sender, RoutedEventArgs e)
        {
            WithdrawPanel.Visibility = Visibility.Collapsed;
            MainPanel.Visibility = Visibility.Visible;
        }

        private void DepositButton_Click(object sender, RoutedEventArgs e)
        {
            MainPanel.Visibility = Visibility.Collapsed;
            DepositPanel.Visibility = Visibility.Visible;
            DepositErrorLabel.Content = "";
            DepositAmountBox.Text = "";
        }

        private void ConfirmDepositButton_Click(object sender, RoutedEventArgs e)
        {
            if (decimal.TryParse(DepositAmountBox.Text, out decimal amount) && amount > 0)
            {
                Balance += amount;
                MessageLabel.Content = $"Wpłacono {amount:C}. Nowe saldo: {Balance:C}";
                DepositPanel.Visibility = Visibility.Collapsed;
                MainPanel.Visibility = Visibility.Visible;
            }
            else
            {
                DepositErrorLabel.Content = "Nieprawidłowa kwota.";
            }
        }

        private void CancelDepositButton_Click(object sender, RoutedEventArgs e)
        {
            DepositPanel.Visibility = Visibility.Collapsed;
            MainPanel.Visibility = Visibility.Visible;
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            MainPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
            PinBox.Password = "";
            ErrorLabel.Content = "";
            MessageLabel.Content = "";
        }
    }
}