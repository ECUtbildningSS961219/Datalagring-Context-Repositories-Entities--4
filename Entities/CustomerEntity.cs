using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DataStorage.Entities
{
    public class CustomerEntity
    {
        [Key]
        public int Id { get; set; }
        public string CustomerName { get; set; } = null!;

        public ICollection<ProjectEntity> Projects { get; set; } = new List<ProjectEntity>();
    }
}
