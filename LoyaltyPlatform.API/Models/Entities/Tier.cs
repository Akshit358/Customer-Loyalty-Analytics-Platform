using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoyaltyPlatform.API.Models.Entities
{
    public class Tier
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int MinimumPoints { get; set; }

        [MaxLength(1000)]
        public string? Benefits { get; set; }

        [Required]
        [Column(TypeName = "decimal(3,2)")]
        public decimal Multiplier { get; set; } = 1.0m;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime ModifiedDate { get; set; } = DateTime.UtcNow;
    }
}
