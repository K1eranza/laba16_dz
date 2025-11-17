using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using System.Xml.Linq;

namespace laba16_dz
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void AgeValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите имя", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAge.Text))
            {
                MessageBox.Show("Введите возраст", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                txtAge.Focus();
                return;
            }

            if (!int.TryParse(txtAge.Text, out int age) || age < 1 || age > 120)
            {
                MessageBox.Show("Введите корректный возраст (1-120)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                txtAge.Focus();
                return;
            }

            if (txtPassword.Password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                txtPassword.Focus();
                return;
            }

            MessageBox.Show($"Регистрация успешна!\nИмя: {txtName.Text}\nВозраст: {age}",
                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            ClearFields();
        }

        private void ClearFields()
        {
            txtName.Text = "";
            txtAge.Text = "";
            txtPassword.Password = "";
            txtName.Focus();
        }
    }
}