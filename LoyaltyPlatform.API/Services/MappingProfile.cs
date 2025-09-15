using AutoMapper;
using LoyaltyPlatform.API.Models.Entities;
using LoyaltyPlatform.API.Models.DTOs;

namespace LoyaltyPlatform.API.Services
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Member mappings
            CreateMap<Member, MemberDto>();
            CreateMap<MemberRegistrationDto, Member>();
            CreateMap<MemberUpdateDto, Member>();
            CreateMap<Member, MemberProfileDto>();

            // Transaction mappings
            CreateMap<Transaction, TransactionDto>();
            CreateMap<CreateTransactionDto, Transaction>();

            // Points mappings
            CreateMap<PointsHistory, PointsHistoryDto>();
            CreateMap<Redemption, RedemptionHistoryDto>();
            CreateMap<RedemptionDto, Redemption>();
        }
    }
}
