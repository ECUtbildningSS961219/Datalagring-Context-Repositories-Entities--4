using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataStorage.Entities
{
    public class ProjectEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string ProjectNumber { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime StartDate { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime EndDate { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public virtual CustomerEntity Customer { get; set; } = null!;

        [Required]
        public int StatusId { get; set; }

        [ForeignKey("StatusId")]
        public virtual StatusTypeEntity StatusType { get; set; } = null!;

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual UserEntity User { get; set; } = null!;

        [Required]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual ProductEntity Product { get; set; } = null!;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; } = 0.0m;

        public ProjectEntity()
        {
            if (string.IsNullOrEmpty(ProjectNumber))
            {
                ProjectNumber = GenerateProjectNumber();
            }
        }

        private static string GenerateProjectNumber()
        {
            return $"P-{new Random().Next(100, 999)}";
        }
    }
}
