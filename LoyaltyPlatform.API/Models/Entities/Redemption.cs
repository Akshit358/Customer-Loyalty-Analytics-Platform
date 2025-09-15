using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoyaltyPlatform.API.Models.Entities
{
    public enum RedemptionStatus
    {
        Pending = 1,
        Completed = 2,
        Cancelled = 3,
        Expired = 4
    }

    public class Redemption
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MemberId { get; set; }

        [Required]
        public DateTime RedemptionDate { get; set; } = DateTime.UtcNow;

        [Required]
        public int PointsRedeemed { get; set; }

        [Required]
        [MaxLength(500)]
        public string RewardDescription { get; set; } = string.Empty;

        [Required]
        public RedemptionStatus Status { get; set; } = RedemptionStatus.Pending;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime ModifiedDate { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("MemberId")]
        public virtual Member Member { get; set; } = null!;
    }
}
