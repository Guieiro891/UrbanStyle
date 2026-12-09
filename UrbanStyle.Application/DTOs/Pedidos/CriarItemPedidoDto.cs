using System.ComponentModel.DataAnnotations;

namespace UrbanStyle.Application.DTOs.Pedidos;

public class CriarItemPedidoDto
{
    [Range(1, int.MaxValue, ErrorMessage = "O ID da variação deve ser maior que zero")]
    public int VariacaoProdutoId { get; set; }


    [Range(1, int.MaxValue, ErrorMessage = " O campo não pode ter número negativo")]
    public int Quantidade { get; set; }
}
