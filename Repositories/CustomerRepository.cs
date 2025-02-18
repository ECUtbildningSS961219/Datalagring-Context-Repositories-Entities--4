using DataStorage.Contexts;
using DataStorage.Entities;


namespace DataStorage.Repositories
{
    public class CustomerRepository(DataContext context) : BaseRepository<CustomerEntity>(context)
    {
    }
}