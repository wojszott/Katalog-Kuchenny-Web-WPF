using System.Text;
using System.Windows;
using Szott.KatalogKuchenny.Interfaces;

namespace Szott.KatalogKuchenny.WPF
{
    /// <summary>
    /// Logika interakcji dla klasy ProducerWindow.xaml
    /// </summary>
    public partial class ProducerWindow : Window
    {
        public ProducerWindow(IProducer producer)
        {
            InitializeComponent();
            DataContext = producer;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var p = (IProducer)DataContext;
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(p.Name) || p.Name.Length < 2)
            {
                errors.AppendLine("Nazwa producenta musi mieć min. 2 znaki.");
            }

            if (string.IsNullOrWhiteSpace(p.Country))
            {
                errors.AppendLine("Kraj pochodzenia nie może być pusty.");
            }

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Błąd walidacji", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
        }
    }
}
