using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using MatteShop.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MatteShop.Views
{
    public partial class AdminPanel : Window
    {
        public AdminPanel()
        {
            InitializeComponent();

            ExitButton.Click += OnExitClick;
            UsersButton.Click += (s, e) => LoadUsers();
            AddEmployeeButton.Click += (s, e) => LoadAddEmployeeForm();

            LoadUsers();
        }

        // ========== ЗАГРУЗКА СПИСКА ПОЛЬЗОВАТЕЛЕЙ ==========
        private async void LoadUsers()
        {
            try
            {
                ContentPanel.Children.Clear();

                using var db = new AppDbContext();

                // Получаем пользователей, исключая текущего администратора
                var currentUserId = App.CurrentUser != null ? App.CurrentUser.Id : 0;
                var users = await db.Users
                    .Include(u => u.Role)
                    .Where(u => u.Id != currentUserId)
                    .OrderBy(u => u.Id)
                    .ToListAsync();

                // Заголовок
                ContentPanel.Children.Add(new TextBlock
                {
                    Text = "УПРАВЛЕНИЕ ПОЛЬЗОВАТЕЛЯМИ",
                    FontSize = 20,
                    FontWeight = Avalonia.Media.FontWeight.Bold,
                    Foreground = Avalonia.Media.Brush.Parse("#2C3E50"),
                    Margin = new Avalonia.Thickness(0, 0, 0, 5)
                });

                ContentPanel.Children.Add(new TextBlock
                {
                    Text = "Нажмите на карточку пользователя для редактирования",
                    Foreground = Avalonia.Media.Brushes.Gray,
                    FontSize = 12,
                    Margin = new Avalonia.Thickness(0, 0, 0, 20)
                });

                if (users.Count == 0)
                {
                    ContentPanel.Children.Add(new TextBlock
                    {
                        Text = "Нет других пользователей в системе",
                        Foreground = Avalonia.Media.Brushes.Gray,
                        Margin = new Avalonia.Thickness(0, 20, 0, 0)
                    });
                    return;
                }

                // Подсказка с количеством
                ContentPanel.Children.Add(new TextBlock
                {
                    Text = $"Всего пользователей: {users.Count}",
                    Foreground = Avalonia.Media.Brushes.Gray,
                    FontSize = 12,
                    Margin = new Avalonia.Thickness(0, 0, 0, 15)
                });

                // Создаем WrapPanel для карточек
                var wrapPanel = new WrapPanel
                {
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left,
                    Margin = new Avalonia.Thickness(0, 0, 0, 10)
                };

                foreach (var user in users)
                {
                    string roleName = user.Role != null ? user.Role.Name : "client";
                    string roleDisplay = roleName == "client" ? "Клиент" :
                                       (roleName == "master" ? "Мастер" :
                                       (roleName == "moderator" ? "Модератор" : "Админ"));

                    string roleIcon = roleName == "client" ? "👤" :
                                     (roleName == "master" ? "🔧" :
                                     (roleName == "moderator" ? "⚙️" : "👑"));

                    string roleColor = roleName == "client" ? "#4CAF50" :
                                      (roleName == "master" ? "#2196F3" :
                                      (roleName == "moderator" ? "#FF9800" : "#9C27B0"));

                    // Карточка пользователя
                    var card = new Border
                    {
                        Width = 280,
                        Background = Avalonia.Media.Brushes.White,
                        BorderBrush = Avalonia.Media.Brush.Parse("#E0E0E0"),
                        BorderThickness = new Avalonia.Thickness(1),
                        CornerRadius = new Avalonia.CornerRadius(12),
                        Margin = new Avalonia.Thickness(0, 0, 15, 15),
                        Padding = new Avalonia.Thickness(15),
                        Tag = user,
                        Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand)
                    };

                    // Обработчик клика
                    card.PointerPressed += (s, ev) => OnEditUserClick(user);

                    var stack = new StackPanel();

                    // Аватар и имя
                    var headerPanel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };

                    var avatar = new Border
                    {
                        Width = 40,
                        Height = 40,
                        Background = Avalonia.Media.Brush.Parse(roleColor),
                        CornerRadius = new Avalonia.CornerRadius(20),
                        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                        VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
                    };
                    avatar.Child = new TextBlock
                    {
                        Text = roleIcon,
                        FontSize = 20,
                        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                        VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
                    };
                    headerPanel.Children.Add(avatar);

                    var namePanel = new StackPanel();
                    namePanel.Children.Add(new TextBlock
                    {
                        Text = user.FullName,
                        FontSize = 16,
                        FontWeight = Avalonia.Media.FontWeight.Bold,
                        Foreground = Avalonia.Media.Brush.Parse("#2C3E50")
                    });
                    namePanel.Children.Add(new TextBlock
                    {
                        Text = roleDisplay,
                        FontSize = 12,
                        Foreground = Avalonia.Media.Brush.Parse(roleColor)
                    });
                    headerPanel.Children.Add(namePanel);

                    stack.Children.Add(headerPanel);

                    // Разделитель
                    stack.Children.Add(new Separator
                    {
                        Margin = new Avalonia.Thickness(0, 10, 0, 10),
                        Background = Avalonia.Media.Brush.Parse("#EEEEEE")
                    });

                    // Email
                    var emailPanel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
                    emailPanel.Children.Add(new TextBlock { Text = "📧", FontSize = 12 });
                    emailPanel.Children.Add(new TextBlock
                    {
                        Text = user.Email,
                        Foreground = Avalonia.Media.Brushes.Gray,
                        FontSize = 12,
                        TextWrapping = Avalonia.Media.TextWrapping.Wrap
                    });
                    stack.Children.Add(emailPanel);

                    // Баланс
                    var balancePanel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Avalonia.Thickness(0, 8, 0, 0) };
                    balancePanel.Children.Add(new TextBlock { Text = "💰", FontSize = 12 });
                    balancePanel.Children.Add(new TextBlock
                    {
                        Text = $"{user.Balance:N0} ₽",
                        Foreground = Avalonia.Media.Brush.Parse("#4CAF50"),
                        FontWeight = Avalonia.Media.FontWeight.Bold,
                        FontSize = 14
                    });
                    stack.Children.Add(balancePanel);

                    // ID (маленький)
                    stack.Children.Add(new TextBlock
                    {
                        Text = $"ID: {user.Id}",
                        Foreground = Avalonia.Media.Brushes.Gray,
                        FontSize = 10,
                        Margin = new Avalonia.Thickness(0, 5, 0, 0)
                    });

                    card.Child = stack;
                    wrapPanel.Children.Add(card);
                }

                ContentPanel.Children.Add(wrapPanel);
            }
            catch (Exception ex)
            {
                ContentPanel.Children.Clear();
                ContentPanel.Children.Add(new TextBlock
                {
                    Text = $"Ошибка: {ex.Message}",
                    Foreground = Avalonia.Media.Brushes.Red,
                    Margin = new Avalonia.Thickness(0, 20, 0, 0)
                });
            }
        }

        // ========== РЕДАКТИРОВАНИЕ ПОЛЬЗОВАТЕЛЯ ==========
        private async void OnEditUserClick(User user)
        {
            if (user == null) return;

            string roleName = user.Role != null ? user.Role.Name : "client";
            string roleColor = roleName == "client" ? "#4CAF50" :
                              (roleName == "master" ? "#2196F3" :
                              (roleName == "moderator" ? "#FF9800" : "#9C27B0"));
            string roleIcon = roleName == "client" ? "👤" :
                             (roleName == "master" ? "🔧" :
                             (roleName == "moderator" ? "⚙️" : "👑"));

            var dialog = new Window
            {
                Title = $"Редактирование: {user.FullName}",
                Width = 450,
                Height = 520,
                CanResize = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var mainStack = new StackPanel { Margin = new Avalonia.Thickness(20) };

            // Заголовок с аватаром
            var headerPanel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 15, Margin = new Avalonia.Thickness(0, 0, 0, 20) };

            var avatar = new Border
            {
                Width = 50,
                Height = 50,
                Background = Avalonia.Media.Brush.Parse(roleColor),
                CornerRadius = new Avalonia.CornerRadius(25)
            };
            avatar.Child = new TextBlock
            {
                Text = roleIcon,
                FontSize = 24,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
            };
            headerPanel.Children.Add(avatar);

            headerPanel.Children.Add(new TextBlock
            {
                Text = "Редактирование пользователя",
                FontSize = 18,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Foreground = Avalonia.Media.Brush.Parse("#2C3E50"),
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
            });

            mainStack.Children.Add(headerPanel);

            // ФИО
            mainStack.Children.Add(new TextBlock { Text = "ФИО:", FontWeight = Avalonia.Media.FontWeight.Bold, Margin = new Avalonia.Thickness(0, 0, 0, 5) });
            var nameBox = new TextBox { Text = user.FullName, Margin = new Avalonia.Thickness(0, 0, 0, 15) };
            mainStack.Children.Add(nameBox);

            // Email
            mainStack.Children.Add(new TextBlock { Text = "Email:", FontWeight = Avalonia.Media.FontWeight.Bold, Margin = new Avalonia.Thickness(0, 0, 0, 5) });
            var emailBox = new TextBox { Text = user.Email, Margin = new Avalonia.Thickness(0, 0, 0, 15) };
            mainStack.Children.Add(emailBox);

            // Роль
            mainStack.Children.Add(new TextBlock { Text = "Роль:", FontWeight = Avalonia.Media.FontWeight.Bold, Margin = new Avalonia.Thickness(0, 0, 0, 5) });
            var roleCombo = new ComboBox { Margin = new Avalonia.Thickness(0, 0, 0, 15) };
            roleCombo.Items.Add("Клиент");
            roleCombo.Items.Add("Мастер");
            roleCombo.Items.Add("Модератор");
            roleCombo.Items.Add("Администратор");

            int roleIndex = user.RoleId - 1;
            if (roleIndex < 0) roleIndex = 0;
            roleCombo.SelectedIndex = roleIndex;
            mainStack.Children.Add(roleCombo);

            // Баланс
            mainStack.Children.Add(new TextBlock { Text = "Баланс (₽):", FontWeight = Avalonia.Media.FontWeight.Bold, Margin = new Avalonia.Thickness(0, 0, 0, 5) });
            var balanceBox = new TextBox { Text = user.Balance.ToString(), Margin = new Avalonia.Thickness(0, 0, 0, 20) };
            mainStack.Children.Add(balanceBox);

            var saveBtn = new Button
            {
                Content = "Сохранить изменения",
                Background = Avalonia.Media.Brush.Parse("#4CAF50"),
                Foreground = Avalonia.Media.Brushes.White,
                Padding = new Avalonia.Thickness(15, 10),
                CornerRadius = new Avalonia.CornerRadius(8),
                Margin = new Avalonia.Thickness(0, 10, 0, 0)
            };

            var statusText = new TextBlock { Foreground = Avalonia.Media.Brushes.Gray, Margin = new Avalonia.Thickness(0, 10, 0, 0) };

            saveBtn.Click += async (s, ev) =>
            {
                using var db = new AppDbContext();
                var userToUpdate = await db.Users.FindAsync(user.Id);
                if (userToUpdate != null)
                {
                    userToUpdate.FullName = nameBox.Text;
                    userToUpdate.Email = emailBox.Text;
                    userToUpdate.RoleId = roleCombo.SelectedIndex + 1;
                    if (decimal.TryParse(balanceBox.Text, out decimal newBalance))
                    {
                        userToUpdate.Balance = newBalance;
                    }
                    await db.SaveChangesAsync();

                    statusText.Text = "Пользователь обновлен!";
                    statusText.Foreground = Avalonia.Media.Brushes.Green;
                    await Task.Delay(1000);
                    dialog.Close();
                    LoadUsers();
                }
            };

            mainStack.Children.Add(saveBtn);
            mainStack.Children.Add(statusText);

            dialog.Content = mainStack;
            await dialog.ShowDialog(this);
        }

        // ========== ФОРМА ДОБАВЛЕНИЯ СОТРУДНИКА ==========
        private void LoadAddEmployeeForm()
        {
            ContentPanel.Children.Clear();

            var stack = new StackPanel();

            stack.Children.Add(new TextBlock
            {
                Text = "ДОБАВЛЕНИЕ СОТРУДНИКА",
                FontSize = 20,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Foreground = Avalonia.Media.Brush.Parse("#2C3E50"),
                Margin = new Avalonia.Thickness(0, 0, 0, 10)
            });

            stack.Children.Add(new TextBlock
            {
                Text = "Заполните все поля для добавления нового сотрудника",
                Foreground = Avalonia.Media.Brushes.Gray,
                FontSize = 12,
                Margin = new Avalonia.Thickness(0, 0, 0, 25)
            });

            // Карточка формы
            var formCard = new Border
            {
                Background = Avalonia.Media.Brushes.White,
                BorderBrush = Avalonia.Media.Brush.Parse("#E0E0E0"),
                BorderThickness = new Avalonia.Thickness(1),
                CornerRadius = new Avalonia.CornerRadius(12),
                Padding = new Avalonia.Thickness(20),
                Margin = new Avalonia.Thickness(0, 0, 0, 20)
            };

            var formStack = new StackPanel();

            // ФИО
            formStack.Children.Add(new TextBlock { Text = "ФИО:", FontWeight = Avalonia.Media.FontWeight.Bold, Margin = new Avalonia.Thickness(0, 0, 0, 5) });
            var nameBox = new TextBox { Margin = new Avalonia.Thickness(0, 0, 0, 15), PlaceholderText = "Иванов Иван Иванович" };
            formStack.Children.Add(nameBox);

            // Email
            formStack.Children.Add(new TextBlock { Text = "Email:", FontWeight = Avalonia.Media.FontWeight.Bold, Margin = new Avalonia.Thickness(0, 0, 0, 5) });
            var emailBox = new TextBox { Margin = new Avalonia.Thickness(0, 0, 0, 15), PlaceholderText = "employee@matie.ru" };
            formStack.Children.Add(emailBox);

            // Пароль
            formStack.Children.Add(new TextBlock { Text = "Пароль:", FontWeight = Avalonia.Media.FontWeight.Bold, Margin = new Avalonia.Thickness(0, 0, 0, 5) });
            var passwordBox = new TextBox { Margin = new Avalonia.Thickness(0, 0, 0, 15), PlaceholderText = "минимум 4 символа" };
            formStack.Children.Add(passwordBox);

            // Роль
            formStack.Children.Add(new TextBlock { Text = "Роль:", FontWeight = Avalonia.Media.FontWeight.Bold, Margin = new Avalonia.Thickness(0, 0, 0, 5) });
            var roleCombo = new ComboBox { Margin = new Avalonia.Thickness(0, 0, 0, 20) };
            roleCombo.Items.Add("Мастер");
            roleCombo.Items.Add("Модератор");
            roleCombo.SelectedIndex = 0;
            formStack.Children.Add(roleCombo);

            formCard.Child = formStack;
            stack.Children.Add(formCard);

            var addBtn = new Button
            {
                Content = "Добавить сотрудника",
                Background = Avalonia.Media.Brush.Parse("#4CAF50"),
                Foreground = Avalonia.Media.Brushes.White,
                Padding = new Avalonia.Thickness(20, 12),
                CornerRadius = new Avalonia.CornerRadius(8),
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left,
                Margin = new Avalonia.Thickness(0, 0, 0, 15)
            };

            var statusText = new TextBlock { Foreground = Avalonia.Media.Brushes.Gray, Margin = new Avalonia.Thickness(0, 10, 0, 0) };

            addBtn.Click += async (s, ev) =>
            {
                var fullName = nameBox.Text != null ? nameBox.Text.Trim() : "";
                var email = emailBox.Text != null ? emailBox.Text.Trim() : "";
                var password = passwordBox.Text != null ? passwordBox.Text.Trim() : "";

                if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    statusText.Text = "Заполните все поля";
                    statusText.Foreground = Avalonia.Media.Brushes.Red;
                    return;
                }

                if (password.Length < 4)
                {
                    statusText.Text = "Пароль должен быть не менее 4 символов";
                    statusText.Foreground = Avalonia.Media.Brushes.Red;
                    return;
                }

                using var db = new AppDbContext();

                if (await db.Users.AnyAsync(u => u.Email == email))
                {
                    statusText.Text = "Пользователь с таким email уже существует";
                    statusText.Foreground = Avalonia.Media.Brushes.Red;
                    return;
                }

                int roleId = roleCombo.SelectedIndex == 0 ? 2 : 3;
                string roleName = roleId == 2 ? "Мастер" : "Модератор";

                var newUser = new User
                {
                    Email = email,
                    PasswordHash = password,
                    FullName = fullName,
                    RoleId = roleId,
                    Balance = 0,
                    CreatedAt = DateTime.Now
                };

                db.Users.Add(newUser);
                await db.SaveChangesAsync();

                if (roleId == 2)
                {
                    var master = new Master
                    {
                        UserId = newUser.Id,
                        QualificationLevel = 1,
                        CreatedAt = DateTime.Now
                    };
                    db.Masters.Add(master);
                    await db.SaveChangesAsync();
                }

                statusText.Text = $"Сотрудник {roleName} успешно добавлен!";
                statusText.Foreground = Avalonia.Media.Brushes.Green;

                nameBox.Text = "";
                emailBox.Text = "";
                passwordBox.Text = "";

                await Task.Delay(1500);
                statusText.Text = "";
            };

            stack.Children.Add(addBtn);
            stack.Children.Add(statusText);

            ContentPanel.Children.Add(stack);
        }

        private void OnExitClick(object? sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}