
using Microsoft.AspNetCore.Mvc;
using UrbanStyle.Application.Interfaces;
using UrbanStyle.Domain;

namespace UrbanStyle.API.Controllers;

[ApiController]
[Route("api/[controller]")]

public class VariacoesProdutoController : ControllerBase
{
    private readonly IVariacaoProdutoService _service;
    public VariacoesProdutoController(IVariacaoProdutoService service)
    {
        _service = service;
    }

    /*
    Esse metodo serve para Listar tudo aquilo q está na variação Produto
    */

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var variacoes = await _service.Listar();
        return Ok(variacoes);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Buscar(int id)
    {
        var busca = await _service.Buscar(id);
        if (busca == null)
            return Ok();
        return Ok(busca);
    }

    [HttpPost]
    public async Task<ActionResult<VariacaoProduto>> Criar([FromBody]VariacaoProduto variacao)
    {
        var novo = await _service.Criar(variacao);
        return CreatedAtAction(nameof(Buscar), new { id = novo.Id }, novo);
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] VariacaoProduto variacao)
    {
       
        if (id != variacao.Id)
            return BadRequest("Id da rota não corresponde ao Id do corpo.");
        await _service.Atualizar(variacao);
        return Ok(variacao);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Deletar(int id)
    {
        var apagar = await _service.Buscar(id);
        if (apagar == null)
            return NotFound();
        await _service.Deletar(id);
        return NoContent();
    }
}
