using AutoMapper;
using CatalogoB2B.Application.DTOs.Categorias;
using CatalogoB2B.Application.DTOs.Enderecos;
using CatalogoB2B.Application.DTOs.Fornecedores;
using CatalogoB2B.Application.DTOs.Produtos;
using CatalogoB2B.Domain.Entities;

namespace CatalogoB2B.Application.Configurations
{
    public class AutomapperConfig: Profile
    {
        public AutomapperConfig()
        {
            CreateMap<Categoria, CategoriaResponseDto>().ReverseMap();
            CreateMap<Categoria, AdicionarCategoriaDto>().ReverseMap();

            CreateMap<Produto, ProdutoResponseDto>().ReverseMap();
            CreateMap<Produto, AdicionarProdutoDto>().ReverseMap();

            CreateMap<Fornecedor, FornecedorResponseDto>().ReverseMap();
            CreateMap<Fornecedor, AdicionarFornecedorDto>().ReverseMap();

            CreateMap<Endereco, EnderecoResponseDto>().ReverseMap();
            CreateMap<Endereco, AdicionarEnderecoDto>().ReverseMap();
        }        
    }
}