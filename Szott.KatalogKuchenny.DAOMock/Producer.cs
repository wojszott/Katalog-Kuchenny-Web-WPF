using Szott.KatalogKuchenny.Interfaces;

namespace Szott.KatalogKuchenny.DAOMock
{
    public class Producer : IProducer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
    }
}
