namespace GameStore.Repositories
{
    public class ProductListRepository : IProduct
    {
        private List<Product> products;
        public ProductListRepository()
        {
            products = new List<Product>();
        }


        public void AddProduct(Product product)
        {
            products.Add(product);
        }

        public void DeleteProduct(Product product)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return products;
        }

        public Product GetProduct(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateAll(Product[] products)
        {
            throw new NotImplementedException();
        }

        public void UpdateProduct(Product product)
        {
            throw new NotImplementedException();
        }
    }
}
