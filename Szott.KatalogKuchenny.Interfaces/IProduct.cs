using Szott.KatalogKuchenny.Core;

namespace Szott.KatalogKuchenny.Interfaces
{
    public interface IProduct
    {
        int Id { get; set; }
        string ModelName { get; set; }
        double Price { get; set; }
        int ProducerId { get; set; }
        ItemCategory Category { get; set; }

        IProducer Producer { get; }
    }
}
