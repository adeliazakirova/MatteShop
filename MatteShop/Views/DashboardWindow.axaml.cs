using Avalonia.Controls;
using MatteShop.Data;

namespace MatteShop.Views
{
    public partial class DashboardWindow : Window
    {
        private TextBlock? _welcomeTextBlock;
        private TextBlock? _subtitleTextBlock;

        public DashboardWindow()
        {
            InitializeComponent();
            LoadControls();
            SetWelcomeMessage();
        }

        private void LoadControls()
        {
            _welcomeTextBlock = this.FindControl<TextBlock>("WelcomeTextBlock");
            _subtitleTextBlock = this.FindControl<TextBlock>("SubtitleTextBlock");
        }

        private void SetWelcomeMessage()
        {
            if (_welcomeTextBlock != null && App.CurrentUser != null)
            {
                _welcomeTextBlock.Text = $"Добро пожаловать, {App.CurrentUser.FullName}!";
                this.Title = $"Лавка Матье - {App.CurrentUser.FullName}";
            }
            else if (_welcomeTextBlock != null)
            {
                _welcomeTextBlock.Text = "Добро пожаловать!";
            }

            if (_subtitleTextBlock != null)
            {
                _subtitleTextBlock.Text = "Вы успешно вошли в систему!";
            }
        }
    }
}