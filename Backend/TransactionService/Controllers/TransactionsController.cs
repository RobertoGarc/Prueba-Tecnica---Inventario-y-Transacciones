using Microsoft.AspNetCore.Mvc;
using TransactionService.DTOs;
using TransactionService.Services;

namespace TransactionService.Controllers
{
    [ApiController]
    [Route("api/transactions")]
    public class TransactionsController : ControllerBase
    {
        private readonly TransactionServiceLogic _service;

        public TransactionsController(TransactionServiceLogic service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(TransactionCreateDto dto)
        {
            try
            {
                await _service.Create(dto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
