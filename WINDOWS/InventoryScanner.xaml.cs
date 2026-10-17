using System.Windows;
using System.Windows.Input;

namespace DOTA2EnemiesItemHolder.WINDOWS
{
    public partial class InventoryScanner : Window
    {
        public InventoryScanner()
        {
            InitializeComponent();
        }

        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }
    }
}
