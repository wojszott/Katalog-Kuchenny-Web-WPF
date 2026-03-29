using Szott.KatalogKuchenny.Core;
using Szott.KatalogKuchenny.Interfaces;

namespace Szott.KatalogKuchenny.DAOMock
{
    public class DAO : IDAO
    {
        private List<IProducer> _producers;
        private List<IProduct> _products;

        public DAO()
        {
            _producers = new List<IProducer>
            {
                new Producer { Id = 1, Name = "Tefal", Country = "Francja" },
                new Producer { Id = 2, Name = "Gerlach", Country = "Polska" },
                new Producer { Id = 3, Name = "Bosch", Country = "Niemcy" },
                new Producer { Id = 4, Name = "Philips", Country = "Holandia" },
                new Producer { Id = 5, Name = "Zelmer", Country = "Polska" },
                new Producer { Id = 6, Name = "Ambition", Country = "Polska" }
            };

            _products = new List<IProduct>
            {
                new Product { Id = 1, ModelName = "Duży Garnek", Category = ItemCategory.Pot, Price = 150.0, ProducerId = 1 },
                new Product { Id = 2, ModelName = "Patelnia Teflon", Category = ItemCategory.Pan, Price = 89.99, ProducerId = 1 },
                new Product { Id = 3, ModelName = "Nóż Szefa Kuchni", Category = ItemCategory.Knife, Price = 120.0, ProducerId = 2 }
            };

            foreach (var product in _products)
            {
                var p = product as Product;
                if (p != null)
                {
                    p.Producer = _producers.FirstOrDefault(pr => pr.Id == p.ProducerId);
                }
            }
        }

        public IEnumerable<IProducer> GetAllProducers() => _producers;
        public IEnumerable<IProduct> GetAllProducts() => _products;

        public void AddProduct(IProduct product)
        {
            var mockProduct = (Product)product;
            mockProduct.Id = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            mockProduct.Producer = _producers.FirstOrDefault(p => p.Id == mockProduct.ProducerId);

            _products.Add(mockProduct);
        }

        public void RemoveProduct(int productId) => _products.RemoveAll(p => p.Id == productId);
        public IProduct CreateNewProduct()
        {
            return new Product();
        }

        public void UpdateProduct(IProduct product)
        {
            var existing = (Product)_products.FirstOrDefault(p => p.Id == product.Id);
            if (existing != null)
            {
                existing.ModelName = product.ModelName;
                existing.Price = product.Price;
                existing.Category = product.Category;
                existing.ProducerId = product.ProducerId;
                existing.Producer = _producers.FirstOrDefault(p => p.Id == product.ProducerId);
            }
        }

        public IProducer CreateNewProducer()
        {
            return new Producer();
        }

        public void AddProducer(IProducer producer)
        {
            producer.Id = _producers.Max(p => p.Id) + 1;
            _producers.Add(producer);
        }
        public void RemoveProducer(int producerId)
        {
            if (_products.Any(p => p.ProducerId == producerId))
            {
                throw new Exception("Nie można usunąć! Producent ma produkty na liście Mock.");
            }

            var prod = _producers.FirstOrDefault(p => p.Id == producerId);
            if (prod != null) _producers.Remove(prod);
        }

        public void UpdateProducer(IProducer producer)
        {
            var existing = _producers.FirstOrDefault(p => p.Id == producer.Id);
            if (existing != null)
            {
                existing.Name = producer.Name;
                existing.Country = producer.Country;
            }
        }

    }
}
