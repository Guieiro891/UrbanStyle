using System.ComponentModel.DataAnnotations;
namespace UrbanStyle.Application.DTOs.Clientes;

public class CriarClienteDto
{
    [Required(ErrorMessage = "O nome não pode ser vazio.")]
    [StringLength(50, MinimumLength = 2,  ErrorMessage = " O nome deve conter entre 2 e 50 caracteres.")]
    public string Nome { get; set; } = string.Empty;


    [Required(ErrorMessage = "O email não pode ser vazio.")]
    [EmailAddress(ErrorMessage = "O email está no formato incorreto.")]
    public string Email { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "O CPF não pode ser vazio")]
    [StringLength(15, MinimumLength = 11, ErrorMessage = "O CPF deve ter entre 11 e 15 caracteres")]
    public string CPF { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha não pode ser vazia")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "O campo senha deve ter entre 6 e 100 caracteres")]
    public string Senha { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo rua não pode ser vazio")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "o campo rua deve ter entre 1 e 100 caracteres")]
    public string Rua { get; set; } = string.Empty;

    
    public string Numero { get; set; } = string.Empty;

    [Required(ErrorMessage = "O nome Cidade não pode ser vazio")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "o nome da cidade deve ter entre 2 e 50 caracteres")]
    public string Cidade { get; set; } = string.Empty;

    [Required(ErrorMessage = "O nome do Estado não pode ser vazio")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "o nome do Estado deve ter entre 2 e 50 caracteres")]
    public string Estado { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo do CEP não pode ser vazio")]
    [StringLength(9, MinimumLength = 9, ErrorMessage = "o campo do CEP deve conter 9 caracteres")]
    public string CEP { get; set; } = string.Empty;

}
