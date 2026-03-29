using Microsoft.EntityFrameworkCore;
using Szott.KatalogKuchenny.Interfaces;

namespace Szott.KatalogKuchenny.DAOSQL
{
    public class DAO : IDAO
    {
        private readonly KuchennyContext _context;

        public DAO()
        {
            _context = new KuchennyContext();
            _context.Database.EnsureCreated();

            if (!_context.Producers.Any())
            {
                _context.Producers.Add(new Producer { Name = "Tefal", Country = "Francja" });
                _context.Producers.Add(new Producer { Name = "Gerlach", Country = "Polska" });
                _context.Producers.Add(new Producer { Name = "Bosch", Country = "Niemcy" });
                _context.SaveChanges();
            }
        }

        public IEnumerable<IProduct> GetAllProducts() => _context.Products.ToList();
        public IEnumerable<IProducer> GetAllProducers() => _context.Producers.ToList();

        public IProduct CreateNewProduct() => new Product();
        public IProducer CreateNewProducer() => new Producer();

        public void AddProduct(IProduct product)
        {
            _context.Products.Add((Product)product);
            _context.SaveChanges();
        }

        public void RemoveProduct(int productId)
        {
            var prod = _context.Products.Find(productId);
            if (prod != null)
            {
                _context.Products.Remove(prod);
                _context.SaveChanges();
            }
        }

        public void UpdateProduct(IProduct product)
        {
            _context.SaveChanges();
        }

        public void AddProducer(IProducer producer)
        {
            _context.Producers.Add((Producer)producer);
            _context.SaveChanges();
        }
        public void UpdateProducer(IProducer producer)
        {
            _context.SaveChanges();
        }

        public void RemoveProducer(int producerId)
        {
            bool hasProducts = _context.Products.AsNoTracking().Any(p => p.ProducerId == producerId);

            if (hasProducts)
            {
                throw new Exception("Nie można usunąć producenta, który posiada przypisane produkty!");
            }

            var producer = _context.Producers.Find(producerId);
            if (producer != null)
            {
                _context.Producers.Remove(producer);
                _context.SaveChanges();
            }
        }

    }
}
