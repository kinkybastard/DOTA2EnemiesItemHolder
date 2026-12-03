using System.Windows;
using System.Windows.Input;

namespace DOTA2EnemiesItemHolder
{
    public partial class MainWindow : Window
    {
        private readonly MainWindowVM _mainWindowVM;
        bool _appIsMinimized = false;

        public MainWindow()
        {
            InitializeComponent();

            _mainWindowVM = new MainWindowVM(this);

            DataContext = _mainWindowVM;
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

        private void BU_HideApp(object sender, RoutedEventArgs e)
        {
            if (_appIsMinimized == false)
            {
                CurrentPage.Visibility = Visibility.Collapsed;
                Height = 40; // Высота верхней панели

                _appIsMinimized = true;
            }
            else
            {
                CurrentPage.Visibility = Visibility.Visible;
                Height = 265; // Высота страницы и верхней панели

                _appIsMinimized= false;
            }

        }
    }
}
