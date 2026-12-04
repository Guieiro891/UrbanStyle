

using UrbanStyle.Application.DTOs.VariacoesProduto;
using UrbanStyle.Domain;

namespace UrbanStyle.Application.Mappers;

public class VariacaoProdutoMapper
{
    public static VariacaoProdutoDto ToDto(VariacaoProduto variacao)
    {
        return new VariacaoProdutoDto
        (
            variacao.Id, variacao.Tamanho,
            variacao.Cor, variacao.Estoque,
            variacao.ProdutoId
        );
    }

    public static VariacaoProduto ToEntity(CriarVariacaoProdutoDto dto)
    {
        return new VariacaoProduto
        {
            //int ProdutoId , string Cor,  string Tamanho,  int Estoque
            ProdutoId = dto.ProdutoId,
            Cor = dto.Cor,
            Tamanho = dto.Tamanho,
            Estoque = dto.Estoque
        };
    }
}
