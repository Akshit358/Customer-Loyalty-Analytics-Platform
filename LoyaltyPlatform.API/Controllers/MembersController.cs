using Microsoft.AspNetCore.Mvc;
using LoyaltyPlatform.API.Services;
using LoyaltyPlatform.API.Models.DTOs;

namespace LoyaltyPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        private readonly IMemberService _memberService;
        private readonly ILogger<MembersController> _logger;

        public MembersController(IMemberService memberService, ILogger<MembersController> logger)
        {
            _memberService = memberService;
            _logger = logger;
        }

        /// <summary>
        /// Register a new member
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(MemberDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<MemberDto>> RegisterMember([FromBody] MemberRegistrationDto registrationDto)
        {
            try
            {
                var member = await _memberService.RegisterMemberAsync(registrationDto);
                return CreatedAtAction(nameof(GetMember), new { id = member.Id }, member);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Get member profile by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(MemberProfileDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MemberProfileDto>> GetMember(int id)
        {
            var member = await _memberService.GetMemberProfileAsync(id);
            if (member == null)
                return NotFound();

            return Ok(member);
        }

        /// <summary>
        /// Update member profile
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(MemberDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<MemberDto>> UpdateMember(int id, [FromBody] MemberUpdateDto updateDto)
        {
            try
            {
                var member = await _memberService.UpdateMemberProfileAsync(id, updateDto);
                return Ok(member);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Get members by tier with pagination
        /// </summary>
        [HttpGet("by-tier/{tierName}")]
        [ProducesResponseType(typeof(PagedResult<MemberDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<MemberDto>>> GetMembersByTier(string tierName, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var (members, totalCount) = await _memberService.GetMembersByTierAsync(tierName, page, pageSize);
            var result = new PagedResult<MemberDto>
            {
                Data = members,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
            };

            return Ok(result);
        }

        /// <summary>
        /// Search members by name, email, or phone
        /// </summary>
        [HttpGet("search")]
        [ProducesResponseType(typeof(PagedResult<MemberDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<MemberDto>>> SearchMembers([FromQuery] string query, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest("Search query is required.");

            var (members, totalCount) = await _memberService.SearchMembersAsync(query, page, pageSize);
            var result = new PagedResult<MemberDto>
            {
                Data = members,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
            };

            return Ok(result);
        }
    }

    public class PagedResult<T>
    {
        public IEnumerable<T> Data { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}
