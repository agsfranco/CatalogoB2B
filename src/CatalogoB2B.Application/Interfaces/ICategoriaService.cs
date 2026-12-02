using CatalogoB2B.Application.DTOs.Categorias;
using CatalogoB2B.Domain.Enums;

namespace CatalogoB2B.Application.Interfaces
{
    public interface ICategoriaService
    {
        Task<CategoriaResponseDto?> ObterPorIdAsync(Guid id);
        Task<IEnumerable<CategoriaResponseDto>> ListarAsync(StatusFiltro statusFiltro = StatusFiltro.Ativos);
        Task<Guid> AdicionarAsync(AdicionarCategoriaDto categoriaDto);
        Task AtualizarAsync(AtualizarCategoriaDto categoriaDto);
        Task RemoverAsync(Guid id);
        Task AtivarAsync(Guid id);
        Task InativarAsync(Guid id);
        
    }
}