using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using MatteShop.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MatteShop.Views
{
    public partial class ClientPanel : Window
    {
        private List<Service> _allServices = new();
        private List<Service> _filteredServices = new();
        private int _currentPage = 1;
        private int _pageSize = 3;

        public ClientPanel()
        {
            InitializeComponent();

            LoadData();

            TopUpButton.Click += OnTopUpClick;
            LogoutButton.Click += OnLogoutClick;
            ServicesNavBtn.Click += (s, e) => ShowPanel("services");
            AppointmentsNavBtn.Click += (s, e) => ShowPanel("appointments");
            ReviewsNavBtn.Click += (s, e) => ShowPanel("reviews");

            PrevBtn.Click += OnPrevClick;
            NextBtn.Click += OnNextClick;
        }

        private async void LoadData()
        {
            await LoadBalance();
            await LoadServices();
            await LoadAppointments();
            await LoadReviews();
        }

        private async Task LoadBalance()
        {
            if (App.CurrentUser == null) return;

            using var db = new AppDbContext();
            var user = await db.Users.FindAsync(App.CurrentUser.Id);
            if (user != null)
            {
                BalanceTextBlock.Text = $"{user.Balance:N0} ₽";
                App.CurrentUser.Balance = user.Balance;
            }
        }

        private async Task LoadServices()
        {
            using var db = new AppDbContext();
            _allServices = await db.Services.Include(s => s.Collection).ToListAsync();
            _filteredServices = _allServices;
            _currentPage = 1;
            UpdatePagination();
        }

        private void UpdatePagination()
        {
            var totalItems = _filteredServices.Count;
            var totalPages = (int)Math.Ceiling((double)totalItems / _pageSize);
            totalPages = totalPages == 0 ? 1 : totalPages;

            PageInfoText.Text = $"Страница {_currentPage} из {totalPages}";

            PrevBtn.IsEnabled = _currentPage > 1;
            NextBtn.IsEnabled = _currentPage < totalPages;

            var itemsToShow = _filteredServices.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();
            DisplayServices(itemsToShow);
        }

        private void DisplayServices(List<Service> services)
        {
            ServicesContainer.Children.Clear();

            foreach (var service in services)
            {
                var card = new Border
                {
                    BorderBrush = Avalonia.Media.Brushes.LightGray,
                    BorderThickness = new Avalonia.Thickness(1),
                    CornerRadius = new Avalonia.CornerRadius(10),
                    Padding = new Avalonia.Thickness(15),
                    Margin = new Avalonia.Thickness(0, 0, 0, 10)
                };

                var stack = new StackPanel();

                stack.Children.Add(new TextBlock
                {
                    Text = service.Name,
                    FontSize = 16,
                    FontWeight = Avalonia.Media.FontWeight.Bold
                });
                stack.Children.Add(new TextBlock
                {
                    Text = service.Description,
                    Foreground = Avalonia.Media.Brushes.Gray
                });

                var priceStack = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 15,
                    Margin = new Avalonia.Thickness(0, 5, 0, 0)
                };
                priceStack.Children.Add(new TextBlock
                {
                    Text = $"{service.DurationMinutes} мин",
                    Foreground = Avalonia.Media.Brushes.Orange
                });
                priceStack.Children.Add(new TextBlock
                {
                    Text = $"{service.Price:N0} ₽",
                    Foreground = Avalonia.Media.Brushes.Green,
                    FontWeight = Avalonia.Media.FontWeight.Bold
                });
                stack.Children.Add(priceStack);

                var bookButton = new Button
                {
                    Content = "Записаться",
                    Background = Avalonia.Media.Brushes.Green,
                    Foreground = Avalonia.Media.Brushes.White,
                    Padding = new Avalonia.Thickness(15, 8),
                    Tag = service,
                    Margin = new Avalonia.Thickness(0, 10, 0, 0),
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right
                };
                bookButton.Click += OnBookClick;
                stack.Children.Add(bookButton);

                card.Child = stack;
                ServicesContainer.Children.Add(card);
            }
        }

        private void OnPrevClick(object? sender, RoutedEventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                UpdatePagination();
            }
        }

        private void OnNextClick(object? sender, RoutedEventArgs e)
        {
            var totalPages = (int)Math.Ceiling((double)_filteredServices.Count / _pageSize);
            if (_currentPage < totalPages)
            {
                _currentPage++;
                UpdatePagination();
            }
        }

        private async Task LoadAppointments()
        {
            if (App.CurrentUser == null) return;

            using var db = new AppDbContext();

            var appointments = await db.Appointments
                .Where(a => a.ClientId == App.CurrentUser.Id)
                .Include(a => a.Service)
                .Include(a => a.Master)
                    .ThenInclude(m => m.User)
                .OrderByDescending(a => a.AppointmentTime)
                .ToListAsync();

            AppointmentsContainer.Children.Clear();

            if (appointments.Count == 0)
            {
                AppointmentsContainer.Children.Add(new TextBlock
                {
                    Text = "У вас пока нет записей",
                    Foreground = Avalonia.Media.Brushes.Gray,
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                    Margin = new Avalonia.Thickness(0, 20, 0, 0)
                });
                return;
            }

            foreach (var apt in appointments)
            {
                bool isPast = apt.AppointmentTime < DateTime.Now;

                var border = new Border
                {
                    BorderBrush = Avalonia.Media.Brushes.LightGray,
                    BorderThickness = new Avalonia.Thickness(1),
                    CornerRadius = new Avalonia.CornerRadius(10),
                    Margin = new Avalonia.Thickness(0, 0, 0, 10),
                    Padding = new Avalonia.Thickness(15),
                    Tag = apt,
                    Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand)
                };

                border.PointerPressed += async (s, ev) => await ShowAppointmentDetails(apt);

                var stack = new StackPanel();

                stack.Children.Add(new TextBlock
                {
                    Text = apt.Service.Name,
                    FontSize = 16,
                    FontWeight = Avalonia.Media.FontWeight.Bold
                });

                stack.Children.Add(new TextBlock
                {
                    Text = $"Мастер: {apt.Master.User.FullName}",
                    Foreground = Avalonia.Media.Brushes.Gray
                });

                stack.Children.Add(new TextBlock
                {
                    Text = $"Время: {apt.AppointmentTime:dd.MM.yyyy HH:mm}",
                    Foreground = Avalonia.Media.Brushes.Gray
                });

                string statusTextValue = "";
                Avalonia.Media.IBrush statusColor = Avalonia.Media.Brushes.Gray;

                if (apt.Status == "scheduled")
                {
                    if (isPast)
                    {
                        statusTextValue = "Просрочена";
                        statusColor = Avalonia.Media.Brushes.Orange;
                    }
                    else
                    {
                        statusTextValue = "Запланировано";
                        statusColor = Avalonia.Media.Brushes.Green;
                    }
                }
                else if (apt.Status == "completed")
                {
                    statusTextValue = "Выполнено";
                    statusColor = Avalonia.Media.Brushes.Blue;
                }
                else
                {
                    statusTextValue = "Отменено";
                    statusColor = Avalonia.Media.Brushes.Red;
                }

                var statusBlock = new TextBlock
                {
                    Text = statusTextValue,
                    Foreground = Avalonia.Media.Brushes.White,
                    Background = statusColor,
                    Padding = new Avalonia.Thickness(8, 3),
                    Margin = new Avalonia.Thickness(0, 5, 0, 0),
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left
                };
                stack.Children.Add(statusBlock);

                var queueBorder = new Border
                {
                    Background = Avalonia.Media.Brushes.Orange,
                    CornerRadius = new Avalonia.CornerRadius(10),
                    Padding = new Avalonia.Thickness(8, 2),
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left,
                    Margin = new Avalonia.Thickness(0, 5, 0, 0)
                };
                queueBorder.Child = new TextBlock
                {
                    Text = $"Очередь № {apt.QueueNumber}",
                    Foreground = Avalonia.Media.Brushes.White,
                    FontSize = 12
                };
                stack.Children.Add(queueBorder);

                if (apt.Status == "completed" || (apt.Status == "scheduled" && isPast))
                {
                    var reviewBtn = new Button
                    {
                        Content = "Оставить отзыв",
                        Background = Avalonia.Media.Brushes.Orange,
                        Foreground = Avalonia.Media.Brushes.White,
                        Padding = new Avalonia.Thickness(12, 8),
                        Tag = apt,
                        Margin = new Avalonia.Thickness(0, 10, 0, 0),
                        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left
                    };
                    reviewBtn.Click += OnLeaveReviewClick;
                    stack.Children.Add(reviewBtn);
                }

                border.Child = stack;
                AppointmentsContainer.Children.Add(border);
            }
        }

        private async Task ShowAppointmentDetails(Appointment appointment)
        {
            using var db = new AppDbContext();

            var fullAppointment = await db.Appointments
                .Where(a => a.Id == appointment.Id)
                .Include(a => a.Service)
                .Include(a => a.Master)
                    .ThenInclude(m => m.User)
                .FirstOrDefaultAsync();

            if (fullAppointment == null) return;

            var dialog = new Window
            {
                Title = "Информация о записи",
                Width = 400,
                Height = 500,
                CanResize = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Avalonia.Thickness(20) };

            stack.Children.Add(new TextBlock
            {
                Text = "Детали записи",
                FontSize = 18,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                Margin = new Avalonia.Thickness(0, 0, 0, 20)
            });

            stack.Children.Add(new TextBlock
            {
                Text = "Услуга:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 5, 0, 0)
            });
            stack.Children.Add(new TextBlock
            {
                Text = fullAppointment.Service.Name,
                Margin = new Avalonia.Thickness(0, 0, 0, 10)
            });

            stack.Children.Add(new TextBlock
            {
                Text = "Описание:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 5, 0, 0)
            });
            stack.Children.Add(new TextBlock
            {
                Text = fullAppointment.Service.Description ?? "Нет описания",
                TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                Margin = new Avalonia.Thickness(0, 0, 0, 10)
            });

            stack.Children.Add(new TextBlock
            {
                Text = "Стоимость:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 5, 0, 0)
            });
            stack.Children.Add(new TextBlock
            {
                Text = $"{fullAppointment.Service.Price:N0} ₽",
                Foreground = Avalonia.Media.Brushes.Green,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 10)
            });

            stack.Children.Add(new TextBlock
            {
                Text = "Длительность:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 5, 0, 0)
            });
            stack.Children.Add(new TextBlock
            {
                Text = $"{fullAppointment.Service.DurationMinutes} минут",
                Margin = new Avalonia.Thickness(0, 0, 0, 10)
            });

            stack.Children.Add(new TextBlock
            {
                Text = "Мастер:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 5, 0, 0)
            });
            stack.Children.Add(new TextBlock
            {
                Text = fullAppointment.Master.User.FullName,
                Margin = new Avalonia.Thickness(0, 0, 0, 10)
            });

            stack.Children.Add(new TextBlock
            {
                Text = "Дата и время:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 5, 0, 0)
            });
            stack.Children.Add(new TextBlock
            {
                Text = fullAppointment.AppointmentTime.ToString("dd.MM.yyyy HH:mm"),
                Margin = new Avalonia.Thickness(0, 0, 0, 10)
            });

            stack.Children.Add(new TextBlock
            {
                Text = "Номер в очереди:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 5, 0, 0)
            });
            stack.Children.Add(new TextBlock
            {
                Text = fullAppointment.QueueNumber.ToString(),
                Foreground = Avalonia.Media.Brushes.Orange,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 10)
            });

            stack.Children.Add(new TextBlock
            {
                Text = "Статус:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 5, 0, 0)
            });

            string statusText = "";
            Avalonia.Media.IBrush statusColor = Avalonia.Media.Brushes.Gray;

            if (fullAppointment.Status == "scheduled")
            {
                statusText = "Запланировано";
                statusColor = Avalonia.Media.Brushes.Green;
            }
            else if (fullAppointment.Status == "completed")
            {
                statusText = "Выполнено";
                statusColor = Avalonia.Media.Brushes.Blue;
            }
            else
            {
                statusText = "Отменено";
                statusColor = Avalonia.Media.Brushes.Red;
            }

            stack.Children.Add(new TextBlock
            {
                Text = statusText,
                Foreground = statusColor,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 20)
            });

            var closeBtn = new Button
            {
                Content = "Закрыть",
                Background = Avalonia.Media.Brushes.Gray,
                Foreground = Avalonia.Media.Brushes.White,
                Padding = new Avalonia.Thickness(15, 8),
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
            };
            closeBtn.Click += (s, ev) => dialog.Close();
            stack.Children.Add(closeBtn);

            dialog.Content = stack;
            await dialog.ShowDialog(this);
        }

        private async Task LoadReviews()
        {
            if (App.CurrentUser == null) return;

            using var db = new AppDbContext();

            var reviews = await db.Reviews
                .Where(r => r.ClientId == App.CurrentUser.Id)
                .ToListAsync();

            ReviewsContainer.Children.Clear();

            if (reviews.Count == 0)
            {
                ReviewsContainer.Children.Add(new TextBlock
                {
                    Text = "У вас пока нет отзывов",
                    Foreground = Avalonia.Media.Brushes.Gray,
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                    Margin = new Avalonia.Thickness(0, 20, 0, 0)
                });
                return;
            }

            foreach (var review in reviews)
            {
                string targetName = "";
                if (review.MasterId != null)
                {
                    var master = await db.Masters.Include(m => m.User).FirstOrDefaultAsync(m => m.UserId == review.MasterId);
                    targetName = master?.User.FullName ?? "Мастер";
                }
                else if (review.ServiceId != null)
                {
                    var service = await db.Services.FindAsync(review.ServiceId);
                    targetName = service?.Name ?? "Услуга";
                }

                var border = new Border
                {
                    BorderBrush = Avalonia.Media.Brushes.LightGray,
                    BorderThickness = new Avalonia.Thickness(1),
                    CornerRadius = new Avalonia.CornerRadius(10),
                    Margin = new Avalonia.Thickness(0, 0, 0, 10),
                    Padding = new Avalonia.Thickness(15)
                };

                var stack = new StackPanel();
                stack.Children.Add(new TextBlock
                {
                    Text = targetName,
                    FontSize = 16,
                    FontWeight = Avalonia.Media.FontWeight.Bold
                });

                var ratingStack = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 5,
                    Margin = new Avalonia.Thickness(0, 5, 0, 0)
                };
                ratingStack.Children.Add(new TextBlock
                {
                    Text = review.Rating.ToString(),
                    Foreground = Avalonia.Media.Brushes.Gold,
                    FontWeight = Avalonia.Media.FontWeight.Bold
                });
                ratingStack.Children.Add(new TextBlock
                {
                    Text = "★",
                    Foreground = Avalonia.Media.Brushes.Gold
                });
                stack.Children.Add(ratingStack);

                stack.Children.Add(new TextBlock
                {
                    Text = review.Comment ?? "",
                    Foreground = Avalonia.Media.Brushes.Gray,
                    TextWrapping = Avalonia.Media.TextWrapping.Wrap
                });

                string dateString = review.CreatedAt.HasValue ? $"{review.CreatedAt.Value.Day:00}.{review.CreatedAt.Value.Month:00}.{review.CreatedAt.Value.Year}" : "";
                stack.Children.Add(new TextBlock
                {
                    Text = dateString,
                    Foreground = Avalonia.Media.Brushes.Gray,
                    FontSize = 11,
                    Margin = new Avalonia.Thickness(0, 5, 0, 0)
                });

                border.Child = stack;
                ReviewsContainer.Children.Add(border);
            }
        }

        private void ShowPanel(string panel)
        {
            ServicesPanel.IsVisible = panel == "services";
            AppointmentsPanel.IsVisible = panel == "appointments";
            ReviewsPanel.IsVisible = panel == "reviews";
        }

        private async void OnBookClick(object? sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var service = button?.Tag as Service;

            if (service == null) return;

            var dialog = new Window
            {
                Title = $"Запись на {service.Name}",
                Width = 450,
                Height = 550,
                CanResize = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Avalonia.Thickness(20) };

            stack.Children.Add(new TextBlock
            {
                Text = $"Выберите мастера для {service.Name}",
                FontSize = 16,
                Margin = new Avalonia.Thickness(0, 0, 0, 15)
            });

            var masterList = new ListBox { Height = 150, Margin = new Avalonia.Thickness(0, 0, 0, 15) };

            using var db = new AppDbContext();

            var masters = await db.Masters
                .Include(m => m.User)
                .Where(m => db.MasterServices.Any(ms => ms.MasterId == m.UserId && ms.ServiceId == service.Id))
                .Select(m => new { m.UserId, m.User.FullName, m.QualificationLevel })
                .ToListAsync();

            if (masters.Count == 0)
            {
                masters = await db.Masters
                    .Include(m => m.User)
                    .Select(m => new { m.UserId, m.User.FullName, m.QualificationLevel })
                    .ToListAsync();
            }

            foreach (var m in masters)
            {
                string levelName = m.QualificationLevel == 1 ? "Junior" : (m.QualificationLevel == 2 ? "Middle" : "Senior");
                masterList.Items.Add($"{m.FullName} (Квалификация: {levelName})");
            }

            stack.Children.Add(masterList);

            stack.Children.Add(new TextBlock
            {
                Text = "Выберите дату:",
                Margin = new Avalonia.Thickness(0, 10, 0, 5)
            });

            var datePicker = new CalendarDatePicker
            {
                Margin = new Avalonia.Thickness(0, 0, 0, 15),
                DisplayDateStart = DateTime.Now.AddDays(1),
                SelectedDate = DateTime.Now.AddDays(7)
            };
            stack.Children.Add(datePicker);

            stack.Children.Add(new TextBlock
            {
                Text = "Свободное время:",
                Margin = new Avalonia.Thickness(0, 10, 0, 5)
            });

            var timeList = new ListBox { Height = 120, Margin = new Avalonia.Thickness(0, 0, 0, 15) };
            stack.Children.Add(timeList);

            async void UpdateFreeTimes()
            {
                if (masterList.SelectedItem == null || datePicker.SelectedDate == null) return;

                var selectedMaster = masters[masterList.SelectedIndex];
                var selectedDate = datePicker.SelectedDate.Value.Date;

                var workHours = new List<TimeSpan>();
                for (int hour = 10; hour <= 20; hour++)
                {
                    workHours.Add(new TimeSpan(hour, 0, 0));
                }

                var bookedTimes = await db.Appointments
                    .Where(a => a.MasterId == selectedMaster.UserId && a.AppointmentTime.Date == selectedDate)
                    .Select(a => a.AppointmentTime.TimeOfDay)
                    .ToListAsync();

                timeList.Items.Clear();
                foreach (var time in workHours)
                {
                    if (!bookedTimes.Contains(time))
                    {
                        timeList.Items.Add($"{time.Hours:00}:{time.Minutes:00}");
                    }
                }

                if (timeList.Items.Count == 0)
                {
                    timeList.Items.Add("Нет свободного времени");
                }
                else
                {
                    timeList.SelectedIndex = 0;
                }
            }

            masterList.SelectionChanged += (s, ev) => UpdateFreeTimes();
            datePicker.SelectedDateChanged += (s, ev) => UpdateFreeTimes();

            var confirmBtn = new Button
            {
                Content = "Записаться",
                Background = Avalonia.Media.Brushes.Green,
                Foreground = Avalonia.Media.Brushes.White,
                Padding = new Avalonia.Thickness(15, 8),
                Margin = new Avalonia.Thickness(0, 15, 0, 0)
            };
            stack.Children.Add(confirmBtn);

            var statusText = new TextBlock
            {
                Margin = new Avalonia.Thickness(0, 10, 0, 0),
                Foreground = Avalonia.Media.Brushes.Red
            };
            stack.Children.Add(statusText);

            confirmBtn.Click += async (s, ev) =>
            {
                if (masterList.SelectedItem == null)
                {
                    statusText.Text = "Выберите мастера";
                    return;
                }

                if (datePicker.SelectedDate == null)
                {
                    statusText.Text = "Выберите дату";
                    return;
                }

                if (timeList.SelectedItem == null || timeList.SelectedItem.ToString() == "Нет свободного времени")
                {
                    statusText.Text = "Выберите время";
                    return;
                }

                var selectedMaster = masters[masterList.SelectedIndex];
                var selectedDate = datePicker.SelectedDate.Value.Date;
                var selectedTime = TimeSpan.Parse(timeList.SelectedItem.ToString()!);
                var appointmentTime = selectedDate.Add(selectedTime);

                var lastQueue = await db.Appointments
                    .Where(a => a.MasterId == selectedMaster.UserId && a.AppointmentTime.Date == appointmentTime.Date)
                    .OrderByDescending(a => a.QueueNumber)
                    .FirstOrDefaultAsync();

                int nextQueue = (lastQueue?.QueueNumber ?? 0) + 1;

                var appointment = new Appointment
                {
                    ClientId = App.CurrentUser!.Id,
                    MasterId = selectedMaster.UserId,
                    ServiceId = service.Id,
                    AppointmentTime = appointmentTime,
                    QueueNumber = nextQueue,
                    Status = "scheduled",
                    CreatedAt = DateTime.Now
                };

                db.Appointments.Add(appointment);
                await db.SaveChangesAsync();

                statusText.Text = $"Запись создана! Ваш номер в очереди: {nextQueue}";
                statusText.Foreground = Avalonia.Media.Brushes.Green;
                await Task.Delay(1500);
                dialog.Close();
                await LoadAppointments();
                await LoadBalance();
            };

            dialog.Content = stack;
            await dialog.ShowDialog(this);
        }

        private async void OnLeaveReviewClick(object? sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var appointment = button?.Tag as Appointment;

            if (appointment == null) return;

            using var db = new AppDbContext();

            var fullAppointment = await db.Appointments
                .Where(a => a.Id == appointment.Id)
                .Include(a => a.Service)
                .Include(a => a.Master)
                    .ThenInclude(m => m.User)
                .FirstOrDefaultAsync();

            if (fullAppointment == null) return;

            var existingReviewOnService = await db.Reviews
                .FirstOrDefaultAsync(r => r.ClientId == App.CurrentUser!.Id && r.ServiceId == fullAppointment.ServiceId);

            var existingReviewOnMaster = await db.Reviews
                .FirstOrDefaultAsync(r => r.ClientId == App.CurrentUser!.Id && r.MasterId == fullAppointment.MasterId);

            var dialog = new Window
            {
                Title = "Оставить отзыв",
                Width = 450,
                Height = 450,
                CanResize = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Avalonia.Thickness(20) };

            stack.Children.Add(new TextBlock
            {
                Text = $"Отзыв на: {fullAppointment.Service.Name}",
                FontSize = 16,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 15)
            });

            stack.Children.Add(new TextBlock
            {
                Text = $"Мастер: {fullAppointment.Master.User.FullName}",
                Foreground = Avalonia.Media.Brushes.Gray,
                Margin = new Avalonia.Thickness(0, 0, 0, 20)
            });

            stack.Children.Add(new TextBlock
            {
                Text = "Отзыв на:",
                Margin = new Avalonia.Thickness(0, 0, 0, 5)
            });

            var typeCombo = new ComboBox { Margin = new Avalonia.Thickness(0, 0, 0, 15) };
            typeCombo.Items.Add($"Услугу \"{fullAppointment.Service.Name}\"");
            typeCombo.Items.Add($"Мастера \"{fullAppointment.Master.User.FullName}\"");
            typeCombo.SelectedIndex = 0;
            stack.Children.Add(typeCombo);

            if (existingReviewOnService != null || existingReviewOnMaster != null)
            {
                var warningText = new TextBlock
                {
                    Text = existingReviewOnService != null ? "Вы уже оставляли отзыв на эту услугу" : "Вы уже оставляли отзыв на этого мастера",
                    Foreground = Avalonia.Media.Brushes.Orange,
                    Margin = new Avalonia.Thickness(0, 0, 0, 10)
                };
                stack.Children.Add(warningText);
            }

            stack.Children.Add(new TextBlock
            {
                Text = "Оценка:",
                Margin = new Avalonia.Thickness(0, 0, 0, 5)
            });

            var ratingCombo = new ComboBox { Margin = new Avalonia.Thickness(0, 0, 0, 15) };
            for (int i = 1; i <= 5; i++)
            {
                ratingCombo.Items.Add($"{i} ★");
            }
            ratingCombo.SelectedIndex = 4;
            stack.Children.Add(ratingCombo);

            stack.Children.Add(new TextBlock
            {
                Text = "Комментарий:",
                Margin = new Avalonia.Thickness(0, 0, 0, 5)
            });

            var commentBox = new TextBox
            {
                Height = 80,
                TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                AcceptsReturn = true,
                PlaceholderText = "Поделитесь впечатлениями..."
            };
            stack.Children.Add(commentBox);

            var submitBtn = new Button
            {
                Content = "Отправить отзыв",
                Background = Avalonia.Media.Brushes.Green,
                Foreground = Avalonia.Media.Brushes.White,
                Padding = new Avalonia.Thickness(15, 8),
                Margin = new Avalonia.Thickness(0, 15, 0, 0)
            };
            stack.Children.Add(submitBtn);

            var statusText = new TextBlock
            {
                Margin = new Avalonia.Thickness(0, 10, 0, 0),
                Foreground = Avalonia.Media.Brushes.Red
            };
            stack.Children.Add(statusText);

            submitBtn.Click += async (s, ev) =>
            {
                var rating = ratingCombo.SelectedIndex + 1;
                var comment = commentBox.Text ?? "";

                int? masterId = null;
                int? serviceId = null;

                if (typeCombo.SelectedIndex == 0)
                {
                    if (existingReviewOnService != null)
                    {
                        statusText.Text = "Вы уже оставляли отзыв на эту услугу";
                        return;
                    }
                    serviceId = fullAppointment.ServiceId;
                }
                else
                {
                    if (existingReviewOnMaster != null)
                    {
                        statusText.Text = "Вы уже оставляли отзыв на этого мастера";
                        return;
                    }
                    masterId = fullAppointment.MasterId;
                }

                var review = new Review
                {
                    ClientId = App.CurrentUser!.Id,
                    MasterId = masterId,
                    ServiceId = serviceId,
                    Rating = rating,
                    Comment = comment,
                    CreatedAt = DateTime.Now
                };

                db.Reviews.Add(review);
                await db.SaveChangesAsync();

                statusText.Text = "Отзыв успешно отправлен!";
                statusText.Foreground = Avalonia.Media.Brushes.Green;
                await Task.Delay(1500);
                dialog.Close();
                await LoadReviews();
            };

            dialog.Content = stack;
            await dialog.ShowDialog(this);
        }

        private async void OnTopUpClick(object? sender, RoutedEventArgs e)
        {
            var dialog = new Window
            {
                Title = "Пополнение баланса",
                Width = 350,
                Height = 250,
                CanResize = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Avalonia.Thickness(20) };
            stack.Children.Add(new TextBlock
            {
                Text = "Пополнение баланса",
                FontSize = 18,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 20)
            });
            stack.Children.Add(new TextBlock
            {
                Text = "Сумма пополнения:",
                Margin = new Avalonia.Thickness(0, 0, 0, 5)
            });

            var amountBox = new TextBox
            {
                PlaceholderText = "Введите сумму",
                Margin = new Avalonia.Thickness(0, 0, 0, 20)
            };
            stack.Children.Add(amountBox);

            var confirmBtn = new Button
            {
                Content = "Пополнить",
                Background = Avalonia.Media.Brushes.Green,
                Foreground = Avalonia.Media.Brushes.White,
                Padding = new Avalonia.Thickness(15, 8)
            };
            stack.Children.Add(confirmBtn);

            var statusText = new TextBlock
            {
                Foreground = Avalonia.Media.Brushes.Red,
                Margin = new Avalonia.Thickness(0, 10, 0, 0)
            };
            stack.Children.Add(statusText);

            confirmBtn.Click += async (s, ev) =>
            {
                if (decimal.TryParse(amountBox.Text, out decimal amount) && amount > 0)
                {
                    using var db = new AppDbContext();
                    var user = await db.Users.FindAsync(App.CurrentUser!.Id);
                    if (user != null)
                    {
                        user.Balance += amount;
                        await db.SaveChangesAsync();

                        db.Transactions.Add(new Transaction
                        {
                            UserId = user.Id,
                            Amount = amount,
                            PaymentMethod = "card",
                            Status = "completed",
                            CreatedAt = DateTime.Now
                        });
                        await db.SaveChangesAsync();

                        await LoadBalance();
                        statusText.Text = "Баланс успешно пополнен!";
                        statusText.Foreground = Avalonia.Media.Brushes.Green;
                        await Task.Delay(1000);
                        dialog.Close();
                    }
                }
                else
                {
                    statusText.Text = "Введите корректную сумму";
                }
            };

            dialog.Content = stack;
            await dialog.ShowDialog(this);
        }

        private void OnLogoutClick(object? sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}