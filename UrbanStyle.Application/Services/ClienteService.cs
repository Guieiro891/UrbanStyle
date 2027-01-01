using UrbanStyle.Application.DTOs.Clientes;
using UrbanStyle.Application.Mappers;
using UrbanStyle.Application.Interfaces;

namespace UrbanStyle.Application.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _cliente;
    private readonly IGeradorDeHash _hash;
    public ClienteService(IClienteRepository cliente, IGeradorDeHash hash)
    {
        _cliente = cliente;
        _hash = hash;
    }

    public async Task<List<ClienteDto>> Listar()
    {
        var clientes = await _cliente.Listar();
        return clientes.Select(c => ClienteMapper.ToDto(c)).ToList();
    }

    public async Task<ClienteDto?> Buscar(int id)
    {
        var cliente = await _cliente.Buscar(id);
        return cliente == null ? null : ClienteMapper.ToDto(cliente);
    }

    public async Task<ClienteDto> Criar(CriarClienteDto dto)
    {
        var cliente = ClienteMapper.ToEntity(dto);
        cliente.SenhaHash = _hash.GerarHash(dto.Senha);
        var clienteCriado = await _cliente.Criar(cliente);
        return ClienteMapper.ToDto(clienteCriado);
    }

    public async Task Atualizar(int id, AtualizarClienteDto dto)
    {
        var clienteAtualizado = await _cliente.Buscar(id);
        if (clienteAtualizado == null) return;

        clienteAtualizado.Nome = dto.Nome;
        clienteAtualizado.Rua = dto.Rua;
        clienteAtualizado.Numero = dto.Numero;
        clienteAtualizado.Cidade = dto.Cidade;
        clienteAtualizado.Estado = dto.Estado;
        clienteAtualizado.CEP = dto.CEP;

        await _cliente.Atualizar(clienteAtualizado);
       
    }

    public async Task Deletar(int id)
    {
        await _cliente.Deletar(id);
    }
}
