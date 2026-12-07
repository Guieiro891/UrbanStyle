using UrbanStyle.Application.DTOs.VariacoesProduto;
using UrbanStyle.Application.Mappers;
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
        var variacoesDto = variacoes.Select(v => v.ToDto()).ToList();
        return Ok(variacoesDto);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Buscar(int id)
    {
        var busca = await _service.Buscar(id);
        if (busca == null)
            return NotFound();
        return Ok(busca.ToDto());
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody]CriarVariacaoProdutoDto dto)
    {
        var variacao = dto.ToEntity();
        var novo = await _service.Criar(variacao);
        return CreatedAtAction(nameof(Buscar), new { id = novo.Id }, novo.ToDto());
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] CriarVariacaoProdutoDto dto)
    {
        var variacao = dto.ToEntity();
        variacao.Id = id; 
        await _service.Atualizar(variacao);
        return Ok(variacao.ToDto());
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
