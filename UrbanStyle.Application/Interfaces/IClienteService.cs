
using UrbanStyle.Domain;

namespace UrbanStyle.Application.Interfaces;

public interface IClienteService
{
    Task<List<Cliente>> Listar();
    Task<Cliente?> Buscar(int id);
    Task<Cliente> Criar(Cliente cliente);
    Task Atualizar(Cliente cliente);
    Task Deletar(int id);
}
