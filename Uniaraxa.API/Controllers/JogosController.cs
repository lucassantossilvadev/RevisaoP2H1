using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Service.Exceptions;
using Uniaraxa.Service.Services;

namespace Uniaraxa.API.Controllers;

[ApiController]
public class JogosController : ControllerBase
{
    private readonly IJogoService _jogoService;

    public JogosController(IJogoService jogoService)
    {
        _jogoService = jogoService;
    }

    [HttpGet]
    [Route("api/jogos")]
    public IActionResult GetAllJogos()
    {
        return Ok(_jogoService.GetAllJogos());
    }

    [HttpGet]
    [Route("api/jogos/{id:int}")]
    public IActionResult GetJogoById(int id)
    {
        var jogo = _jogoService.GetJogoById(id);
        if (jogo is null)
        {
            return NotFound("Jogo não encontrado.");
        }
        return Ok(jogo);
    }

    [HttpPost]
    [Route("api/jogos")]
    public IActionResult AddJogo([FromBody] Jogo jogo)
    {
        try
        {
            var criado = _jogoService.AddJogo(jogo);
            return CreatedAtAction(nameof(GetJogoById), new { id = criado.Id }, criado);
        }
        catch (RegraDeNegocioException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPut]
    [Route("api/jogos/{id:int}")]
    public IActionResult UpdateJogo(int id, [FromBody] Jogo jogo)
    {
        jogo.Id = id;

        try
        {
            var atualizado = _jogoService.UpdateJogo(jogo);
            if (!atualizado)
            {
                return NotFound("Jogo não encontrado.");
            }
            return Ok(jogo);
        }
        catch (RegraDeNegocioException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpDelete]
    [Route("api/jogos/{id:int}")]
    public IActionResult DeleteJogo(int id)
    {
        var removido = _jogoService.DeleteJogo(id);
        if (!removido)
        {
            return NotFound("Jogo não encontrado.");
        }
        return NoContent();
    }

    [HttpGet]
    [Route("api/jogos/genero/{genero}")]
    public IActionResult GetJogosByGenero(string genero)
    {
        return Ok(_jogoService.GetJogosByGenero(genero));
    }

    [HttpGet]
    [Route("api/jogos/ativos")]
    public IActionResult GetJogosAtivos()
    {
        return Ok(_jogoService.GetJogosAtivos());
    }
}