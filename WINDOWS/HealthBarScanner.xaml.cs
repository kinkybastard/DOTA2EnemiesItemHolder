using System.Windows;
using System.Windows.Input;

namespace DOTA2EnemiesItemHolder.WINDOWS
{
    public partial class HealthBarScanner : Window
    {
        // private HealthBarScannerVM _healthBarScannerVM;

        public HealthBarScanner(MainWindowVM mainWindowVM)
        {
            InitializeComponent();

            // _healthBarScannerVM = new HealthBarScannerVM(this, mainWindowVM);

            DataContext = mainWindowVM.HealthBarScannerVM;
        }

        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }
    }
}
