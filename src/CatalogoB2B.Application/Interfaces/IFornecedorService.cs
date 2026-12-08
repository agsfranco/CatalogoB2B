using CatalogoB2B.Application.DTOs.Enderecos;
using CatalogoB2B.Application.DTOs.Fornecedores;
using CatalogoB2B.Domain.Enums;

namespace CatalogoB2B.Application.Interfaces
{
    public interface IFornecedorService
    {
        Task<FornecedorResponseDto?> ObterPorIdAsync(Guid id);
        Task<IEnumerable<FornecedorResponseDto>> ListarAsync(StatusFiltro statusFiltro = StatusFiltro.Ativos);
        Task<Guid> AdicionarAsync(AdicionarFornecedorDto fornecedorDto);
        Task AtualizarAsync(AtualizarFornecedorDto fornecedorDto);
        Task RemoverAsync(Guid id);
        Task<FornecedorResponseDto?> ObterComEnderecoPorIdAsync(Guid id);
        Task<FornecedorResponseDto?> ObterComEnderecoPorDocumentoAsync(string documento);
        Task<FornecedorResponseDto?> ObterPorDocumentoAsync(string documento);
        Task<Guid> AdicionarEnderecoAsync(AdicionarEnderecoDto endereco);
        Task AtualizarEnderecoAsync(AtualizarEnderecoDto endereco);
        Task RemoverEnderecoAsync(Guid id);
    }
}