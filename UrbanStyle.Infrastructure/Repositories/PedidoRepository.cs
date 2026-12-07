
using Microsoft.EntityFrameworkCore;
using UrbanStyle.Application.Interfaces;
using UrbanStyle.Domain;
using UrbanStyle.Infrastructure.Data;
namespace UrbanStyle.Infrastructure.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly AppDbContext _context;
    public PedidoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Pedido> Criar(Pedido pedido)
    {
        await _context.Pedidos.AddAsync(pedido);
        await _context.SaveChangesAsync();
        return pedido;
    }

    public async Task<Pedido?> Buscar(int id)
    {
        var busca = await _context.Pedidos
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(p => p.Id == id);
        return busca;
    }

    public async Task<List<Pedido>> Listar()
    {
        var lista = await _context.Pedidos
            .Include(p => p.Itens)
            .ToListAsync();
        return lista;
    }
}
