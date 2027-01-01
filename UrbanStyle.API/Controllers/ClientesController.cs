using Microsoft.AspNetCore.Mvc;
using UrbanStyle.Application.DTOs.Clientes;
using UrbanStyle.Application.Interfaces;
namespace UrbanStyle.API.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ClientesController : ControllerBase
{
    private readonly IClienteService _service;
    public  ClientesController(IClienteService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var listaClientes = await _service.Listar();
        return Ok(listaClientes);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ClienteDto>> Buscar(int id)
    {
        var buscaClientes = await _service.Buscar(id);
        if (buscaClientes == null)
            return NotFound();
        return Ok(buscaClientes);
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarClienteDto dto)
    {
        var clienteNovo = await _service.Criar(dto);
        return CreatedAtAction(nameof(Buscar), new { id = clienteNovo.Id }, clienteNovo);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarClienteDto dto)
    {
        var clienteAtualizado = await _service.Buscar(id);
        if (clienteAtualizado == null)
            return NotFound();
        await _service.Atualizar(id, dto);
        return NoContent(); 
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Deletar(int id)
    {
        var clienteDeletado = await _service.Buscar(id);
        if (clienteDeletado == null)
            return NotFound();

        await _service.Deletar(id);
        return NoContent();
    }
}
