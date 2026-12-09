using Microsoft.EntityFrameworkCore;
using UrbanStyle.Application.Interfaces;
using UrbanStyle.Domain;
using UrbanStyle.Infrastructure.Data;

namespace UrbanStyle.Infrastructure.Repositories;

public class VariacaoProdutoRepository : IVariacaoProdutoRepository
{
    private readonly AppDbContext _context;
    public VariacaoProdutoRepository(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<List<VariacaoProduto>> Listar()
    {
        return await _context.VariacoesProdutos.ToListAsync();
    }

    public async Task<VariacaoProduto?> Buscar(int id)
    {
        return await _context.VariacoesProdutos
            .Include(v => v.Produto)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<VariacaoProduto> Criar(VariacaoProduto variacao)
    {
        _context.VariacoesProdutos.Add(variacao);
        await _context.SaveChangesAsync();
        return variacao;
    }

    public async Task Atualizar(VariacaoProduto variacao)
    {
        _context.VariacoesProdutos.Update(variacao);
        await _context.SaveChangesAsync();

    }

    public async Task Deletar(int id)
    {
        var remover = await _context.VariacoesProdutos.FirstOrDefaultAsync(r => r.Id == id);
        if (remover == null)
            return;
        _context.VariacoesProdutos.Remove(remover);
        await _context.SaveChangesAsync();
    }
}