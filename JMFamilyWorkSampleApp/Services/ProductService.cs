using JMFamilyWorkSampleApp.Models;
using Microsoft.Extensions.Caching.Memory;
using System.Linq;


namespace JMFamilyWorkSampleApp.Services
{
    public class ProductService
    {
        private readonly IMemoryCache _cache;
        private const string CacheKey = "product_list";
        public ProductService(IMemoryCache memoryCache)
        {
            _cache = memoryCache;
        }

        private List<Product> GetCache()
        {
            if (!_cache.TryGetValue(CacheKey, out List<Product> products))
            {
                products = new List<Product>();
                _cache.Set(CacheKey, products);
            }

            return products;
        }

        public List<Product> GetAll()
        {
            return GetCache();
        }

        public Product Get(int id)
        {
            return GetCache().FirstOrDefault(x => x.Id == id);
        }

        public void Add(Product product)
        {
            var list = GetCache();
            product.Id = list.Count == 0 ? 1 : list.Max(x => x.Id) + 1;
            list.Add(product);
        }

        public void Update(Product product)
        {
            var list = GetCache();
            var item = list.FirstOrDefault(x => x.Id == product.Id);

            if (item != null)
            {
                item.ProductName = product.ProductName;
                item.ProductPrice = product.ProductPrice;
            }
        }

        public void Delete(int id)
        {
            var list = GetCache();
            var item = list.FirstOrDefault(x => x.Id == id);

            if (item != null)
                list.Remove(item);
        }
    }
}
