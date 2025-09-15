using LoyaltyPlatform.API.Models.DTOs;

namespace LoyaltyPlatform.API.Services
{
    public interface IPointsService
    {
        Task<int> GetAvailablePointsAsync(int memberId);
        Task<RedemptionHistoryDto> RedeemPointsAsync(int memberId, RedemptionDto redemptionDto);
        Task<(IEnumerable<RedemptionHistoryDto> Redemptions, int TotalCount)> GetRedemptionHistoryAsync(int memberId, int page = 1, int pageSize = 10);
        Task ExpireOldPointsAsync();
        Task<PointsBreakdownDto> GetPointsBreakdownAsync(int memberId);
    }
}
