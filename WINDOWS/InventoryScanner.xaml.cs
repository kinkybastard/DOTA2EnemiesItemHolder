using System.Windows;
using System.Windows.Input;

namespace DOTA2EnemiesItemHolder.WINDOWS
{
    public partial class InventoryScanner : Window
    {
        // private InventoryScannerVM _inventoryScannerVM;

        public InventoryScanner(MainWindowVM mainWindowVM)
        {
            InitializeComponent();

            // _inventoryScannerVM = new InventoryScannerVM(this, mainWindowVM);

            DataContext = mainWindowVM.InventoryScannerVM;
        }

        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }
    }
}
