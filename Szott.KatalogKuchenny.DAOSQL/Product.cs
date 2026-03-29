using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Szott.KatalogKuchenny.Core;
using Szott.KatalogKuchenny.DAOSQL;
using Szott.KatalogKuchenny.Interfaces;

public class Product : IProduct, INotifyPropertyChanged
{
    public int Id { get; set; }

    private string _modelName;
    private double _price;
    private ItemCategory _category;

    [Required(ErrorMessage = "Model jest wymagany")]
    [MinLength(3, ErrorMessage = "Model musi mieć minimum 3 znaki")]
    public string ModelName
    {
        get => _modelName;
        set { _modelName = value; OnPropertyChanged(nameof(ModelName)); }
    }

    [Range(0.01, 10000, ErrorMessage = "Cena musi być większa od 0")]
    public double Price
    {
        get => _price;
        set { _price = value; OnPropertyChanged(nameof(Price)); }
    }

    [Required(ErrorMessage = "Wybierz kategorię")]
    public ItemCategory Category
    {
        get => _category;
        set { _category = value; OnPropertyChanged(nameof(Category)); }
    }

    [Range(1, int.MaxValue, ErrorMessage = "Musisz wybrać producenta")]
    public int ProducerId { get; set; }

    public virtual Producer Producer { get; set; }

    IProducer IProduct.Producer => this.Producer;

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}