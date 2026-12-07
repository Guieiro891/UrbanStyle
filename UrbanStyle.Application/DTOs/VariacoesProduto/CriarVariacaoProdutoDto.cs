using System.ComponentModel.DataAnnotations;

namespace UrbanStyle.Application.DTOs.VariacoesProduto;

public class CriarVariacaoProdutoDto      
{
    [Range(1, int.MaxValue ,ErrorMessage =" O id não pode ser menor do que zero.")]
    public int ProdutoId { get; set; }

    [Required(ErrorMessage = "O campo não pode está vazio")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = " O mínimo de caracteres é dois e o maximo é 50")]
    public string Cor { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo não pode está vazio")]
    [StringLength(10, MinimumLength = 1, ErrorMessage = "O  mínimo do tamando é 1 e o máximo é 10")]
    public string Tamanho { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "O estoque não pode ser negativo")]
    public int Estoque { get; set; }
}

