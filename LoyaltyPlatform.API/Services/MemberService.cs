using Microsoft.EntityFrameworkCore;
using AutoMapper;
using LoyaltyPlatform.API.Data;
using LoyaltyPlatform.API.Models.DTOs;
using LoyaltyPlatform.API.Models.Entities;

namespace LoyaltyPlatform.API.Services
{
    public class MemberService : IMemberService
    {
        private readonly LoyaltyDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<MemberService> _logger;

        public MemberService(LoyaltyDbContext context, IMapper mapper, ILogger<MemberService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<MemberDto> RegisterMemberAsync(MemberRegistrationDto registrationDto)
        {
            _logger.LogInformation("Registering new member with email: {Email}", registrationDto.Email);

            // Check if email already exists
            var existingMember = await _context.Members
                .FirstOrDefaultAsync(m => m.Email == registrationDto.Email);

            if (existingMember != null)
            {
                throw new InvalidOperationException("A member with this email already exists.");
            }

            var member = _mapper.Map<Member>(registrationDto);
            member.CurrentTier = "Bronze";
            member.TotalPoints = 0;
            member.IsActive = true;

            _context.Members.Add(member);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Member registered successfully with ID: {MemberId}", member.Id);

            return _mapper.Map<MemberDto>(member);
        }

        public async Task<MemberProfileDto?> GetMemberProfileAsync(int memberId)
        {
            var member = await _context.Members
                .FirstOrDefaultAsync(m => m.Id == memberId);

            if (member == null)
                return null;

            var profile = _mapper.Map<MemberProfileDto>(member);

            // Calculate available points (excluding expired and redeemed)
            var availablePoints = await _context.PointsHistory
                .Where(ph => ph.MemberId == memberId && 
                           ph.ChangeType != ChangeType.Expired && 
                           ph.ChangeType != ChangeType.Redeemed)
                .SumAsync(ph => ph.PointChange);

            profile.AvailablePoints = availablePoints;

            // Calculate points to next tier
            var currentTier = await _context.Tiers
                .FirstOrDefaultAsync(t => t.Name == member.CurrentTier);

            var nextTier = await _context.Tiers
                .Where(t => t.MinimumPoints > member.TotalPoints)
                .OrderBy(t => t.MinimumPoints)
                .FirstOrDefaultAsync();

            if (nextTier != null)
            {
                profile.PointsToNextTier = nextTier.MinimumPoints - member.TotalPoints;
                profile.NextTier = nextTier.Name;
            }

            return profile;
        }

        public async Task<MemberDto> UpdateMemberProfileAsync(int memberId, MemberUpdateDto updateDto)
        {
            var member = await _context.Members
                .FirstOrDefaultAsync(m => m.Id == memberId);

            if (member == null)
                throw new KeyNotFoundException("Member not found.");

            _mapper.Map(updateDto, member);
            member.ModifiedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Member profile updated for ID: {MemberId}", memberId);

            return _mapper.Map<MemberDto>(member);
        }

        public async Task<(IEnumerable<MemberDto> Members, int TotalCount)> GetMembersByTierAsync(string tierName, int page = 1, int pageSize = 10)
        {
            var query = _context.Members
                .Where(m => m.CurrentTier == tierName && m.IsActive);

            var totalCount = await query.CountAsync();

            var members = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (_mapper.Map<IEnumerable<MemberDto>>(members), totalCount);
        }

        public async Task CalculateAndUpdateTierAsync(int memberId)
        {
            var member = await _context.Members
                .FirstOrDefaultAsync(m => m.Id == memberId);

            if (member == null)
                return;

            var tiers = await _context.Tiers
                .OrderByDescending(t => t.MinimumPoints)
                .ToListAsync();

            var newTier = tiers.FirstOrDefault(t => t.MinimumPoints <= member.TotalPoints);

            if (newTier != null && newTier.Name != member.CurrentTier)
            {
                var oldTier = member.CurrentTier;
                member.CurrentTier = newTier.Name;
                member.ModifiedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Member {MemberId} tier updated from {OldTier} to {NewTier}", 
                    memberId, oldTier, newTier.Name);
            }
        }

        public async Task<(IEnumerable<MemberDto> Members, int TotalCount)> SearchMembersAsync(string searchTerm, int page = 1, int pageSize = 10)
        {
            var query = _context.Members
                .Where(m => m.IsActive && 
                           (m.FirstName.Contains(searchTerm) || 
                            m.LastName.Contains(searchTerm) || 
                            m.Email.Contains(searchTerm) || 
                            (m.Phone != null && m.Phone.Contains(searchTerm))));

            var totalCount = await query.CountAsync();

            var members = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (_mapper.Map<IEnumerable<MemberDto>>(members), totalCount);
        }
    }
}
