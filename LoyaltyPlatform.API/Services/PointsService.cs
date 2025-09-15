using Microsoft.EntityFrameworkCore;
using AutoMapper;
using LoyaltyPlatform.API.Data;
using LoyaltyPlatform.API.Models.DTOs;
using LoyaltyPlatform.API.Models.Entities;

namespace LoyaltyPlatform.API.Services
{
    public class PointsService : IPointsService
    {
        private readonly LoyaltyDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<PointsService> _logger;

        public PointsService(LoyaltyDbContext context, IMapper mapper, ILogger<PointsService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<int> GetAvailablePointsAsync(int memberId)
        {
            var availablePoints = await _context.PointsHistory
                .Where(ph => ph.MemberId == memberId && 
                           ph.ChangeType != ChangeType.Expired && 
                           ph.ChangeType != ChangeType.Redeemed)
                .SumAsync(ph => ph.PointChange);

            return availablePoints;
        }

        public async Task<RedemptionHistoryDto> RedeemPointsAsync(int memberId, RedemptionDto redemptionDto)
        {
            _logger.LogInformation("Processing redemption for member {MemberId}, points: {Points}", 
                memberId, redemptionDto.PointsRedeemed);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Check if member has sufficient points
                var availablePoints = await GetAvailablePointsAsync(memberId);
                
                if (availablePoints < redemptionDto.PointsRedeemed)
                    throw new InvalidOperationException("Insufficient points for redemption.");

                // Create redemption record
                var redemption = _mapper.Map<Redemption>(redemptionDto);
                redemption.Status = RedemptionStatus.Completed;

                _context.Redemptions.Add(redemption);
                await _context.SaveChangesAsync();

                // Create points history entry
                var pointsHistory = new PointsHistory
                {
                    MemberId = memberId,
                    PointChange = -redemptionDto.PointsRedeemed,
                    Balance = availablePoints - redemptionDto.PointsRedeemed,
                    ChangeType = ChangeType.Redeemed,
                    Description = $"Redeemed {redemptionDto.PointsRedeemed} points for {redemptionDto.RewardDescription}"
                };

                _context.PointsHistory.Add(pointsHistory);

                // Update member's total points
                var member = await _context.Members
                    .FirstOrDefaultAsync(m => m.Id == memberId);

                if (member != null)
                {
                    member.TotalPoints -= redemptionDto.PointsRedeemed;
                    member.ModifiedDate = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation("Redemption processed successfully. Redemption ID: {RedemptionId}", redemption.Id);

                return _mapper.Map<RedemptionHistoryDto>(redemption);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<(IEnumerable<RedemptionHistoryDto> Redemptions, int TotalCount)> GetRedemptionHistoryAsync(int memberId, int page = 1, int pageSize = 10)
        {
            var query = _context.Redemptions
                .Where(r => r.MemberId == memberId);

            var totalCount = await query.CountAsync();

            var redemptions = await query
                .OrderByDescending(r => r.RedemptionDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (_mapper.Map<IEnumerable<RedemptionHistoryDto>>(redemptions), totalCount);
        }

        public async Task ExpireOldPointsAsync()
        {
            _logger.LogInformation("Starting points expiration process");

            var twoYearsAgo = DateTime.UtcNow.AddYears(-2);
            
            // Find points that should be expired
            var pointsToExpire = await _context.PointsHistory
                .Where(ph => ph.ChangeType == ChangeType.Earned && 
                           ph.ChangeDate < twoYearsAgo &&
                           !_context.PointsHistory.Any(ph2 => ph2.TransactionId == ph.TransactionId && 
                                                           ph2.ChangeType == ChangeType.Expired))
                .ToListAsync();

            foreach (var point in pointsToExpire)
            {
                // Create expiration entry
                var expirationEntry = new PointsHistory
                {
                    MemberId = point.MemberId,
                    TransactionId = point.TransactionId,
                    PointChange = -point.PointChange,
                    Balance = 0, // This will be calculated properly in a real implementation
                    ChangeType = ChangeType.Expired,
                    Description = $"Points expired from transaction {point.TransactionId}"
                };

                _context.PointsHistory.Add(expirationEntry);
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Expired {Count} point entries", pointsToExpire.Count);
        }

        public async Task<PointsBreakdownDto> GetPointsBreakdownAsync(int memberId)
        {
            var pointsHistory = await _context.PointsHistory
                .Where(ph => ph.MemberId == memberId)
                .OrderByDescending(ph => ph.ChangeDate)
                .ToListAsync();

            var totalPoints = pointsHistory.Sum(ph => ph.PointChange);
            var availablePoints = pointsHistory
                .Where(ph => ph.ChangeType != ChangeType.Expired && ph.ChangeType != ChangeType.Redeemed)
                .Sum(ph => ph.PointChange);
            var redeemedPoints = pointsHistory
                .Where(ph => ph.ChangeType == ChangeType.Redeemed)
                .Sum(ph => Math.Abs(ph.PointChange));
            var expiredPoints = pointsHistory
                .Where(ph => ph.ChangeType == ChangeType.Expired)
                .Sum(ph => Math.Abs(ph.PointChange));

            var breakdown = new PointsBreakdownDto
            {
                MemberId = memberId,
                TotalPoints = totalPoints,
                AvailablePoints = availablePoints,
                RedeemedPoints = redeemedPoints,
                ExpiredPoints = expiredPoints,
                RecentHistory = _mapper.Map<List<PointsHistoryDto>>(pointsHistory.Take(10))
            };

            return breakdown;
        }
    }
}
