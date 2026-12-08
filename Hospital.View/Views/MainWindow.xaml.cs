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

namespace Hospital.View.Views
{
    /// <summary>Главное окно. Логики нет: DataContext назначает ViewManager.</summary>
    public partial class MainWindow : ViewBase
    {
        /// <summary>Создаёт окно.</summary>
        public MainWindow()
        {
            InitializeComponent();
        }
    }
}