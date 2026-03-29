using System.ComponentModel.DataAnnotations;

namespace Szott.KatalogKuchenny.Web.Models
{
    public class ProducerDto
    {
        [Required(ErrorMessage = "Nazwa producenta jest wymagana.")]
        [MinLength(2, ErrorMessage = "Nazwa musi mieć co najmniej 2 znaki.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Kraj pochodzenia jest wymagany.")]
        public string Country { get; set; }
    }
}
