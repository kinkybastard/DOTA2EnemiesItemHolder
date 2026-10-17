using System.Windows;
using System.Windows.Input;

namespace DOTA2EnemiesItemHolder
{
    public partial class MainWindow : Window
    {
        private readonly PAGES.SettingsPage _settingsPage;

        public MainWindow()
        {
            InitializeComponent();

            _settingsPage = new PAGES.SettingsPage(this);
        }

        // Возможность двигать приложения за верхнюю панель
        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }

        // Закрытие приложения
        private void BU_CloseApp(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        // Переход на страницу Settings
        private void BU_OpenSettingsPage(object sender, RoutedEventArgs e)
        {
            CurrentPage.Content = _settingsPage;
        }
    }
}