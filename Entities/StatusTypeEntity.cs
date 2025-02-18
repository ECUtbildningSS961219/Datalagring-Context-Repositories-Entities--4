using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataStorage.Entities
{
    public class StatusTypeEntity
    {
        [Key]
        public int Id { get; set; }
        public string Statusname { get; set; } = null!;
    }
}
