using System.Windows;
using System.Windows.Input;

namespace DOTA2EnemiesItemHolder.WINDOWS
{
    public partial class SpellScanner : Window
    {
        public SpellScanner(MainWindowVM mainWindowVM)
        {
            InitializeComponent();

            DataContext = mainWindowVM.InventoryScannerVM;
        }

        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }
    }
}
