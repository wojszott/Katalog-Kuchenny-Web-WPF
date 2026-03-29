using System.ComponentModel.DataAnnotations;
using Szott.KatalogKuchenny.Interfaces;

namespace Szott.KatalogKuchenny.DAOSQL
{
    public class Producer : IProducer
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa producenta jest wymagana")]
        [MinLength(2, ErrorMessage = "Nazwa musi mieć co najmniej 2 znaki")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Kraj pochodzenia jest wymagany")]
        public string Country { get; set; }

        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
