using MediatR;
using Microsoft.AspNetCore.Mvc;
using MyExpenses.Application.CQRS.Commands.Categoria;
using MyExpenses.Application.CQRS.Commands.Transactions;
using MyExpenses.Application.CQRS.Handlers.Transactions;
using MyExpenses.Application.CQRS.Querys.Categoria;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyExpenses.API.Controllers.v1
{
    [Route("api/transactions")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public TransactionsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] TransactionsGetAllQuery query)
        {
            var response = await _mediator.Send(query);

            if (response.HttpStatusCode == StatusCodes.Status200OK)
            {
                return Ok(response.Data);
            }

            return NotFound(response.Message);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateTransactionCommand commd)
        {
            var response = await _mediator.Send(commd);

            if (response.HttpStatusCode == StatusCodes.Status201Created)
            {
                return Ok(response.Data);
            }

            return BadRequest(response.Message);
        }
    }
}
