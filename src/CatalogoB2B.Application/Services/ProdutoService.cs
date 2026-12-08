using AutoMapper;
using CatalogoB2B.Application.DTOs.Produtos;
using CatalogoB2B.Application.Interfaces;
using CatalogoB2B.Domain.Entities;
using CatalogoB2B.Domain.Enums;
using CatalogoB2B.Domain.Exceptions;
using CatalogoB2B.Domain.Interfaces;

namespace CatalogoB2B.Application.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepository _produtoRepository;
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly IFornecedorRepository _fornecedorRepository;
        private readonly IMapper _mapper;

        public ProdutoService(IProdutoRepository produtoRepository, 
                              IMapper mapper, 
                              ICategoriaRepository categoriaRepository, 
                              IFornecedorRepository fornecedorRepository)
        {
            _produtoRepository = produtoRepository;
            _mapper = mapper;
            _categoriaRepository = categoriaRepository;
            _fornecedorRepository = fornecedorRepository;
        }

        public async Task<ProdutoResponseDto?> ObterPorIdAsync(Guid id)
        {
            return _mapper.Map<ProdutoResponseDto?>(await ObterProdutoPorIdAsync(id, false));
        }        

        public async Task<IEnumerable<ProdutoResponseDto>> ListarAsync(StatusFiltro statusFiltro = StatusFiltro.Ativos)
        {
            return _mapper.Map<IEnumerable<ProdutoResponseDto>>(await _produtoRepository.ListarAsync(statusFiltro));
        }

        public async Task<ProdutoResponseDto?> ObterPorCodigoSKUAsync(string codigoSKU)
        {
            return _mapper.Map<ProdutoResponseDto?>(await _produtoRepository.ObterPorCodigoSKUAsync(codigoSKU));
        }

        public async Task<IEnumerable<ProdutoResponseDto>> ObterPorFornecedorIdAsync(Guid fornecedorId, StatusFiltro statusFiltro = StatusFiltro.Ativos)
        {
            return _mapper.Map<IEnumerable<ProdutoResponseDto>>(await _produtoRepository.ObterPorFornecedorIdAsync(fornecedorId, statusFiltro));
        }

        public async Task<IEnumerable<ProdutoResponseDto>> ObterPorCategoriaIdAsync(Guid categoriaId, StatusFiltro statusFiltro = StatusFiltro.Ativos)
        {
            return _mapper.Map<IEnumerable<ProdutoResponseDto>>(await _produtoRepository.ObterPorCategoriaIdAsync(categoriaId, statusFiltro));    
        }            

        public async Task<Guid> AdicionarAsync(AdicionarProdutoDto produtoDto)
        {
            await ValidarCadastroProduto(produtoDto.CodigoSKU, produtoDto.FornecedorId, produtoDto.CategoriaId);

            Produto produto = new Produto(produtoDto.CodigoSKU,
                                          produtoDto.Nome,
                                          produtoDto.DescricaoTecnica,
                                          produtoDto.Preco,
                                          produtoDto.UnidadeMedida,
                                          produtoDto.Estoque,
                                          produtoDto.FornecedorId,
                                          produtoDto.CategoriaId);

            return await _produtoRepository.AdicionarAsync(produto);
        }

        public async Task AtualizarAsync(AtualizarProdutoDto produtoDto)
        {
            await ValidarCadastroProduto(produtoDto.CodigoSKU, produtoDto.FornecedorId, produtoDto.CategoriaId, produtoDto.Id);

            Produto produto = await ObterProdutoPorIdAsync(produtoDto.Id);

            if (!produto.Ativo)
            {
                throw new DomainException("O produto a ser atualizado está inativo.");
            }

            produto.CodigoSKU = produtoDto.CodigoSKU;
            produto.Nome = produtoDto.Nome;
            produto.DescricaoTecnica = produtoDto.DescricaoTecnica;
            produto.AlterarPreco(produtoDto.Preco);
            produto.UnidadeMedida = produtoDto.UnidadeMedida;
            produto.Estoque = produtoDto.Estoque;
            produto.FornecedorId = produtoDto.FornecedorId;
            produto.CategoriaId = produtoDto.CategoriaId;

            await _produtoRepository.AtualizarAsync(produto);
        }

        public async Task RemoverAsync(Guid id)
        {
            await _produtoRepository.RemoverAsync(id);
        }
        
        public async Task AtivarAsync(Guid id)
        {
            Produto produto = await ObterProdutoPorIdAsync(id);

            produto.Ativar();
            await _produtoRepository.AtualizarAsync(produto);
        }
        
        public async Task InativarAsync(Guid id)
        {
            Produto produto = await ObterProdutoPorIdAsync(id);
            
            produto.Inativar();
            await _produtoRepository.AtualizarAsync(produto);
        }

        private async Task<Produto> ObterProdutoPorIdAsync(Guid id)
        {
            return (await ObterProdutoPorIdAsync(id, true))!;
        }

        private async Task<Produto?> ObterProdutoPorIdAsync(Guid id, bool throwException = true)
        {
            Produto? produto = await _produtoRepository.ObterPorIdAsync(id);
            if (throwException && produto is null)
            {
                throw new DomainException("Produto não encontrado.");
            }

            return produto;
        }

        private async Task ValidarCadastroProduto(string codigoSKU, Guid fornecedorId, Guid categoriaId, Guid? produtoId = null)
        {
            if (await ValidarCodigoSKUExistente(codigoSKU, produtoId))
            {
                throw new DomainException($"O código SKU {codigoSKU} já existente no cadastro de produtos.");
            } else if (! await ValidarFornecedorExistente(fornecedorId))
            {
                throw new DomainException($"O código do fornecedor {fornecedorId} não existe no cadastro de fornecedores.");
            } else if (! await ValidarCategoriaExistente(categoriaId))
            {
                throw new DomainException($"O código da categoria {categoriaId} não existe no cadastro de categorias.");
            }
        }

        private async Task<bool> ValidarCodigoSKUExistente(string codigoSKU, Guid? id = null)
        {
            Produto? produto = await _produtoRepository.ObterPorCodigoSKUAsync(codigoSKU);
            return produto is not null && produto.Id != id;
        }

        private async Task<bool> ValidarFornecedorExistente(Guid fornecedorId)
        {
            Fornecedor? fornecedor = await _fornecedorRepository.ObterPorIdAsync(fornecedorId);
            return fornecedor is not null;
        }

        private async Task<bool> ValidarCategoriaExistente(Guid categoriaId)
        {
            Categoria? categoria = await _categoriaRepository.ObterPorIdAsync(categoriaId);
            return categoria is not null;
        }                
    }
}