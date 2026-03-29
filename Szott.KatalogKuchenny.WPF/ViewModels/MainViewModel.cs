using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Configuration;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using Szott.KatalogKuchenny.Interfaces;
using Szott.KatalogKuchenny.WPF.Commands;

namespace Szott.KatalogKuchenny.WPF.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly BLC.BLC _blc;
        public ObservableCollection<IProduct> Products { get; set; }
        public ObservableCollection<IProducer> Producers { get; set; }

        public ICollectionView ProductsView { get; set; }

        private IProduct _selectedProduct;
        public IProduct SelectedProduct
        {
            get => _selectedProduct;
            set { _selectedProduct = value; OnPropertyChanged(nameof(SelectedProduct)); }
        }

        private IProducer _selectedProducer;
        public IProducer SelectedProducer
        {
            get => _selectedProducer;
            set { _selectedProducer = value; OnPropertyChanged(nameof(SelectedProducer)); }
        }

        public ICommand DeleteCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }

        public ICommand AddProducerCommand { get; }
        public ICommand DeleteProducerCommand { get; }

        public ICommand ManageProducersCommand { get; }

        public MainViewModel()
        {
            string libraryName = ConfigurationManager.AppSettings["DAODll"];
            _blc = new BLC.BLC(libraryName);
            Products = new ObservableCollection<IProduct>(_blc.Dao.GetAllProducts());

            // Tworzymy widok na podstawie kolekcji
            ProductsView = CollectionViewSource.GetDefaultView(Products);

            // Definiujemy zasadę filtrowania
            ProductsView.Filter = (obj) =>
            {
                if (string.IsNullOrWhiteSpace(FilterText)) return true;
                var product = obj as IProduct;
                return product.ModelName.Contains(FilterText, StringComparison.OrdinalIgnoreCase);
            };

            // Komenda usuwania
            DeleteCommand = new RelayCommand(
                obj => {
                    _blc.Dao.RemoveProduct(SelectedProduct.Id);
                    Products.Remove(SelectedProduct);
                    StatusMessage = "Usunięto produkt.";
                },
                obj => SelectedProduct != null
            );

            AddCommand = new RelayCommand(obj => {
                IProduct newProductTemplate = _blc.Dao.CreateNewProduct();
                // Pobieramy producentów z bazy przez BLC
                var producers = _blc.Dao.GetAllProducers();

                var dialog = new ProductWindow();
                // Przekazujemy produkt i listę producentów do VM
                var vm = new ProductViewModel(newProductTemplate, producers);
                dialog.DataContext = vm;

                if (dialog.ShowDialog() == true)
                {
                    newProductTemplate.ModelName = vm.ModelName;
                    newProductTemplate.Category = vm.Category;
                    newProductTemplate.Price = vm.Price;

                    // Przypisujemy Id wybranego producenta
                    if (vm.SelectedProducer != null)
                    {
                        newProductTemplate.ProducerId = vm.SelectedProducer.Id;
                    }
                    StatusMessage = "Zapisano pomyślnie o " + DateTime.Now.ToShortTimeString();
                    _blc.Dao.AddProduct(newProductTemplate);
                    Products.Add(newProductTemplate);
                }
            });

            EditCommand = new RelayCommand(obj => {
                // 1. Przygotuj dane
                var producers = _blc.Dao.GetAllProducers();

                // 2. Otwórz okno
                var dialog = new ProductWindow();
                var vm = new ProductViewModel(SelectedProduct, producers);

                // 3. Ustaw aktualnego producenta w ComboBoxie
                vm.SelectedProducer = producers.FirstOrDefault(p => p.Id == SelectedProduct.ProducerId);

                dialog.DataContext = vm;
                dialog.Title = "Edycja produktu: " + SelectedProduct.ModelName;

                if (dialog.ShowDialog() == true)
                {
                    // 4. Przepisujemy zmienione dane z VM do modelu
                    SelectedProduct.ModelName = vm.ModelName;
                    SelectedProduct.Price = vm.Price;
                    SelectedProduct.Category = vm.Category;
                    SelectedProduct.ProducerId = vm.SelectedProducer?.Id ?? 0;

                    // 5. Zapisujemy w bazie
                    _blc.Dao.UpdateProduct(SelectedProduct);

                    // 6. Odświeżamy widok
                    ProductsView.Refresh();
                    StatusMessage = "Zaktualizowano: " + SelectedProduct.ModelName;
                }
            }, obj => SelectedProduct != null);

            Producers = new ObservableCollection<IProducer>(_blc.Dao.GetAllProducers());

            AddProducerCommand = new RelayCommand(obj =>
            {
                // 1. Tworzymy nowy obiekt producenta przez BLC
                var newProducer = _blc.Dao.CreateNewProducer();

                // 2. Otwieramy okno
                var dialog = new ProducerWindow(newProducer);

                // Ustawienie właściciela okna
                dialog.Owner = App.Current.MainWindow;

                if (dialog.ShowDialog() == true)
                {
                    _blc.Dao.AddProducer(newProducer);
                    Producers.Add(newProducer);

                    StatusMessage = $"Dodano producenta: {newProducer.Name}";
                }
            });

            DeleteProducerCommand = new RelayCommand(obj => {
                try
                {
                    _blc.Dao.RemoveProducer(SelectedProducer.Id);
                    Producers.Remove(SelectedProducer);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Nie można usunąć producenta: " + ex.Message);
                }
            }, obj => SelectedProducer != null);

            ManageProducersCommand = new RelayCommand(obj => {
                var producersListWindow = new ProducerList(_blc);
                producersListWindow.Owner = App.Current.MainWindow;
                producersListWindow.ShowDialog();

                OnPropertyChanged(nameof(StatusMessage));
            });
        }

        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public event PropertyChangedEventHandler PropertyChanged;

        private string _filterText;
        public string FilterText
        {
            get => _filterText;
            set
            {
                _filterText = value;
                OnPropertyChanged(nameof(FilterText));
                ApplyFilter();
            }
        }

        private void ApplyFilter()
        {
            ProductsView.Refresh();
        }

        private string _statusMessage;
        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(nameof(StatusMessage)); }
        }
    }
}
