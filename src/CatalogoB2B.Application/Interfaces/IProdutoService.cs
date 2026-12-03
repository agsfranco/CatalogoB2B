using CatalogoB2B.Application.DTOs.Produtos;
using CatalogoB2B.Domain.Enums;

namespace CatalogoB2B.Application.Interfaces
{
    public interface IProdutoService
        {
        Task<ProdutoResponseDto?> ObterPorIdAsync(Guid id);
        Task<IEnumerable<ProdutoResponseDto>> ListarAsync(StatusFiltro statusFiltro = StatusFiltro.Ativos);
        Task<Guid> AdicionarAsync(AdicionarProdutoDto produtoDto);
        Task AtualizarAsync(AtualizarProdutoDto produtoDto);
        Task RemoverAsync(Guid id);
        Task AtivarAsync(Guid id);
        Task InativarAsync(Guid id);
        Task<ProdutoResponseDto?> ObterPorCodigoSKUAsync(string codigoSKU);
        Task<IEnumerable<ProdutoResponseDto>> ObterPorFornecedorIdAsync(Guid fornecedorId, StatusFiltro statusFiltro = StatusFiltro.Ativos);
        Task<IEnumerable<ProdutoResponseDto>> ObterPorCategoriaIdAsync(Guid categoriaId, StatusFiltro statusFiltro = StatusFiltro.Ativos);
        
    }
}