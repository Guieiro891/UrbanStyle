using UrbanStyle.Domain;
using UrbanStyle.Application.Interfaces;


namespace UrbanStyle.Application.Services;

public class VariacaoProdutoService : IVariacaoProdutoService
{
    private readonly IVariacaoProdutoRepository _repository;
    public VariacaoProdutoService(IVariacaoProdutoRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<VariacaoProduto>> Listar()
    {
        return await _repository.Listar();
    }

    public async Task<VariacaoProduto?> Buscar(int id)
    {
        var busca = await _repository.Buscar(id);
        return busca == null ? null: busca;
    }

    public async Task<VariacaoProduto> Criar(VariacaoProduto variacao)
    {
        var novo =await _repository.Criar(variacao);
        return novo;
    }

    public async Task Atualizar(VariacaoProduto variacao)
    {
         await _repository.Atualizar(variacao);
    }

    public async Task Deletar(int id)
    {
        await _repository.Deletar(id);
        
    }
}
