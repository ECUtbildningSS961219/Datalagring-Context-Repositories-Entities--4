using DataStorage.Contexts;
using DataStorage.Entities;


namespace DataStorage.Repositories
{
    public class UserRepository(DataContext context) : BaseRepository<UserEntity>(context)
    {
    }

}
