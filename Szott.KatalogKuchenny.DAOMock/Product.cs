using System.ComponentModel;
using Szott.KatalogKuchenny.Core;
using Szott.KatalogKuchenny.Interfaces;

namespace Szott.KatalogKuchenny.DAOMock
{
    public class Product : IProduct
    {
        public int Id { get; set; }
        public string ModelName { get; set; }
        public double Price { get; set; }
        public int ProducerId { get; set; }
        public ItemCategory Category { get; set; }

        public IProducer Producer { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
