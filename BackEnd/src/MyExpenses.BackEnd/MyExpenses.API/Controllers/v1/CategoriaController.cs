using MediatR;
using Microsoft.AspNetCore.Mvc;
using MyExpenses.Application.CQRS.Commands.Categoria;
using MyExpenses.Application.CQRS.Commands.Pessoa;
using MyExpenses.Application.CQRS.Querys.Categoria;
using MyExpenses.Application.CQRS.Querys.Pessoa;
using MyExpenses.Application.CQRS.Querys.Relatorios;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyExpenses.API.Controllers.v1
{
    [Route("api/categorias")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CategoriaController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] CategoriasGetAllQuery query)
        {
            var response = await _mediator.Send(query);

            if (response.HttpStatusCode == StatusCodes.Status200OK)
            {
                return Ok(response.Data);
            }

            return NotFound(response.Message);
        }

        [HttpGet("By-Id/{id}")]
        public async Task<IActionResult> Get( string id,[FromQuery] CategoriaGetByIDQuery query)
        {   
            var guid = new Guid(id);
            query.CategoriaDtoID = guid;
            var response = await _mediator.Send(query);

            if (response.HttpStatusCode == StatusCodes.Status200OK)
            {
                return Ok(response.Data);
            }

            return NotFound(response.Message);
        }

        [HttpGet("Receita-Despesa")]
        public async Task<IActionResult> Get([FromQuery] CategoriaReceitaDespesaQuery query)
        {
            var response = await _mediator.Send(query);

            if (response.HttpStatusCode == StatusCodes.Status200OK)
            {
                return Ok(response.Data);
            }

            return NotFound(response.Message);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateCategoriaCommand cmmd)
        {
            var response = await _mediator.Send(cmmd);

            if (response.HttpStatusCode == StatusCodes.Status201Created)
            {
               return Ok(response.Data);
            }

            return BadRequest(response.Message);
        }
    }
}