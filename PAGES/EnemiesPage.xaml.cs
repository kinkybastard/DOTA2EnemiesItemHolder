using System.Windows.Controls;

namespace DOTA2EnemiesItemHolder.PAGES
{
    public partial class EnemiesPage : Page
    {
        public EnemiesPage(EnemiesPageVM _enemiesPageVM)
        {
            InitializeComponent();

            DataContext = _enemiesPageVM;

        }
    }
}
