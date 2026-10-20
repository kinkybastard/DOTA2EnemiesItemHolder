using System.Windows.Controls;

namespace DOTA2EnemiesItemHolder.PAGES
{
    public partial class SettingsPage : Page
    {
        public SettingsPage(MainWindowVM mainWindowVM)
        {
            InitializeComponent();

            DataContext = new SettingsPageVM(mainWindowVM);
        }
    }
}
