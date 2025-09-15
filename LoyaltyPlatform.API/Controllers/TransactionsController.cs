using Microsoft.AspNetCore.Mvc;
using LoyaltyPlatform.API.Services;
using LoyaltyPlatform.API.Models.DTOs;

namespace LoyaltyPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _transactionService;
        private readonly ILogger<TransactionsController> _logger;

        public TransactionsController(ITransactionService transactionService, ILogger<TransactionsController> logger)
        {
            _transactionService = transactionService;
            _logger = logger;
        }

        /// <summary>
        /// Process a new transaction
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(TransactionDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TransactionDto>> ProcessTransaction([FromBody] CreateTransactionDto transactionDto)
        {
            try
            {
                var transaction = await _transactionService.ProcessTransactionAsync(transactionDto);
                return CreatedAtAction(nameof(GetTransaction), new { id = transaction.Id }, transaction);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Get transaction by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TransactionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TransactionDto>> GetTransaction(int id)
        {
            var transaction = await _transactionService.GetTransactionByIdAsync(id);
            if (transaction == null)
                return NotFound();

            return Ok(transaction);
        }

        /// <summary>
        /// Process a refund for a transaction
        /// </summary>
        [HttpPost("{id}/refund")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> ProcessRefund(int id)
        {
            try
            {
                var success = await _transactionService.ProcessRefundAsync(id);
                if (!success)
                    return NotFound();

                return Ok(new { message = "Refund processed successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Get member transaction history with optional date filtering
        /// </summary>
        [HttpGet("member/{memberId}")]
        [ProducesResponseType(typeof(PagedResult<TransactionDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<TransactionDto>>> GetMemberTransactions(
            int memberId, 
            [FromQuery] DateTime? from = null, 
            [FromQuery] DateTime? to = null,
            [FromQuery] int page = 1, 
            [FromQuery] int pageSize = 10)
        {
            var (transactions, totalCount) = await _transactionService.GetMemberTransactionsAsync(memberId, from, to, page, pageSize);
            var result = new PagedResult<TransactionDto>
            {
                Data = transactions,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
            };

            return Ok(result);
        }

        /// <summary>
        /// Get transaction summary for a member
        /// </summary>
        [HttpGet("summary")]
        [ProducesResponseType(typeof(TransactionSummaryDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<TransactionSummaryDto>> GetTransactionSummary([FromQuery] int memberId)
        {
            var summary = await _transactionService.GetTransactionSummaryAsync(memberId);
            return Ok(summary);
        }
    }
}
