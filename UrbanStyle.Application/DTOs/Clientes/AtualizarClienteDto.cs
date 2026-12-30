using System.ComponentModel.DataAnnotations;

namespace UrbanStyle.Application.DTOs.Clientes;

public class AtualizarClienteDto
{
    [Required(ErrorMessage = "O campo nome não pode ser vazio")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "o nome deve ter entre 2 e 50 caracteres")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "o nome rua não pode ser vazio")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "o nome da rua deve ter entre 1 e 100 caracteres")]
    public string Rua { get; set; } = string.Empty;

    
    public string Numero { get; set; } = string.Empty;

    [Required(ErrorMessage = "o nome da Cidade não pode ser vazio")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "o nome da Cidade não pode ser vazio")]
    public string Cidade { get; set; } = string.Empty;

    [Required(ErrorMessage = "O nome do Estado não pode ser vazio")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "o nome do Estado deve ter entre 2 e 50 caracteres")]
    public string Estado { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo do CEP não pode ser vazio")]
    [StringLength(9, MinimumLength = 9, ErrorMessage = "o campo do CEP deve ter 9 caracteres")]
    public string CEP { get; set; } = string.Empty;
}
