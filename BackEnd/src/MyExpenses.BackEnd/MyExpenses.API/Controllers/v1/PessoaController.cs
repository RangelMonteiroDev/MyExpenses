using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MyExpenses.Application.Comon.GenericResponses;
using MyExpenses.Application.CQRS.Commands.Pessoa;
using MyExpenses.Application.CQRS.Querys.Pessoa;
using MyExpenses.Application.CQRS.Querys.Relatorios;
using MyExpenses.Application.CQRS.Responses;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyExpenses.API.Controllers.v1
{
    [Route("api/pessoas")]
    [ApiController]
    public class PessoaController : ControllerBase
    {
        private readonly IMediator _mediator;//<= uso do mediator para enviar dados
        public PessoaController(IMediator mediator)
        {
            _mediator = mediator;
        }
       
        [HttpGet]//<= método que busca todos as pessoas ativas(listagem)
        public async Task<IActionResult> Get([FromQuery] PessoasGetAllQuery query)
        {
            var response = await _mediator.Send(query);

            if (response.HttpStatusCode == StatusCodes.Status200OK) //Verifica os status da consulta 
            {
                return Ok(response.Data);//<= retorna os dados
            }

            return NotFound(response.Message);//ou mensagem em caso de erro
        }

        [HttpGet("By-Id/{id}")]//Busca dados pelo ID
        public async Task<IActionResult> Get(string id, [FromQuery] PessoaGetByIDQuery query)
        {   
            var guid = new Guid(id);
            query.PessoaDtoID = guid;

            var response = await _mediator.Send(query);

            if (response.HttpStatusCode == StatusCodes.Status200OK)//Verifica os status da consulta
            {
                return Ok(response.Data);;//<= retorna os dados
            }

            return NotFound(response.Message);//ou mensagem em caso de erro
        }


        [HttpGet("Receita-Despesa")]
        public async Task<IActionResult> Get([FromQuery] PessoaReceitaDespesaQuery query)
        {
            var response = await _mediator.Send(query);

            if (response.HttpStatusCode == StatusCodes.Status200OK)//Verifica os status da consulta
            {
                return Ok(response.Data);//<= retorna os dados
            }

            return NotFound(response.Message);//ou mensagem em caso de erro
        }


        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreatePessoaCommand cmmd)
        {
            var response = await _mediator.Send(cmmd);

            if (response.HttpStatusCode == StatusCodes.Status201Created)
            {
                return Ok(response.Data);
            }

            return BadRequest(response.Message);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] UpdatePessoaCommand cmmd)
        {
            var response = await _mediator.Send(cmmd);

            if (response.HttpStatusCode == StatusCodes.Status200OK)
            {
                return Ok(response.Message);
            }

            return BadRequest(response.Message);
        }


        [HttpPut("Delete")]//soft-delete, não delete real
        public async Task<IActionResult> Put([FromBody] DeletePessoaCommand command)
        {   
            var response = await _mediator.Send(command);

            if (response.HttpStatusCode == StatusCodes.Status200OK)
            {
                return Ok(response.Message);
            }

            return BadRequest(response.Message);
        }

    }
}
