/*using UrbanStyle.Domain;
using UrbanStyle.Application.Interfaces;

namespace UrbanStyle.Application.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _cliente;
    public ClienteService(IClienteRepository cliente)
    {
        _cliente = cliente;
    }

    public async Task<List<Cliente>> Listar()
    {
        return await _cliente.Listar();
    }
}
*/