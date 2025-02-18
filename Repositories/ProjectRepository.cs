using DataStorage.Contexts;
using DataStorage.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataStorage.Repositories
{
    public class ProjectRepository(DataContext context) : BaseRepository<ProjectEntity>(context)
    {
        public async Task<IEnumerable<ProjectEntity>> GetAllWithCustomersAsync()
        {
            return await GetAllWithIncludesAsync(
                p => p.Customer,
                p => p.Product,
                p => p.StatusType,
                p => p.User
            );
        }
    }
}
