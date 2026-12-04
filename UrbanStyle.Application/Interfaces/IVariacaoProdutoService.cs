

using UrbanStyle.Domain;

namespace UrbanStyle.Application.Interfaces;

public interface IVariacaoProdutoService
{
    Task<List<VariacaoProduto>> Listar();
    Task<VariacaoProduto?> Buscar(int id);
    Task<VariacaoProduto> Criar(VariacaoProduto variacao);
    Task  Atualizar(VariacaoProduto variacao);
    Task Deletar(int id);
}
