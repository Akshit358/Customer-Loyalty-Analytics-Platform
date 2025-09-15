using LoyaltyPlatform.API.Models.Entities;

namespace LoyaltyPlatform.API.Models.DTOs
{
    public class PointsBreakdownDto
    {
        public int MemberId { get; set; }
        public int TotalPoints { get; set; }
        public int AvailablePoints { get; set; }
        public int RedeemedPoints { get; set; }
        public int ExpiredPoints { get; set; }
        public List<PointsHistoryDto> RecentHistory { get; set; } = new List<PointsHistoryDto>();
    }

    public class PointsHistoryDto
    {
        public int Id { get; set; }
        public int PointChange { get; set; }
        public int Balance { get; set; }
        public DateTime ChangeDate { get; set; }
        public ChangeType ChangeType { get; set; }
        public string? Description { get; set; }
    }

    public class RedemptionDto
    {
        public int MemberId { get; set; }
        public int PointsRedeemed { get; set; }
        public string RewardDescription { get; set; } = string.Empty;
    }

    public class RedemptionHistoryDto
    {
        public int Id { get; set; }
        public DateTime RedemptionDate { get; set; }
        public int PointsRedeemed { get; set; }
        public string RewardDescription { get; set; } = string.Empty;
        public RedemptionStatus Status { get; set; }
    }
}
