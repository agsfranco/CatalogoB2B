using AutoMapper;
using CatalogoB2B.Application.DTOs.Categorias;
using CatalogoB2B.Application.Interfaces;
using CatalogoB2B.Domain.Entities;
using CatalogoB2B.Domain.Enums;
using CatalogoB2B.Domain.Interfaces;
using CatalogoB2B.Domain.Exceptions;

namespace CatalogoB2B.Application.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly IMapper _mapper;

        public CategoriaService(ICategoriaRepository categoriaRepository, IMapper mapper)
        {
            _categoriaRepository = categoriaRepository;
            _mapper = mapper;
        }

        public async Task<CategoriaResponseDto?> ObterPorIdAsync(Guid id)
        {
            return _mapper.Map<CategoriaResponseDto?>(await ObterCategoriaPorIdAsync(id, false));
        }        

        public async Task<IEnumerable<CategoriaResponseDto>> ListarAsync(StatusFiltro statusFiltro = StatusFiltro.Ativos)
        {
            return _mapper.Map<IEnumerable<CategoriaResponseDto>>(await _categoriaRepository.ListarAsync(statusFiltro));
        }        

        public async Task<Guid> AdicionarAsync(AdicionarCategoriaDto categoriaDto)
        {
            return await _categoriaRepository.AdicionarAsync(_mapper.Map<Categoria>(categoriaDto));
        }

        public async Task AtualizarAsync(AtualizarCategoriaDto categoriaDto)
        {
            Categoria categoria = await ObterCategoriaPorIdAsync(categoriaDto.Id);

            categoria.Nome = categoriaDto.Nome;
            await _categoriaRepository.AtualizarAsync(categoria);
        }

        public async Task RemoverAsync(Guid id)
        {
            await ObterCategoriaPorIdAsync(id);
            await _categoriaRepository.RemoverAsync(id);
        }
        
        public async Task AtivarAsync(Guid id)
        {
            Categoria categoria = await ObterCategoriaPorIdAsync(id);

            categoria.Ativar();
            await _categoriaRepository.AtualizarAsync(categoria);
        }
        
        public async Task InativarAsync(Guid id)
        {
            Categoria categoria = await ObterCategoriaPorIdAsync(id);
            
            categoria.Inativar();
            await _categoriaRepository.AtualizarAsync(categoria);
        }

        private async Task<Categoria> ObterCategoriaPorIdAsync(Guid id)
        {
            return (await ObterCategoriaPorIdAsync(id, true))!;
        }

        private async Task<Categoria?> ObterCategoriaPorIdAsync(Guid id, bool throwException = true)
        {
            Categoria? categoria = await _categoriaRepository.ObterPorIdAsync(id);
            if (throwException && categoria is null)
            {
                throw new DomainException("Categoria não encontrada.");
            }

            return categoria;
        }        
    }
}