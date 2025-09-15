using LoyaltyPlatform.API.Models.Entities;

namespace LoyaltyPlatform.API.Models.DTOs
{
    public class TransactionDto
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public int PointsEarned { get; set; }
        public TransactionType TransactionType { get; set; }
        public string? Description { get; set; }
        public string? StoreLocation { get; set; }
    }

    public class CreateTransactionDto
    {
        public int MemberId { get; set; }
        public decimal Amount { get; set; }
        public TransactionType TransactionType { get; set; }
        public string? Description { get; set; }
        public string? StoreLocation { get; set; }
    }

    public class TransactionSummaryDto
    {
        public int MemberId { get; set; }
        public decimal TotalSpent { get; set; }
        public int TotalPointsEarned { get; set; }
        public int TransactionCount { get; set; }
        public DateTime? LastTransactionDate { get; set; }
    }
}
