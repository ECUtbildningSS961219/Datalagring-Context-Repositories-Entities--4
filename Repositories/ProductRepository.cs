using DataStorage.Contexts;
using DataStorage.Entities;

namespace DataStorage.Repositories
{
    public class ProductRepository(DataContext context) : BaseRepository<ProductEntity>(context)
    {
    }
}