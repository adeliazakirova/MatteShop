using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using MatteShop.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MatteShop.Views
{
    public partial class MainWindow : Window
    {
        private TextBox? _emailTextBox;
        private TextBox? _passwordTextBox;
        private Button? _loginButton;
        private Button? _registerButton;
        private TextBlock? _errorTextBlock;

        public MainWindow()
        {
            InitializeComponent();
            LoadControls();
            AttachEvents();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private void LoadControls()
        {
            _emailTextBox = this.FindControl<TextBox>("EmailTextBox");
            _passwordTextBox = this.FindControl<TextBox>("PasswordTextBox");
            _loginButton = this.FindControl<Button>("LoginButton");
            _registerButton = this.FindControl<Button>("RegisterButton");
            _errorTextBlock = this.FindControl<TextBlock>("ErrorTextBlock");
        }

        private void AttachEvents()
        {
            if (_loginButton != null) _loginButton.Click += OnLoginClick;
            if (_registerButton != null) _registerButton.Click += OnRegisterClick;
        }

        private async void OnLoginClick(object? sender, RoutedEventArgs e)
        {
            var email = _emailTextBox?.Text?.Trim();
            var password = _passwordTextBox?.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                if (_errorTextBlock != null)
                {
                    _errorTextBlock.Text = "Заполните все поля";
                    _errorTextBlock.IsVisible = true;
                }
                return;
            }

            try
            {
                using var db = new AppDbContext();
                var user = await db.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Email == email && u.PasswordHash == password);

                if (user != null)
                {
                    App.CurrentUser = user;

                    Window? panel = null;

                    // Определяем роль по RoleId
                    switch (user.RoleId)
                    {
                        case 1: // client
                            panel = new ClientPanel();
                            break;
                        case 2: // master
                            panel = new MasterPanel();
                            break;
                        case 3: // moderator
                            panel = new ModeratorPanel();
                            break;
                        case 4: // admin
                            panel = new AdminPanel();
                            break;
                        default:
                            panel = new ClientPanel();
                            break;
                    }

                    if (panel != null)
                    {
                        panel.Show();
                        this.Close();
                    }
                }
                else
                {
                    if (_errorTextBlock != null)
                    {
                        _errorTextBlock.Text = "Неверный email или пароль";
                        _errorTextBlock.IsVisible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                if (_errorTextBlock != null)
                {
                    _errorTextBlock.Text = $"Ошибка: {ex.Message}";
                    _errorTextBlock.IsVisible = true;
                }
            }
        }

        private void OnRegisterClick(object? sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.ShowDialog(this);
        }
    }
}