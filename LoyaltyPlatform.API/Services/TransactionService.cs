using Microsoft.EntityFrameworkCore;
using AutoMapper;
using LoyaltyPlatform.API.Data;
using LoyaltyPlatform.API.Models.DTOs;
using LoyaltyPlatform.API.Models.Entities;

namespace LoyaltyPlatform.API.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly LoyaltyDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<TransactionService> _logger;
        private readonly IPointsService _pointsService;

        public TransactionService(LoyaltyDbContext context, IMapper mapper, ILogger<TransactionService> logger, IPointsService pointsService)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
            _pointsService = pointsService;
        }

        public async Task<TransactionDto> ProcessTransactionAsync(CreateTransactionDto transactionDto)
        {
            _logger.LogInformation("Processing transaction for member {MemberId}", transactionDto.MemberId);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Verify member exists
                var member = await _context.Members
                    .FirstOrDefaultAsync(m => m.Id == transactionDto.MemberId);

                if (member == null)
                    throw new KeyNotFoundException("Member not found.");

                if (!member.IsActive)
                    throw new InvalidOperationException("Member is not active.");

                // Get member's current tier for multiplier
                var tier = await _context.Tiers
                    .FirstOrDefaultAsync(t => t.Name == member.CurrentTier);

                var multiplier = tier?.Multiplier ?? 1.0m;

                // Calculate points (1 point per $1, multiplied by tier multiplier)
                var pointsEarned = (int)(transactionDto.Amount * multiplier);

                // Create transaction
                var transactionEntity = _mapper.Map<Transaction>(transactionDto);
                transactionEntity.PointsEarned = pointsEarned;

                _context.Transactions.Add(transactionEntity);
                await _context.SaveChangesAsync();

                // Update member's total points
                member.TotalPoints += pointsEarned;
                member.ModifiedDate = DateTime.UtcNow;

                // Create points history entry
                var pointsHistory = new PointsHistory
                {
                    MemberId = member.Id,
                    TransactionId = transactionEntity.Id,
                    PointChange = pointsEarned,
                    Balance = member.TotalPoints,
                    ChangeType = ChangeType.Earned,
                    Description = $"Earned {pointsEarned} points from {transactionDto.TransactionType} transaction"
                };

                _context.PointsHistory.Add(pointsHistory);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation("Transaction processed successfully. Transaction ID: {TransactionId}, Points Earned: {PointsEarned}", 
                    transactionEntity.Id, pointsEarned);

                return _mapper.Map<TransactionDto>(transactionEntity);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<(IEnumerable<TransactionDto> Transactions, int TotalCount)> GetMemberTransactionsAsync(int memberId, DateTime? from = null, DateTime? to = null, int page = 1, int pageSize = 10)
        {
            var query = _context.Transactions
                .Where(t => t.MemberId == memberId);

            if (from.HasValue)
                query = query.Where(t => t.TransactionDate >= from.Value);

            if (to.HasValue)
                query = query.Where(t => t.TransactionDate <= to.Value);

            var totalCount = await query.CountAsync();

            var transactions = await query
                .OrderByDescending(t => t.TransactionDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (_mapper.Map<IEnumerable<TransactionDto>>(transactions), totalCount);
        }

        public async Task<TransactionDto?> GetTransactionByIdAsync(int transactionId)
        {
            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t => t.Id == transactionId);

            return transaction != null ? _mapper.Map<TransactionDto>(transaction) : null;
        }

        public async Task<bool> ProcessRefundAsync(int transactionId)
        {
            _logger.LogInformation("Processing refund for transaction {TransactionId}", transactionId);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var originalTransaction = await _context.Transactions
                    .FirstOrDefaultAsync(t => t.Id == transactionId);

                if (originalTransaction == null)
                    return false;

                if (originalTransaction.TransactionType == TransactionType.Refund)
                    throw new InvalidOperationException("Transaction is already a refund.");

                // Create refund transaction
                var refundTransaction = new Transaction
                {
                    MemberId = originalTransaction.MemberId,
                    Amount = -originalTransaction.Amount,
                    PointsEarned = -originalTransaction.PointsEarned,
                    TransactionType = TransactionType.Refund,
                    Description = $"Refund for transaction {transactionId}",
                    StoreLocation = originalTransaction.StoreLocation
                };

                _context.Transactions.Add(refundTransaction);

                // Update member's total points
                var member = await _context.Members
                    .FirstOrDefaultAsync(m => m.Id == originalTransaction.MemberId);

                if (member != null)
                {
                    member.TotalPoints -= originalTransaction.PointsEarned;
                    member.ModifiedDate = DateTime.UtcNow;

                    // Create points history entry for refund
                    var pointsHistory = new PointsHistory
                    {
                        MemberId = member.Id,
                        TransactionId = refundTransaction.Id,
                        PointChange = -originalTransaction.PointsEarned,
                        Balance = member.TotalPoints,
                        ChangeType = ChangeType.Refunded,
                        Description = $"Refunded {originalTransaction.PointsEarned} points from transaction {transactionId}"
                    };

                    _context.PointsHistory.Add(pointsHistory);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation("Refund processed successfully for transaction {TransactionId}", transactionId);

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<TransactionSummaryDto> GetTransactionSummaryAsync(int memberId)
        {
            var transactions = await _context.Transactions
                .Where(t => t.MemberId == memberId)
                .ToListAsync();

            var summary = new TransactionSummaryDto
            {
                MemberId = memberId,
                TotalSpent = transactions.Where(t => t.TransactionType != TransactionType.Refund).Sum(t => t.Amount),
                TotalPointsEarned = transactions.Where(t => t.TransactionType != TransactionType.Refund).Sum(t => t.PointsEarned),
                TransactionCount = transactions.Count,
                LastTransactionDate = transactions.OrderByDescending(t => t.TransactionDate).FirstOrDefault()?.TransactionDate
            };

            return summary;
        }
    }
}
