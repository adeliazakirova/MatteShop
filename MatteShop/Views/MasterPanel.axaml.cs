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
    public partial class MasterPanel : Window
    {
        private int _masterId;
        private int _currentLevel;
        private bool _hasPendingRequest; // Флаг наличия активной заявки

        public MasterPanel()
        {
            InitializeComponent();

            LoadData();

            ExitButton.Click += OnExitClick;
            ClientsButton.Click += (s, e) => LoadClients();
            ServicesButton.Click += (s, e) => LoadServices();
            QualificationButton.Click += (s, e) => LoadQualification();
        }

        private async void LoadData()
        {
            if (App.CurrentUser == null) return;

            using var db = new AppDbContext();
            var master = await db.Masters.FirstOrDefaultAsync(m => m.UserId == App.CurrentUser.Id);
            if (master != null)
            {
                _masterId = master.UserId;
                _currentLevel = master.QualificationLevel ?? 1;
            }

            // Проверяем наличие активной заявки
            var pendingRequest = await db.QualificationRequests
                .FirstOrDefaultAsync(q => q.MasterId == _masterId && q.Status == "pending");
            _hasPendingRequest = pendingRequest != null;

            await LoadClients();
        }

        private async Task LoadClients()
        {
            ContentPanel.Children.Clear();

            using var db = new AppDbContext();
            var appointments = await db.Appointments
                .Where(a => a.MasterId == _masterId && a.Status == "scheduled")
                .Include(a => a.Client)
                .Include(a => a.Service)
                .OrderBy(a => a.AppointmentTime)
                .ToListAsync();

            if (appointments.Count == 0)
            {
                ContentPanel.Children.Add(new TextBlock
                {
                    Text = "Нет записей от клиентов",
                    Foreground = Avalonia.Media.Brushes.Gray,
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                    Margin = new Avalonia.Thickness(0, 20, 0, 0)
                });
                return;
            }

            foreach (var apt in appointments)
            {
                var border = new Border
                {
                    BorderBrush = Avalonia.Media.Brushes.LightGray,
                    BorderThickness = new Avalonia.Thickness(1),
                    CornerRadius = new Avalonia.CornerRadius(8),
                    Padding = new Avalonia.Thickness(12),
                    Margin = new Avalonia.Thickness(0, 0, 0, 10)
                };

                var stack = new StackPanel();
                stack.Children.Add(new TextBlock
                {
                    Text = $"👤 {apt.Client.FullName}",
                    FontWeight = Avalonia.Media.FontWeight.Bold,
                    FontSize = 14
                });
                stack.Children.Add(new TextBlock
                {
                    Text = $"Услуга: {apt.Service.Name}",
                    Foreground = Avalonia.Media.Brushes.Gray
                });
                stack.Children.Add(new TextBlock
                {
                    Text = $"Время: {apt.AppointmentTime:dd.MM.yyyy HH:mm}",
                    Foreground = Avalonia.Media.Brushes.Gray
                });
                stack.Children.Add(new TextBlock
                {
                    Text = $"Очередь: {apt.QueueNumber}",
                    Foreground = Avalonia.Media.Brushes.Orange,
                    FontWeight = Avalonia.Media.FontWeight.Bold
                });

                border.Child = stack;
                ContentPanel.Children.Add(border);
            }
        }

        private async Task LoadServices()
        {
            ContentPanel.Children.Clear();

            using var db = new AppDbContext();
            var masterServices = await db.MasterServices
                .Where(ms => ms.MasterId == _masterId)
                .Include(ms => ms.Service)
                .ToListAsync();

            if (masterServices.Count == 0)
            {
                ContentPanel.Children.Add(new TextBlock
                {
                    Text = "Нет привязанных услуг",
                    Foreground = Avalonia.Media.Brushes.Gray,
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                    Margin = new Avalonia.Thickness(0, 20, 0, 0)
                });
                return;
            }

            foreach (var ms in masterServices)
            {
                var border = new Border
                {
                    BorderBrush = Avalonia.Media.Brushes.LightGray,
                    BorderThickness = new Avalonia.Thickness(1),
                    CornerRadius = new Avalonia.CornerRadius(8),
                    Padding = new Avalonia.Thickness(12),
                    Margin = new Avalonia.Thickness(0, 0, 0, 10)
                };

                var stack = new StackPanel();
                stack.Children.Add(new TextBlock
                {
                    Text = $"📋 {ms.Service.Name}",
                    FontWeight = Avalonia.Media.FontWeight.Bold,
                    FontSize = 14
                });
                stack.Children.Add(new TextBlock
                {
                    Text = ms.Service.Description ?? "Нет описания",
                    Foreground = Avalonia.Media.Brushes.Gray,
                    TextWrapping = Avalonia.Media.TextWrapping.Wrap
                });

                var priceStack = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 15, Margin = new Avalonia.Thickness(0, 5, 0, 0) };
                priceStack.Children.Add(new TextBlock
                {
                    Text = $"⏱ {ms.Service.DurationMinutes} мин",
                    Foreground = Avalonia.Media.Brushes.Orange
                });
                priceStack.Children.Add(new TextBlock
                {
                    Text = $"💰 {ms.Service.Price:N0} ₽",
                    Foreground = Avalonia.Media.Brushes.Green,
                    FontWeight = Avalonia.Media.FontWeight.Bold
                });
                stack.Children.Add(priceStack);

                border.Child = stack;
                ContentPanel.Children.Add(border);
            }
        }

        private async Task LoadQualification()
        {
            ContentPanel.Children.Clear();

            using var db = new AppDbContext();

            // Обновляем статус заявки из БД
            var pendingRequest = await db.QualificationRequests
                .FirstOrDefaultAsync(q => q.MasterId == _masterId && q.Status == "pending");
            _hasPendingRequest = pendingRequest != null;

            string levelName = _currentLevel == 1 ? "Junior" : (_currentLevel == 2 ? "Middle" : "Senior");

            var stack = new StackPanel();

            // Заголовок
            stack.Children.Add(new TextBlock
            {
                Text = "Повышение квалификации",
                FontSize = 18,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 20)
            });

            // Карточка с текущим уровнем
            var levelCard = new Border
            {
                Background = Avalonia.Media.Brushes.LightGray,
                CornerRadius = new Avalonia.CornerRadius(10),
                Padding = new Avalonia.Thickness(15),
                Margin = new Avalonia.Thickness(0, 0, 0, 20)
            };
            var levelStack = new StackPanel();
            levelStack.Children.Add(new TextBlock
            {
                Text = "Текущий уровень",
                Foreground = Avalonia.Media.Brushes.Gray,
                FontSize = 12
            });
            levelStack.Children.Add(new TextBlock
            {
                Text = levelName,
                FontSize = 24,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Foreground = _currentLevel == 1 ? Avalonia.Media.Brush.Parse("#4CAF50") : (_currentLevel == 2 ? Avalonia.Media.Brush.Parse("#2196F3") : Avalonia.Media.Brush.Parse("#FF9800"))
            });
            levelCard.Child = levelStack;
            stack.Children.Add(levelCard);

            if (_currentLevel >= 3)
            {
                var maxCard = new Border
                {
                    Background = Avalonia.Media.Brushes.LightGreen,
                    CornerRadius = new Avalonia.CornerRadius(10),
                    Padding = new Avalonia.Thickness(15),
                    Margin = new Avalonia.Thickness(0, 10, 0, 0)
                };
                maxCard.Child = new TextBlock
                {
                    Text = "✅ Вы достигли максимального уровня квалификации!",
                    Foreground = Avalonia.Media.Brushes.Green,
                    FontWeight = Avalonia.Media.FontWeight.Bold,
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
                };
                stack.Children.Add(maxCard);
            }
            else if (_hasPendingRequest)
            {
                // Если есть активная заявка - показываем статус "На рассмотрении"
                var pendingCard = new Border
                {
                    Background = Avalonia.Media.Brushes.LightYellow,
                    CornerRadius = new Avalonia.CornerRadius(10),
                    Padding = new Avalonia.Thickness(15),
                    Margin = new Avalonia.Thickness(0, 10, 0, 0)
                };
                var pendingStack = new StackPanel();
                pendingStack.Children.Add(new TextBlock
                {
                    Text = "⏳ Заявка на рассмотрении",
                    FontSize = 16,
                    FontWeight = Avalonia.Media.FontWeight.Bold,
                    Foreground = Avalonia.Media.Brushes.Orange,
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
                });
                pendingStack.Children.Add(new TextBlock
                {
                    Text = "Модератор рассмотрит вашу заявку в ближайшее время",
                    Foreground = Avalonia.Media.Brushes.Gray,
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                    Margin = new Avalonia.Thickness(0, 5, 0, 0)
                });
                pendingCard.Child = pendingStack;
                stack.Children.Add(pendingCard);
            }
            else
            {
                // Нет активной заявки - показываем кнопку отправки
                string nextLevel = _currentLevel == 1 ? "Middle" : "Senior";
                string nextLevelText = _currentLevel == 1 ? "Средний (Middle)" : "Высокий (Senior)";

                var requestCard = new Border
                {
                    Background = Avalonia.Media.Brushes.White,
                    BorderBrush = Avalonia.Media.Brushes.LightGray,
                    BorderThickness = new Avalonia.Thickness(1),
                    CornerRadius = new Avalonia.CornerRadius(10),
                    Padding = new Avalonia.Thickness(15),
                    Margin = new Avalonia.Thickness(0, 10, 0, 0)
                };

                var requestStack = new StackPanel();
                requestStack.Children.Add(new TextBlock
                {
                    Text = $"Запросить повышение до {nextLevelText}",
                    FontSize = 14,
                    FontWeight = Avalonia.Media.FontWeight.Bold,
                    Margin = new Avalonia.Thickness(0, 0, 0, 10)
                });

                var requestBtn = new Button
                {
                    Content = $"Отправить заявку на {nextLevel}",
                    Background = Avalonia.Media.Brushes.Green,
                    Foreground = Avalonia.Media.Brushes.White,
                    Padding = new Avalonia.Thickness(15, 10),
                    CornerRadius = new Avalonia.CornerRadius(8),
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left
                };

                var resultText = new TextBlock
                {
                    Foreground = Avalonia.Media.Brushes.Gray,
                    Margin = new Avalonia.Thickness(0, 10, 0, 0)
                };

                requestBtn.Click += async (s, ev) =>
                {
                    using var db2 = new AppDbContext();

                    // Проверяем еще раз
                    var existing = await db2.QualificationRequests
                        .FirstOrDefaultAsync(q => q.MasterId == _masterId && q.Status == "pending");

                    if (existing != null)
                    {
                        resultText.Text = "У вас уже есть активная заявка!";
                        resultText.Foreground = Avalonia.Media.Brushes.Orange;
                        return;
                    }

                    int newLevel = _currentLevel + 1;
                    string newLevelName = newLevel == 2 ? "Middle" : "Senior";

                    var request = new QualificationRequest
                    {
                        MasterId = _masterId,
                        RequestedLevel = newLevel,
                        Status = "pending",
                        CreatedAt = DateTime.Now
                    };

                    db2.QualificationRequests.Add(request);
                    await db2.SaveChangesAsync();

                    resultText.Text = $"✅ Заявка на {newLevelName} отправлена! Ожидайте рассмотрения модератором.";
                    resultText.Foreground = Avalonia.Media.Brushes.Green;
                    requestBtn.IsEnabled = false;
                    _hasPendingRequest = true;
                };

                requestStack.Children.Add(requestBtn);
                requestStack.Children.Add(resultText);
                requestCard.Child = requestStack;
                stack.Children.Add(requestCard);
            }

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