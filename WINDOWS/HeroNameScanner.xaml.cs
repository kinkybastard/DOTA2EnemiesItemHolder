using System.Windows;
using System.Windows.Input;

namespace DOTA2EnemiesItemHolder.WINDOWS
{
    public partial class HeroNameScanner : Window
    {
        private HeroNameScannerVM _heroNameScannerVM;

        public HeroNameScanner(MainWindowVM mainWindowVM)
        {
            InitializeComponent();

            _heroNameScannerVM = new HeroNameScannerVM(this, mainWindowVM);

            DataContext = _heroNameScannerVM;
        }

        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }
    }
}
