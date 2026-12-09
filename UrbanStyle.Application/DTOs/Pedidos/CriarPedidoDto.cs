using System.ComponentModel.DataAnnotations;
using UrbanStyle.Domain;

namespace UrbanStyle.Application.DTOs.Pedidos;

public class CriarPedidoDto
{

    [Range(1, int.MaxValue, ErrorMessage = "O campo não pode está com número menor que 1")]
    public int ClienteId { get; set; }

    [Range(0.01, 99999.99, ErrorMessage = "O campo n pode ter valor menor q 0)")]
    public decimal Frete { get; set; }

    [Required(ErrorMessage = "É obrigatório escolher uma forma de pagamento")]
    public FormaPagamento FormaPagamento { get; set; }


    [Required(ErrorMessage = "O pedido deve ter pelo menos um item")]
    [MinLength(1, ErrorMessage = "O pedido deve ter pelo menos um item")]
    public List<CriarItemPedidoDto> Itens { get; set; } = new();


}
