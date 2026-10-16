using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using DOTA2EnemiesItemHolder.WINDOWS;

namespace DOTA2EnemiesItemHolder
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            InventoryScanner inventoryScanner = new InventoryScanner();
            inventoryScanner.Show();

            HeroNameScanner heroNameScanner = new HeroNameScanner();
            heroNameScanner.Show();
        }

        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }
    }
}