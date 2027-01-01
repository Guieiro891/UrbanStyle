
using Microsoft.AspNetCore.Mvc;
using UrbanStyle.Application.DTOs.Pedidos;
using UrbanStyle.Application.Interfaces;
using UrbanStyle.Application.Mappers;

namespace UrbanStyle.API.Controllers;

[ApiController]
[Route("api/[controller]")]

public class PedidosController : ControllerBase
{
    private readonly IPedidoService _pedido;
    public PedidosController(IPedidoService pedido)
    {
        _pedido = pedido;
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var pedidos = await _pedido.Listar();
        var pedidosDto = pedidos.Select(p => p.ToDto()).ToList();
        return Ok(pedidosDto);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Buscar(int id)
    {
        var busca = await _pedido.Buscar(id);
        if (busca == null)
            return NotFound();
        return Ok(busca.ToDto());
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarPedidoDto dto)
    {
        var pedido = dto.ToEntity();
        var novoPedido = await _pedido.Criar(pedido);
        return CreatedAtAction(nameof(Buscar), new { id = novoPedido.Id }, novoPedido.ToDto());
    }
}
