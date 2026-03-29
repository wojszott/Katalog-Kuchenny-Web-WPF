using System.Windows;
using Szott.KatalogKuchenny.WPF.ViewModels;

namespace Szott.KatalogKuchenny.WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            this.DataContext = new MainViewModel();
        }
    }
}