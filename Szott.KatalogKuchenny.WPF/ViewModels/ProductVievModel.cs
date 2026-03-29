using System.ComponentModel;
using Szott.KatalogKuchenny.Core;
using Szott.KatalogKuchenny.Interfaces;

namespace Szott.KatalogKuchenny.WPF.ViewModels
{
    public class ProductViewModel : IDataErrorInfo
    {
        public string ModelName { get; set; }
        public double Price { get; set; }
        public ItemCategory Category { get; set; }
        public List<ItemCategory> Categories { get; } = Enum.GetValues(typeof(ItemCategory)).Cast<ItemCategory>().ToList();
        public List<IProducer> Producers { get; set; }
        public IProducer SelectedProducer { get; set; }

        public ProductViewModel(IProduct product, IEnumerable<IProducer> producers)
        {
            ModelName = product.ModelName;
            Category = product.Category;
            Price = product.Price;
            Producers = producers.ToList();
        }

        // Logika Walidacji
        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                if (columnName == nameof(ModelName))
                {
                    if (string.IsNullOrWhiteSpace(ModelName))
                    {
                        return "Nazwa modelu jest wymagana!";
                    }
                    if ((ModelName.Length < 3))
                    {
                        return "Nazwa modelu musi być dłuższa niż 3!";
                    }
                }
                if (columnName == nameof(Price) && Price <= 0)
                    return "Cena musi być większa od 0!";
                if (columnName == nameof(SelectedProducer) && SelectedProducer == null)
                    return "Musisz wybrać producenta!";
                return string.Empty;
            }
        }
    }
}
