using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
using Avalonia.Layout;
using MatteShop.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MatteShop.Views
{
    public partial class ModeratorPanel : Window
    {
        private List<Service> _allServices = new();
        private List<User> _allMasters = new();

        public ModeratorPanel()
        {
            InitializeComponent();

            ExitButton.Click += OnExitClick;

            AddServiceBtn.Click += (s, e) => LoadAddServiceForm();
            EditServiceBtn.Click += (s, e) => LoadEditServiceForm();
            AssignServiceBtn.Click += (s, e) => LoadAssignServiceForm();
            UnassignServiceBtn.Click += (s, e) => LoadUnassignServiceForm();
            QualifyMasterBtn.Click += (s, e) => LoadQualifyMasterForm();

            LoadData(); // Синхронный вызов
        }

        private void LoadData()
        {
            using var db = new AppDbContext();
            _allServices = db.Services.OrderBy(s => s.Name).ToList();
            _allMasters = db.Users
                .Where(u => u.RoleId == 2)
                .OrderBy(u => u.FullName)
                .ToList();
        }

        // ========== 1. ДОБАВИТЬ УСЛУГУ ==========
        private void LoadAddServiceForm()
        {
            ContentPanel.Children.Clear();

            var stack = new StackPanel();

            stack.Children.Add(new TextBlock
            {
                Text = "ДОБАВЛЕНИЕ УСЛУГИ",
                FontSize = 20,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Foreground = Avalonia.Media.Brush.Parse("#2C3E50"),
                Margin = new Avalonia.Thickness(0, 0, 0, 10)
            });

            stack.Children.Add(new TextBlock
            {
                Text = "Заполните все поля для добавления новой услуги",
                Foreground = Avalonia.Media.Brushes.Gray,
                FontSize = 12,
                Margin = new Avalonia.Thickness(0, 0, 0, 25)
            });

            var formCard = new Border
            {
                Background = Avalonia.Media.Brushes.White,
                BorderBrush = Avalonia.Media.Brush.Parse("#E0E0E0"),
                BorderThickness = new Avalonia.Thickness(1),
                CornerRadius = new Avalonia.CornerRadius(12),
                Padding = new Avalonia.Thickness(20)
            };

            var formStack = new StackPanel();

            // Название услуги
            formStack.Children.Add(new TextBlock
            {
                Text = "Название услуги:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 5),
                Foreground = Avalonia.Media.Brushes.Black
            });
            var nameBox = new TextBox { Margin = new Avalonia.Thickness(0, 0, 0, 15), PlaceholderText = "Например: Создание аниме-костюма" };
            formStack.Children.Add(nameBox);

            // Описание
            formStack.Children.Add(new TextBlock
            {
                Text = "Описание:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 5),
                Foreground = Avalonia.Media.Brushes.Black
            });
            var descBox = new TextBox { Margin = new Avalonia.Thickness(0, 0, 0, 15), Height = 80, TextWrapping = Avalonia.Media.TextWrapping.Wrap, PlaceholderText = "Подробное описание услуги" };
            formStack.Children.Add(descBox);

            // Цена
            formStack.Children.Add(new TextBlock
            {
                Text = "Цена (₽):",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 5),
                Foreground = Avalonia.Media.Brushes.Black
            });
            var priceBox = new TextBox { Margin = new Avalonia.Thickness(0, 0, 0, 15), PlaceholderText = "15000" };
            formStack.Children.Add(priceBox);

            // Длительность
            formStack.Children.Add(new TextBlock
            {
                Text = "Длительность (минуты):",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 5),
                Foreground = Avalonia.Media.Brushes.Black
            });
            var durationBox = new TextBox { Margin = new Avalonia.Thickness(0, 0, 0, 15), PlaceholderText = "180" };
            formStack.Children.Add(durationBox);

            // Чекбоксы
            formStack.Children.Add(new TextBlock
            {
                Text = "Дополнительные опции:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 10, 0, 5),
                Foreground = Avalonia.Media.Brushes.Black
            });
            var checkStack = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 20, Margin = new Avalonia.Thickness(0, 0, 0, 20) };
            var customCheck = new CheckBox { Content = "Кастомизация", Foreground = Avalonia.Media.Brushes.Black };
            var cosplayCheck = new CheckBox { Content = "Косплей", Foreground = Avalonia.Media.Brushes.Black };
            var holidayCheck = new CheckBox { Content = "Праздничная", Foreground = Avalonia.Media.Brushes.Black };
            checkStack.Children.Add(customCheck);
            checkStack.Children.Add(cosplayCheck);
            checkStack.Children.Add(holidayCheck);
            formStack.Children.Add(checkStack);

            var addBtn = new Button
            {
                Content = "➕ Добавить услугу",
                Background = Avalonia.Media.Brush.Parse("#4CAF50"),
                Foreground = Avalonia.Media.Brushes.White,
                Padding = new Avalonia.Thickness(20, 12),
                CornerRadius = new Avalonia.CornerRadius(8),
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left
            };

            var statusText = new TextBlock { Foreground = Avalonia.Media.Brushes.Gray, Margin = new Avalonia.Thickness(0, 15, 0, 0) };

            addBtn.Click += async (s, ev) =>
            {
                var name = nameBox.Text?.Trim() ?? "";
                var desc = descBox.Text?.Trim() ?? "";
                var priceText = priceBox.Text?.Trim() ?? "";
                var durationText = durationBox.Text?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(name))
                {
                    statusText.Text = "Введите название услуги";
                    statusText.Foreground = Avalonia.Media.Brushes.Red;
                    return;
                }

                if (!decimal.TryParse(priceText, out decimal price) || price <= 0)
                {
                    statusText.Text = "Введите корректную цену (например: 15000)";
                    statusText.Foreground = Avalonia.Media.Brushes.Red;
                    return;
                }

                if (!int.TryParse(durationText, out int duration) || duration <= 0)
                {
                    statusText.Text = "Введите корректную длительность (например: 180)";
                    statusText.Foreground = Avalonia.Media.Brushes.Red;
                    return;
                }

                using var db = new AppDbContext();

                var newService = new Service
                {
                    Name = name,
                    Description = desc,
                    Price = price,
                    DurationMinutes = duration,
                    IsCustomization = customCheck.IsChecked == true,
                    IsCosplay = cosplayCheck.IsChecked == true,
                    IsHolidayRelated = holidayCheck.IsChecked == true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                db.Services.Add(newService);
                db.SaveChanges();

                statusText.Text = "✅ Услуга успешно добавлена!";
                statusText.Foreground = Avalonia.Media.Brushes.Green;

                nameBox.Text = "";
                descBox.Text = "";
                priceBox.Text = "";
                durationBox.Text = "";
                customCheck.IsChecked = false;
                cosplayCheck.IsChecked = false;
                holidayCheck.IsChecked = false;

                LoadData(); // синхронная перезагрузка
            };

            formStack.Children.Add(addBtn);
            formStack.Children.Add(statusText);
            formCard.Child = formStack;
            stack.Children.Add(formCard);
            ContentPanel.Children.Add(stack);
        }

        // ========== 2. ИЗМЕНИТЬ УСЛУГУ ==========
        private void LoadEditServiceForm()
        {
            ContentPanel.Children.Clear();

            var stack = new StackPanel();

            stack.Children.Add(new TextBlock
            {
                Text = "ИЗМЕНЕНИЕ УСЛУГИ",
                FontSize = 20,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Foreground = Avalonia.Media.Brush.Parse("#2C3E50"),
                Margin = new Avalonia.Thickness(0, 0, 0, 10)
            });

            stack.Children.Add(new TextBlock
            {
                Text = "Выберите услугу для редактирования",
                Foreground = Avalonia.Media.Brushes.Gray,
                FontSize = 12,
                Margin = new Avalonia.Thickness(0, 0, 0, 25)
            });

            var serviceCombo = new ComboBox { Margin = new Avalonia.Thickness(0, 0, 0, 20) };
            LoadServicesToCombo(serviceCombo);
            stack.Children.Add(serviceCombo);

            var formCard = new Border
            {
                Background = Avalonia.Media.Brushes.White,
                BorderBrush = Avalonia.Media.Brush.Parse("#E0E0E0"),
                BorderThickness = new Avalonia.Thickness(1),
                CornerRadius = new Avalonia.CornerRadius(12),
                Padding = new Avalonia.Thickness(20),
                IsVisible = false
            };

            var formStack = new StackPanel();

            // Название услуги
            formStack.Children.Add(new TextBlock
            {
                Text = "Название услуги:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 5),
                Foreground = Avalonia.Media.Brushes.Black
            });
            var nameBox = new TextBox { Margin = new Avalonia.Thickness(0, 0, 0, 15), PlaceholderText = "Введите новое название услуги" };
            formStack.Children.Add(nameBox);

            // Описание
            formStack.Children.Add(new TextBlock
            {
                Text = "Описание:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 5),
                Foreground = Avalonia.Media.Brushes.Black
            });
            var descBox = new TextBox { Margin = new Avalonia.Thickness(0, 0, 0, 15), Height = 80, TextWrapping = Avalonia.Media.TextWrapping.Wrap, PlaceholderText = "Введите новое описание услуги" };
            formStack.Children.Add(descBox);

            // Цена
            formStack.Children.Add(new TextBlock
            {
                Text = "Цена (₽):",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 5),
                Foreground = Avalonia.Media.Brushes.Black
            });
            var priceBox = new TextBox { Margin = new Avalonia.Thickness(0, 0, 0, 15), PlaceholderText = "Например: 15000" };
            formStack.Children.Add(priceBox);

            // Длительность
            formStack.Children.Add(new TextBlock
            {
                Text = "Длительность (минуты):",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 5),
                Foreground = Avalonia.Media.Brushes.Black
            });
            var durationBox = new TextBox { Margin = new Avalonia.Thickness(0, 0, 0, 15), PlaceholderText = "Например: 180" };
            formStack.Children.Add(durationBox);

            // Чекбоксы
            formStack.Children.Add(new TextBlock
            {
                Text = "Дополнительные опции:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 10, 0, 5),
                Foreground = Avalonia.Media.Brushes.Black
            });
            var checkStack = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 20, Margin = new Avalonia.Thickness(0, 0, 0, 20) };
            var customCheck = new CheckBox { Content = "Кастомизация", Foreground = Avalonia.Media.Brushes.Black };
            var cosplayCheck = new CheckBox { Content = "Косплей", Foreground = Avalonia.Media.Brushes.Black };
            var holidayCheck = new CheckBox { Content = "Праздничная", Foreground = Avalonia.Media.Brushes.Black };
            checkStack.Children.Add(customCheck);
            checkStack.Children.Add(cosplayCheck);
            checkStack.Children.Add(holidayCheck);
            formStack.Children.Add(checkStack);

            var saveBtn = new Button
            {
                Content = "💾 Сохранить изменения",
                Background = Avalonia.Media.Brush.Parse("#2196F3"),
                Foreground = Avalonia.Media.Brushes.White,
                Padding = new Avalonia.Thickness(20, 12),
                CornerRadius = new Avalonia.CornerRadius(8),
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left
            };

            var statusText = new TextBlock { Foreground = Avalonia.Media.Brushes.Gray, Margin = new Avalonia.Thickness(0, 15, 0, 0) };

            serviceCombo.SelectionChanged += (s, ev) =>
            {
                var selected = serviceCombo.SelectedItem as Service;
                if (selected == null)
                {
                    formCard.IsVisible = false;
                    return;
                }

                using var db = new AppDbContext();
                var service = db.Services.Find(selected.Id);
                if (service != null)
                {
                    nameBox.Text = service.Name;
                    descBox.Text = service.Description;
                    priceBox.Text = service.Price.ToString();
                    durationBox.Text = service.DurationMinutes.ToString();

                    customCheck.IsChecked = service.IsCustomization;
                    cosplayCheck.IsChecked = service.IsCosplay;
                    holidayCheck.IsChecked = service.IsHolidayRelated;

                    formCard.IsVisible = true;
                }
            };

            saveBtn.Click += (s, ev) =>
            {
                var selected = serviceCombo.SelectedItem as Service;
                if (selected == null)
                {
                    statusText.Text = "Выберите услугу";
                    statusText.Foreground = Avalonia.Media.Brushes.Red;
                    return;
                }

                var name = nameBox.Text?.Trim() ?? "";
                var desc = descBox.Text?.Trim() ?? "";
                var priceText = priceBox.Text?.Trim() ?? "";
                var durationText = durationBox.Text?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(name))
                {
                    statusText.Text = "Введите название услуги";
                    statusText.Foreground = Avalonia.Media.Brushes.Red;
                    return;
                }

                if (!decimal.TryParse(priceText, out decimal price) || price <= 0)
                {
                    statusText.Text = "Введите корректную цену";
                    statusText.Foreground = Avalonia.Media.Brushes.Red;
                    return;
                }

                if (!int.TryParse(durationText, out int duration) || duration <= 0)
                {
                    statusText.Text = "Введите корректную длительность";
                    statusText.Foreground = Avalonia.Media.Brushes.Red;
                    return;
                }

                using var db = new AppDbContext();
                var serviceToUpdate = db.Services.Find(selected.Id);
                if (serviceToUpdate != null)
                {
                    var oldName = serviceToUpdate.Name;
                    var oldDesc = serviceToUpdate.Description;
                    var oldPrice = serviceToUpdate.Price;
                    var oldDuration = serviceToUpdate.DurationMinutes;

                    serviceToUpdate.Name = name;
                    serviceToUpdate.Description = desc;
                    serviceToUpdate.Price = price;
                    serviceToUpdate.DurationMinutes = duration;
                    serviceToUpdate.IsCustomization = customCheck.IsChecked == true;
                    serviceToUpdate.IsCosplay = cosplayCheck.IsChecked == true;
                    serviceToUpdate.IsHolidayRelated = holidayCheck.IsChecked == true;
                    serviceToUpdate.UpdatedAt = DateTime.Now;

                    var history = new ServiceHistory
                    {
                        ServiceId = serviceToUpdate.Id,
                        ChangedBy = App.CurrentUser?.Id ?? 0,
                        OldName = oldName,
                        OldDescription = oldDesc,
                        OldPrice = oldPrice,
                        OldDurationMinutes = oldDuration,
                        NewName = name,
                        NewDescription = desc,
                        NewPrice = price,
                        NewDurationMinutes = duration,
                        ChangedAt = DateTime.Now
                    };
                    db.ServiceHistories.Add(history);

                    db.SaveChanges();

                    statusText.Text = $"✅ Услуга обновлена! Дата: {DateTime.Now:dd.MM.yyyy HH:mm}";
                    statusText.Foreground = Avalonia.Media.Brushes.Green;

                    LoadServicesToCombo(serviceCombo);
                    LoadData();
                }
            };

            formStack.Children.Add(saveBtn);
            formStack.Children.Add(statusText);
            formCard.Child = formStack;
            stack.Children.Add(formCard);
            ContentPanel.Children.Add(stack);
        }

        // ========== 3. ПРИВЯЗАТЬ УСЛУГУ ==========
        private void LoadAssignServiceForm()
        {
            ContentPanel.Children.Clear();

            var stack = new StackPanel();

            stack.Children.Add(new TextBlock
            {
                Text = "ПРИВЯЗКА УСЛУГИ К МАСТЕРУ",
                FontSize = 20,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Foreground = Avalonia.Media.Brush.Parse("#2C3E50"),
                Margin = new Avalonia.Thickness(0, 0, 0, 10)
            });

            stack.Children.Add(new TextBlock
            {
                Text = "Выберите мастера и услугу для привязки",
                Foreground = Avalonia.Media.Brushes.Gray,
                FontSize = 12,
                Margin = new Avalonia.Thickness(0, 0, 0, 25)
            });

            var formCard = new Border
            {
                Background = Avalonia.Media.Brushes.White,
                BorderBrush = Avalonia.Media.Brush.Parse("#E0E0E0"),
                BorderThickness = new Avalonia.Thickness(1),
                CornerRadius = new Avalonia.CornerRadius(12),
                Padding = new Avalonia.Thickness(20)
            };

            var formStack = new StackPanel();

            // Мастер
            formStack.Children.Add(new TextBlock
            {
                Text = "Мастер:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 5),
                Foreground = Avalonia.Media.Brushes.Black
            });
            var masterCombo = new ComboBox { Margin = new Avalonia.Thickness(0, 0, 0, 15) };
            masterCombo.ItemsSource = _allMasters;
            masterCombo.ItemTemplate = new FuncDataTemplate<User>((item, _) =>
            {
                if (item == null) return new TextBlock();
                return new TextBlock { Text = item.FullName, Foreground = Avalonia.Media.Brushes.Black };
            });
            formStack.Children.Add(masterCombo);

            // Услуга
            formStack.Children.Add(new TextBlock
            {
                Text = "Услуга:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 5),
                Foreground = Avalonia.Media.Brushes.Black
            });
            var serviceCombo = new ComboBox { Margin = new Avalonia.Thickness(0, 0, 0, 20) };
            serviceCombo.ItemsSource = _allServices;
            serviceCombo.ItemTemplate = new FuncDataTemplate<Service>((item, _) =>
            {
                if (item == null) return new TextBlock();
                return new TextBlock { Text = item.Name, Foreground = Avalonia.Media.Brushes.Black };
            });
            formStack.Children.Add(serviceCombo);

            var assignBtn = new Button
            {
                Content = "🔗 Привязать",
                Background = Avalonia.Media.Brush.Parse("#FF9800"),
                Foreground = Avalonia.Media.Brushes.White,
                Padding = new Avalonia.Thickness(20, 12),
                CornerRadius = new Avalonia.CornerRadius(8),
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left
            };

            var statusText = new TextBlock { Foreground = Avalonia.Media.Brushes.Gray, Margin = new Avalonia.Thickness(0, 15, 0, 0) };

            assignBtn.Click += (s, ev) =>
            {
                var master = masterCombo.SelectedItem as User;
                var service = serviceCombo.SelectedItem as Service;

                if (master == null || service == null)
                {
                    statusText.Text = "Выберите мастера и услугу";
                    statusText.Foreground = Avalonia.Media.Brushes.Red;
                    return;
                }

                using var db = new AppDbContext();

                var existing = db.MasterServices
                    .FirstOrDefault(ms => ms.MasterId == master.Id && ms.ServiceId == service.Id);

                if (existing != null)
                {
                    statusText.Text = "Эта услуга уже привязана к мастеру";
                    statusText.Foreground = Avalonia.Media.Brushes.Orange;
                    return;
                }

                var masterService = new MasterService
                {
                    MasterId = master.Id,
                    ServiceId = service.Id,
                    AssignedAt = DateTime.Now
                };

                db.MasterServices.Add(masterService);
                db.SaveChanges();

                statusText.Text = $"✅ Услуга \"{service.Name}\" привязана к мастеру {master.FullName}!";
                statusText.Foreground = Avalonia.Media.Brushes.Green;
            };

            formStack.Children.Add(assignBtn);
            formStack.Children.Add(statusText);
            formCard.Child = formStack;
            stack.Children.Add(formCard);
            ContentPanel.Children.Add(stack);
        }

        // ========== 4. ОТВЯЗАТЬ УСЛУГУ ==========
        private void LoadUnassignServiceForm()
        {
            ContentPanel.Children.Clear();

            var stack = new StackPanel();

            stack.Children.Add(new TextBlock
            {
                Text = "ОТВЯЗКА УСЛУГИ ОТ МАСТЕРА",
                FontSize = 20,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Foreground = Avalonia.Media.Brush.Parse("#2C3E50"),
                Margin = new Avalonia.Thickness(0, 0, 0, 10)
            });

            stack.Children.Add(new TextBlock
            {
                Text = "Выберите мастера, чтобы увидеть его услуги",
                Foreground = Avalonia.Media.Brushes.Gray,
                FontSize = 12,
                Margin = new Avalonia.Thickness(0, 0, 0, 25)
            });

            var formCard = new Border
            {
                Background = Avalonia.Media.Brushes.White,
                BorderBrush = Avalonia.Media.Brush.Parse("#E0E0E0"),
                BorderThickness = new Avalonia.Thickness(1),
                CornerRadius = new Avalonia.CornerRadius(12),
                Padding = new Avalonia.Thickness(20)
            };

            var formStack = new StackPanel();

            // Мастер
            formStack.Children.Add(new TextBlock
            {
                Text = "Мастер:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 5),
                Foreground = Avalonia.Media.Brushes.Black
            });
            var masterCombo = new ComboBox { Margin = new Avalonia.Thickness(0, 0, 0, 15) };
            masterCombo.ItemsSource = _allMasters;
            masterCombo.ItemTemplate = new FuncDataTemplate<User>((item, _) =>
            {
                if (item == null) return new TextBlock();
                return new TextBlock { Text = item.FullName, Foreground = Avalonia.Media.Brushes.Black };
            });
            formStack.Children.Add(masterCombo);

            // Услуга у мастера
            formStack.Children.Add(new TextBlock
            {
                Text = "Услуга у мастера:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 5),
                Foreground = Avalonia.Media.Brushes.Black
            });
            var serviceCombo = new ComboBox { Margin = new Avalonia.Thickness(0, 0, 0, 20) };
            formStack.Children.Add(serviceCombo);

            var unassignBtn = new Button
            {
                Content = "🔓 Отвязать",
                Background = Avalonia.Media.Brush.Parse("#E74C3C"),
                Foreground = Avalonia.Media.Brushes.White,
                Padding = new Avalonia.Thickness(20, 12),
                CornerRadius = new Avalonia.CornerRadius(8),
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left
            };

            var statusText = new TextBlock { Foreground = Avalonia.Media.Brushes.Gray, Margin = new Avalonia.Thickness(0, 15, 0, 0) };

            masterCombo.SelectionChanged += (s, ev) =>
            {
                var master = masterCombo.SelectedItem as User;
                if (master == null) return;

                using var db = new AppDbContext();
                var masterServices = db.MasterServices
                    .Where(ms => ms.MasterId == master.Id)
                    .Include(ms => ms.Service)
                    .Select(ms => new { ms.ServiceId, ms.Service.Name })
                    .ToList();

                serviceCombo.ItemsSource = masterServices;
                serviceCombo.ItemTemplate = new FuncDataTemplate<dynamic>((item, _) =>
                {
                    if (item == null) return new TextBlock();
                    var name = item.GetType().GetProperty("Name")?.GetValue(item, null)?.ToString() ?? "";
                    return new TextBlock { Text = name, Foreground = Avalonia.Media.Brushes.Black };
                });
            };

            unassignBtn.Click += (s, ev) =>
            {
                var master = masterCombo.SelectedItem as User;
                var selected = serviceCombo.SelectedItem;

                if (master == null || selected == null)
                {
                    statusText.Text = "Выберите мастера и услугу";
                    statusText.Foreground = Avalonia.Media.Brushes.Red;
                    return;
                }

                var serviceId = (int)selected.GetType().GetProperty("ServiceId").GetValue(selected, null);

                using var db = new AppDbContext();
                var masterService = db.MasterServices
                    .FirstOrDefault(ms => ms.MasterId == master.Id && ms.ServiceId == serviceId);

                if (masterService != null)
                {
                    db.MasterServices.Remove(masterService);
                    db.SaveChanges();

                    statusText.Text = $"✅ Услуга успешно отвязана от мастера {master.FullName}!";
                    statusText.Foreground = Avalonia.Media.Brushes.Green;

                    var updatedServices = db.MasterServices
                        .Where(ms => ms.MasterId == master.Id)
                        .Include(ms => ms.Service)
                        .Select(ms => new { ms.ServiceId, ms.Service.Name })
                        .ToList();
                    serviceCombo.ItemsSource = updatedServices;
                }
            };

            formStack.Children.Add(unassignBtn);
            formStack.Children.Add(statusText);
            formCard.Child = formStack;
            stack.Children.Add(formCard);
            ContentPanel.Children.Add(stack);
        }

        // ========== 5. ПОВЫСИТЬ КВАЛИФИКАЦИЮ ==========
        private void LoadQualifyMasterForm()
        {
            ContentPanel.Children.Clear();

            var stack = new StackPanel();

            stack.Children.Add(new TextBlock
            {
                Text = "ПОВЫШЕНИЕ КВАЛИФИКАЦИИ МАСТЕРА",
                FontSize = 20,
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Foreground = Avalonia.Media.Brush.Parse("#2C3E50"),
                Margin = new Avalonia.Thickness(0, 0, 0, 10)
            });

            stack.Children.Add(new TextBlock
            {
                Text = "Выберите мастера для повышения квалификации",
                Foreground = Avalonia.Media.Brushes.Gray,
                FontSize = 12,
                Margin = new Avalonia.Thickness(0, 0, 0, 25)
            });

            var formCard = new Border
            {
                Background = Avalonia.Media.Brushes.White,
                BorderBrush = Avalonia.Media.Brush.Parse("#E0E0E0"),
                BorderThickness = new Avalonia.Thickness(1),
                CornerRadius = new Avalonia.CornerRadius(12),
                Padding = new Avalonia.Thickness(20)
            };

            var formStack = new StackPanel();

            // Мастер
            formStack.Children.Add(new TextBlock
            {
                Text = "Мастер:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 5),
                Foreground = Avalonia.Media.Brushes.Black
            });
            var masterCombo = new ComboBox { Margin = new Avalonia.Thickness(0, 0, 0, 15) };
            masterCombo.ItemsSource = _allMasters;
            masterCombo.ItemTemplate = new FuncDataTemplate<User>((item, _) =>
            {
                if (item == null) return new TextBlock();
                return new TextBlock { Text = item.FullName, Foreground = Avalonia.Media.Brushes.Black };
            });
            formStack.Children.Add(masterCombo);

            // Текущий уровень
            formStack.Children.Add(new TextBlock
            {
                Text = "Текущий уровень:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 5),
                Foreground = Avalonia.Media.Brushes.Black
            });
            var currentLevelText = new TextBlock { Foreground = Avalonia.Media.Brushes.Gray, Margin = new Avalonia.Thickness(0, 0, 0, 15) };
            formStack.Children.Add(currentLevelText);

            // Новый уровень
            formStack.Children.Add(new TextBlock
            {
                Text = "Новый уровень:",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Margin = new Avalonia.Thickness(0, 0, 0, 5),
                Foreground = Avalonia.Media.Brushes.Black
            });
            var newLevelText = new TextBlock { Foreground = Avalonia.Media.Brush.Parse("#4CAF50"), FontWeight = Avalonia.Media.FontWeight.Bold, Margin = new Avalonia.Thickness(0, 0, 0, 20) };
            formStack.Children.Add(newLevelText);

            var qualifyBtn = new Button
            {
                Content = "⬆️ Повысить квалификацию",
                Background = Avalonia.Media.Brush.Parse("#9C27B0"),
                Foreground = Avalonia.Media.Brushes.White,
                Padding = new Avalonia.Thickness(20, 12),
                CornerRadius = new Avalonia.CornerRadius(8),
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left
            };

            var statusText = new TextBlock { Foreground = Avalonia.Media.Brushes.Gray, Margin = new Avalonia.Thickness(0, 15, 0, 0) };

            masterCombo.SelectionChanged += (s, ev) =>
            {
                var master = masterCombo.SelectedItem as User;
                if (master == null) return;

                using var db = new AppDbContext();
                var masterData = db.Masters.FirstOrDefault(m => m.UserId == master.Id);

                if (masterData != null)
                {
                    string currentLevel = masterData.QualificationLevel == 1 ? "Junior (начальный)" :
                                         (masterData.QualificationLevel == 2 ? "Middle (средний)" : "Senior (высокий)");
                    currentLevelText.Text = currentLevel;

                    if (masterData.QualificationLevel >= 3)
                    {
                        newLevelText.Text = "Достигнут максимальный уровень";
                        qualifyBtn.IsEnabled = false;
                    }
                    else
                    {
                        string newLevel = masterData.QualificationLevel == 1 ? "Middle (средний)" : "Senior (высокий)";
                        newLevelText.Text = newLevel;
                        qualifyBtn.IsEnabled = true;
                    }
                }
            };

            qualifyBtn.Click += (s, ev) =>
            {
                var master = masterCombo.SelectedItem as User;
                if (master == null)
                {
                    statusText.Text = "Выберите мастера";
                    statusText.Foreground = Avalonia.Media.Brushes.Red;
                    return;
                }

                using var db = new AppDbContext();
                var masterData = db.Masters.FirstOrDefault(m => m.UserId == master.Id);

                if (masterData == null)
                {
                    statusText.Text = "Мастер не найден";
                    statusText.Foreground = Avalonia.Media.Brushes.Red;
                    return;
                }

                if (masterData.QualificationLevel >= 3)
                {
                    statusText.Text = "У мастера уже максимальный уровень";
                    statusText.Foreground = Avalonia.Media.Brushes.Orange;
                    return;
                }

                masterData.QualificationLevel++;
                db.SaveChanges();

                string newLevelName = masterData.QualificationLevel == 2 ? "Middle" : "Senior";
                statusText.Text = $"✅ Квалификация мастера повышена до {newLevelName}!";
                statusText.Foreground = Avalonia.Media.Brushes.Green;

                string updatedLevel = masterData.QualificationLevel == 1 ? "Junior (начальный)" :
                                     (masterData.QualificationLevel == 2 ? "Middle (средний)" : "Senior (высокий)");
                currentLevelText.Text = updatedLevel;

                if (masterData.QualificationLevel >= 3)
                {
                    newLevelText.Text = "Достигнут максимальный уровень";
                    qualifyBtn.IsEnabled = false;
                }
                else
                {
                    string nextLevel = masterData.QualificationLevel == 1 ? "Middle (средний)" : "Senior (высокий)";
                    newLevelText.Text = nextLevel;
                }
            };

            formStack.Children.Add(qualifyBtn);
            formStack.Children.Add(statusText);
            formCard.Child = formStack;
            stack.Children.Add(formCard);
            ContentPanel.Children.Add(stack);
        }

        private void LoadServicesToCombo(ComboBox combo)
        {
            using var db = new AppDbContext();
            var services = db.Services.OrderBy(s => s.Name).ToList();
            combo.ItemsSource = services;
            combo.ItemTemplate = new FuncDataTemplate<Service>((item, _) =>
            {
                if (item == null) return new TextBlock();
                return new TextBlock { Text = item.Name, Foreground = Avalonia.Media.Brushes.Black };
            });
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