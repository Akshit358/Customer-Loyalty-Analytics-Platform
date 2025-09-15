using Microsoft.AspNetCore.Mvc;
using LoyaltyPlatform.API.Services;
using LoyaltyPlatform.API.Models.DTOs;

namespace LoyaltyPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PointsController : ControllerBase
    {
        private readonly IPointsService _pointsService;
        private readonly ILogger<PointsController> _logger;

        public PointsController(IPointsService pointsService, ILogger<PointsController> logger)
        {
            _pointsService = pointsService;
            _logger = logger;
        }

        /// <summary>
        /// Get available points for a member
        /// </summary>
        [HttpGet("member/{memberId}/available")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        public async Task<ActionResult<int>> GetAvailablePoints(int memberId)
        {
            var points = await _pointsService.GetAvailablePointsAsync(memberId);
            return Ok(points);
        }

        /// <summary>
        /// Get points breakdown for a member
        /// </summary>
        [HttpGet("member/{memberId}/breakdown")]
        [ProducesResponseType(typeof(PointsBreakdownDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<PointsBreakdownDto>> GetPointsBreakdown(int memberId)
        {
            var breakdown = await _pointsService.GetPointsBreakdownAsync(memberId);
            return Ok(breakdown);
        }

        /// <summary>
        /// Redeem points for rewards
        /// </summary>
        [HttpPost("redeem")]
        [ProducesResponseType(typeof(RedemptionHistoryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RedemptionHistoryDto>> RedeemPoints([FromBody] RedemptionDto redemptionDto)
        {
            try
            {
                var redemption = await _pointsService.RedeemPointsAsync(redemptionDto.MemberId, redemptionDto);
                return Ok(redemption);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Get redemption history for a member
        /// </summary>
        [HttpGet("member/{memberId}/redemptions")]
        [ProducesResponseType(typeof(PagedResult<RedemptionHistoryDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<RedemptionHistoryDto>>> GetRedemptionHistory(
            int memberId, 
            [FromQuery] int page = 1, 
            [FromQuery] int pageSize = 10)
        {
            var (redemptions, totalCount) = await _pointsService.GetRedemptionHistoryAsync(memberId, page, pageSize);
            var result = new PagedResult<RedemptionHistoryDto>
            {
                Data = redemptions,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
            };

            return Ok(result);
        }

        /// <summary>
        /// Expire old points (admin endpoint)
        /// </summary>
        [HttpPost("expire-old")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult> ExpireOldPoints()
        {
            await _pointsService.ExpireOldPointsAsync();
            return Ok(new { message = "Points expiration process completed" });
        }
    }
}
