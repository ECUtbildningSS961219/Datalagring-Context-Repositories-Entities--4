using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataStorage.Entities
{
    public class ProductEntity
    {
        [Key]
        public int Id { get; set; }
        public string ProductName { get; set; } = null!;
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public int? CustomerId { get; set; }
        public CustomerEntity? Customer { get; set; }
    }
}
