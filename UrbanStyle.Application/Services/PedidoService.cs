
using UrbanStyle.Domain;
using UrbanStyle.Application.Interfaces;

namespace UrbanStyle.Application.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IVariacaoProdutoRepository _variacao;

    public PedidoService(IPedidoRepository pedidoRepository, IVariacaoProdutoRepository variacao)
    {
        _variacao = variacao;
        _pedidoRepository = pedidoRepository;
    }

    public async Task<List<Pedido>> Listar()
    {
        return await _pedidoRepository.Listar();
    }

    public async Task<Pedido?> Buscar(int id)
    {
        return await _pedidoRepository.Buscar(id);
    }


    public async Task<Pedido> Criar(Pedido pedido)
    {
        foreach (var item in pedido.Itens)
        {
            var produtoEstoque = await _variacao.Buscar(item.VariacaoProdutoId);
            if (produtoEstoque == null)
                throw new Exception("Variação de produto não encontrado");
            if (produtoEstoque.Estoque < item.Quantidade)
                throw new Exception("Estoque insuficiente para o produto.");

            produtoEstoque.Estoque -= item.Quantidade;
            item.PrecoPago = produtoEstoque.Produto.Preco;
            pedido.ValorTotal += item.PrecoPago * item.Quantidade;
            
            await _variacao.Atualizar(produtoEstoque);
        }
        var novoPedido = await _pedidoRepository.Criar(pedido);
        return novoPedido;
    }
}
