using Avalonia.Controls;
using Avalonia.Interactivity;
using MatteShop.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MatteShop.Views
{
    public partial class RegisterWindow : Window
    {
        private TextBox? _fullNameTextBox;
        private TextBox? _emailTextBox;
        private TextBox? _passwordTextBox;
        private TextBox? _confirmPasswordTextBox;
        private Button? _registerButton;
        private Button? _cancelButton;
        private TextBlock? _errorTextBlock;

        public RegisterWindow()
        {
            InitializeComponent();

            _fullNameTextBox = this.FindControl<TextBox>("FullNameTextBox");
            _emailTextBox = this.FindControl<TextBox>("EmailTextBox");
            _passwordTextBox = this.FindControl<TextBox>("PasswordTextBox");
            _confirmPasswordTextBox = this.FindControl<TextBox>("ConfirmPasswordTextBox");
            _registerButton = this.FindControl<Button>("RegisterButton");
            _cancelButton = this.FindControl<Button>("CancelButton");
            _errorTextBlock = this.FindControl<TextBlock>("ErrorTextBlock");

            if (_registerButton != null) _registerButton.Click += OnRegisterClick;
            if (_cancelButton != null) _cancelButton.Click += OnCancelClick;
        }

        private async void OnRegisterClick(object? sender, RoutedEventArgs e)
        {
            var fullName = _fullNameTextBox?.Text?.Trim();
            var email = _emailTextBox?.Text?.Trim();
            var password = _passwordTextBox?.Text;
            var confirmPassword = _confirmPasswordTextBox?.Text;

            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Заполните все поля");
                return;
            }

            if (password != confirmPassword)
            {
                ShowError("Пароли не совпадают");
                return;
            }

            if (password.Length < 4)
            {
                ShowError("Пароль должен быть не менее 4 символов");
                return;
            }

            try
            {
                using var db = new AppDbContext();

                if (await db.Users.AnyAsync(u => u.Email == email))
                {
                    ShowError("Пользователь с таким email уже существует");
                    return;
                }

                var newUser = new User
                {
                    Email = email,
                    PasswordHash = password,
                    FullName = fullName,
                    RoleId = 1,
                    Balance = 0,
                    CreatedAt = DateTime.Now
                };

                db.Users.Add(newUser);
                await db.SaveChangesAsync();

                ShowSuccess("Регистрация успешна!");
                await Task.Delay(1500);
                this.Close();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка: {ex.Message}");
            }
        }

        private void OnCancelClick(object? sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ShowError(string message)
        {
            if (_errorTextBlock != null)
            {
                _errorTextBlock.Text = message;
                _errorTextBlock.Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.Red);
                _errorTextBlock.IsVisible = true;
            }
        }

        private void ShowSuccess(string message)
        {
            if (_errorTextBlock != null)
            {
                _errorTextBlock.Text = message;
                _errorTextBlock.Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.Green);
                _errorTextBlock.IsVisible = true;
            }
        }
    }
}