namespace Szott.KatalogKuchenny.Interfaces
{
    public interface IDAO
    {
        //Products
        IEnumerable<IProduct> GetAllProducts();
        IProduct CreateNewProduct();

        void AddProduct(IProduct product);
        void RemoveProduct(int productId);
        void UpdateProduct(IProduct product);

        //Procents
        IEnumerable<IProducer> GetAllProducers();
        IProducer CreateNewProducer();
        void AddProducer(IProducer producer);
        void RemoveProducer(int producerId);
        void UpdateProducer(IProducer producer);


    }
}
