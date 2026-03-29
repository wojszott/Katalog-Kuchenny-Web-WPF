using System.Windows;
using Szott.KatalogKuchenny.WPF.ViewModels;

namespace Szott.KatalogKuchenny.WPF
{
    /// <summary>
    /// Logika interakcji dla klasy ProductWindow.xaml
    /// </summary>
    public partial class ProductWindow : Window
    {
        public ProductWindow()
        {
            InitializeComponent();
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is ProductViewModel vm)
            {
                if (!string.IsNullOrEmpty(vm[nameof(vm.ModelName)]) ||
                    !string.IsNullOrEmpty(vm[nameof(vm.Price)]) ||
                    vm.SelectedProducer == null)
                {
                    MessageBox.Show("Popraw błędy w formularzu.", "Walidacja", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                DialogResult = true;
            }
        }
    }
}
