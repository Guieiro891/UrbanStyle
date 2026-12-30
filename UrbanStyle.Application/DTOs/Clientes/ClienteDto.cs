using System.ComponentModel.DataAnnotations;
namespace UrbanStyle.Application.DTOs.Clientes;

public class ClienteDto
{
    
    public int Id { get; set; }


    public string Nome { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}
