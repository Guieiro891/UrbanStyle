
using UrbanStyle.Domain;

namespace UrbanStyle.Application.Interfaces;

public interface IPedidoRepository
{
    Task<Pedido> Criar(Pedido pedido);
    Task<Pedido?> Buscar(int id);
    Task<List<Pedido>> Listar();
}
