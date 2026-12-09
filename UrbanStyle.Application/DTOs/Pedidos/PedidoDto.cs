using UrbanStyle.Domain;
using UrbanStyle.Domain.Enums;

namespace UrbanStyle.Application.DTOs.Pedidos;

public record PedidoDto(int Id, DateTime Data, decimal Frete, decimal ValorTotal, StatusPedido Status, int ClienteId, List<ItemPedidoDto> Itens);