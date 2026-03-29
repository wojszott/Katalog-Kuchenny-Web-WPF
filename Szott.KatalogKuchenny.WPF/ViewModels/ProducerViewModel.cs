using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using Szott.KatalogKuchenny.Interfaces;
using Szott.KatalogKuchenny.WPF.Commands;

namespace Szott.KatalogKuchenny.WPF.ViewModels
{
    public class ProducerListViewModel : INotifyPropertyChanged
    {
        private BLC.BLC _blc;
        public ObservableCollection<IProducer> Producers { get; set; }
        public IProducer SelectedProducer { get; set; }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        public ProducerListViewModel(BLC.BLC blc)
        {
            _blc = blc;
            Producers = new ObservableCollection<IProducer>(_blc.Dao.GetAllProducers());

            AddCommand = new RelayCommand(obj => {
                var newProducer = _blc.Dao.CreateNewProducer();
                var dialog = new ProducerWindow(newProducer);
                if (dialog.ShowDialog() == true)
                {
                    _blc.Dao.AddProducer(newProducer);
                    Producers.Add(newProducer);
                }
            });

            DeleteCommand = new RelayCommand(obj => {
                try
                {
                    _blc.Dao.RemoveProducer(SelectedProducer.Id);
                    Producers.Remove(SelectedProducer);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }, obj => SelectedProducer != null);
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
