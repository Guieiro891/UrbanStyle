using UrbanStyle.Application.DTOs.Clientes;
using UrbanStyle.Domain;

namespace UrbanStyle.Application.Mappers;

public  static class ClienteMapper
{
    public static ClienteDto ToDto(Cliente cliente)
    {
        return new ClienteDto
        {
            Id = cliente.Id,
            Nome = cliente.Nome,
            Email = cliente.Email
        };
    }

    public static Cliente ToEntity(CriarClienteDto dto)
    {
        return new Cliente
        {
            Nome = dto.Nome,
            Email = dto.Email,
            CPF = dto.CPF,
            Rua = dto.Rua,
            Numero = dto.Numero,
            Cidade = dto.Cidade,
            Estado = dto.Estado,
            CEP = dto.CEP
        };
    }
}
