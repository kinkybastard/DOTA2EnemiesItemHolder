using System.Windows.Controls;

namespace DOTA2EnemiesItemHolder.PAGES
{
    public partial class SettingsPage : Page
    {
        public SettingsPage(MainWindow mainWindow)
        {
            InitializeComponent();

            DataContext = new SettingsPageVM(mainWindow);
        }
    }
}
