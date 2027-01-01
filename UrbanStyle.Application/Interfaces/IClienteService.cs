using UrbanStyle.Application.DTOs.Clientes;

namespace UrbanStyle.Application.Interfaces;

public interface IClienteService
{
    Task<List<ClienteDto>> Listar();
    Task<ClienteDto?> Buscar(int id);
    Task<ClienteDto> Criar(CriarClienteDto dto);
    Task Atualizar(int id, AtualizarClienteDto dto);
    Task Deletar(int id);
}
