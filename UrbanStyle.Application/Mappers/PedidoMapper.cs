using UrbanStyle.Application.DTOs.Pedidos;
using UrbanStyle.Domain;
using System.Linq;
using UrbanStyle.Domain.Enums;

namespace UrbanStyle.Application.Mappers;

public static class PedidoMapper
{
    public static ItemPedidoDto ToDto(this ItemPedido itemPedido)
    {
        return new ItemPedidoDto(
            itemPedido.Id,
            itemPedido.VariacaoProdutoId,
            itemPedido.Quantidade,
            itemPedido.PrecoPago
        );
    }

    public static PedidoDto ToDto(this Pedido pedido)
    {
        return new PedidoDto(
            pedido.Id,
            pedido.Data, 
            pedido.Frete,
            pedido.ValorTotal,
            pedido.StatusPedido,
            pedido.ClienteId,
            pedido.Itens.Select(i => i.ToDto()).ToList()
        );
    }

    public static Pedido ToEntity(this CriarPedidoDto dto)
    {
        return new Pedido
        {
            ClienteId = dto.ClienteId,
            Frete = dto.Frete,
            FormaPagamento = dto.FormaPagamento,
            Data = DateTime.Now,
            StatusPedido = StatusPedido.Pendente,
            Itens = dto.Itens.Select(i => new ItemPedido
            {
                VariacaoProdutoId = i.VariacaoProdutoId,
                Quantidade = i.Quantidade
            }).ToList()
        };
    }
}