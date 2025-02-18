using DataStorage.Contexts;
using DataStorage.Entities;


namespace DataStorage.Repositories
{
    public class StatusTypeRepository(DataContext context) : BaseRepository<StatusTypeEntity>(context)
    {
    }
}
