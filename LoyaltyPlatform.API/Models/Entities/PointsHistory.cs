using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoyaltyPlatform.API.Models.Entities
{
    public enum ChangeType
    {
        Earned = 1,
        Redeemed = 2,
        Expired = 3,
        Adjusted = 4,
        Refunded = 5
    }

    public class PointsHistory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MemberId { get; set; }

        public int? TransactionId { get; set; }

        [Required]
        public int PointChange { get; set; }

        [Required]
        public int Balance { get; set; }

        [Required]
        public DateTime ChangeDate { get; set; } = DateTime.UtcNow;

        [Required]
        public ChangeType ChangeType { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("MemberId")]
        public virtual Member Member { get; set; } = null!;

        [ForeignKey("TransactionId")]
        public virtual Transaction? Transaction { get; set; }
    }
}
