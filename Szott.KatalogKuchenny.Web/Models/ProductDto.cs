using System.ComponentModel.DataAnnotations;
using Szott.KatalogKuchenny.Core;

namespace Szott.KatalogKuchenny.Web.Models
{
    public class ProductDto
    {
        [Required(ErrorMessage = "Model jest wymagany")]
        [MinLength(3, ErrorMessage = "Minimum 3 znaki")]
        public string ModelName { get; set; }

        [Range(0.01, 10000, ErrorMessage = "Cena musi być dodatnia")]
        public double Price { get; set; }

        [Required(ErrorMessage = "Wybierz kategorię")]
        public ItemCategory Category { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Wybierz producenta")]
        public int ProducerId { get; set; }
    }
}
