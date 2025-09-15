using LoyaltyPlatform.API.Models.DTOs;

namespace LoyaltyPlatform.API.Services
{
    public interface ITransactionService
    {
        Task<TransactionDto> ProcessTransactionAsync(CreateTransactionDto transactionDto);
        Task<(IEnumerable<TransactionDto> Transactions, int TotalCount)> GetMemberTransactionsAsync(int memberId, DateTime? from = null, DateTime? to = null, int page = 1, int pageSize = 10);
        Task<TransactionDto?> GetTransactionByIdAsync(int transactionId);
        Task<bool> ProcessRefundAsync(int transactionId);
        Task<TransactionSummaryDto> GetTransactionSummaryAsync(int memberId);
    }
}
