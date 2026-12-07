using System.ComponentModel.DataAnnotations;

namespace UrbanStyle.Application.DTOs.VariacoesProduto;

public record VariacaoProdutoDto(int Id, string Tamanho, string Cor, int Estoque, int ProdutoId);

