using Microsoft.EntityFrameworkCore;
using UrbanStyle.Application.Interfaces;
using UrbanStyle.Domain;
using UrbanStyle.Infrastructure.Data;
namespace UrbanStyle.Infrastructure.Repositories;

public class ClienteRepository : IClienteRepository
{

    private readonly AppDbContext _context;
    public ClienteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Cliente>> Listar()
    {
        return await _context.Clientes.ToListAsync();
    }

    public async Task<Cliente?> Buscar(int id)
    {
        var buscar =await  _context.Clientes.FirstOrDefaultAsync(p => p.Id == id);
        
        return buscar;
    }

    public async Task<Cliente> Criar(Cliente cliente)
    {
        var novoCliente = await _context.Clientes.AddAsync(cliente);
        await _context.SaveChangesAsync();
        return cliente;
    }

    public async Task Atualizar(Cliente cliente)
    {
        _context.Update(cliente);
        await _context.SaveChangesAsync();

    }

    public async Task Deletar(int id)
    {
        var buscaCliente = await _context.Clientes.FirstOrDefaultAsync(c => c.Id == id);
        if (buscaCliente == null)
            return;
        _context.Clientes.Remove(buscaCliente);
        await _context.SaveChangesAsync();
    }
}
