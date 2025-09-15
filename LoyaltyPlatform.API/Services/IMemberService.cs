using LoyaltyPlatform.API.Models.DTOs;

namespace LoyaltyPlatform.API.Services
{
    public interface IMemberService
    {
        Task<MemberDto> RegisterMemberAsync(MemberRegistrationDto registrationDto);
        Task<MemberProfileDto?> GetMemberProfileAsync(int memberId);
        Task<MemberDto> UpdateMemberProfileAsync(int memberId, MemberUpdateDto updateDto);
        Task<(IEnumerable<MemberDto> Members, int TotalCount)> GetMembersByTierAsync(string tierName, int page = 1, int pageSize = 10);
        Task CalculateAndUpdateTierAsync(int memberId);
        Task<(IEnumerable<MemberDto> Members, int TotalCount)> SearchMembersAsync(string searchTerm, int page = 1, int pageSize = 10);
    }
}
