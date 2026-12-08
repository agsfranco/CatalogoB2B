using CatalogoB2B.Application.DTOs.Enderecos;

namespace CatalogoB2B.Application.Interfaces
{
    public interface ICepService
    {
        Task<CepResponseDto?> ConsultarCepAsync(string cep);
    }
}