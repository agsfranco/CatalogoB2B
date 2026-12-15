using AutoMapper;
using CatalogoB2B.Application.DTOs.Enderecos;
using CatalogoB2B.Application.DTOs.Fornecedores;
using CatalogoB2B.Application.Interfaces;
using CatalogoB2B.Domain.Entities;
using CatalogoB2B.Domain.Enums;
using CatalogoB2B.Domain.Exceptions;
using CatalogoB2B.Domain.Interfaces;

namespace CatalogoB2B.Application.Services
{
    public class FornecedorService : IFornecedorService
    {
        private readonly IFornecedorRepository _fornecedorRepository;
        private readonly IMapper _mapper;

        public FornecedorService(IFornecedorRepository fornecedorRepository, IMapper mapper)
        {
            _fornecedorRepository = fornecedorRepository;
            _mapper = mapper;
        }

        public async Task<FornecedorResponseDto?> ObterPorIdAsync(Guid id)
        {
            return _mapper.Map<FornecedorResponseDto?>(await ObterFornecedorPorIdAsync(id,false));
        }

        public async Task<FornecedorResponseDto?> ObterPorDocumentoAsync(string documento)
        {
            return _mapper.Map<FornecedorResponseDto?>(await ObterFornecedorPorDocumentoAsync(documento,false));
        }

        public async Task<IEnumerable<FornecedorResponseDto>> ListarAsync(StatusFiltro statusFiltro = StatusFiltro.Ativos)
        {
            return _mapper.Map<IEnumerable<FornecedorResponseDto>>(await _fornecedorRepository.ListarAsync(statusFiltro));
        }

        public async Task<Guid> AdicionarAsync(AdicionarFornecedorDto fornecedorDto)
        {
            var fornecedor = await ObterFornecedorPorDocumentoAsync(fornecedorDto.Documento, false);
            if (fornecedor is not null)
            {
                throw new DomainException($"Já existe no cadastro um fornecedor com o Documento informado: {fornecedorDto.Documento}");
            }

            fornecedor = new Fornecedor(fornecedorDto.Nome,
                                        fornecedorDto.NomeFantasia,
                                        fornecedorDto.TipoFornecedor,
                                        fornecedorDto.Documento,
                                        fornecedorDto.Email,
                                        fornecedorDto.Telefone);
            
            if (fornecedorDto.Enderecos.Any())
            {
                foreach (var enderecoDto in fornecedorDto.Enderecos)
                {
                    var endereco = _mapper.Map<Endereco>(enderecoDto);
                    fornecedor.Enderecos.Add(endereco);
                }
            }
            
            return await _fornecedorRepository.AdicionarAsync(fornecedor);
        }

        public async Task AtualizarAsync(AtualizarFornecedorDto fornecedorDto)
        {
            var fornecedor = await ObterFornecedorPorDocumentoAsync(fornecedorDto.Documento, false);
            if (fornecedor is not null && fornecedor.Id != fornecedorDto.Id)
            {
                throw new DomainException($"Já existe no cadastro um fornecedor com o Documento informado: {fornecedorDto.Documento}");
            }
            
            await _fornecedorRepository.AtualizarAsync(_mapper.Map<Fornecedor>(fornecedorDto));
        }

        public async Task<FornecedorResponseDto?> ObterComEnderecoPorDocumentoAsync(string documento)
        {
            return _mapper.Map<FornecedorResponseDto?>(await _fornecedorRepository.ObterComEnderecoPorDocumentoAsync(documento));
        }

        public async Task<FornecedorResponseDto?> ObterComEnderecoPorIdAsync(Guid id)
        {
            return _mapper.Map<FornecedorResponseDto?>(await _fornecedorRepository.ObterComEnderecoPorIdAsync(id));
        }

        public async Task RemoverAsync(Guid id)
        {
            await _fornecedorRepository.RemoverAsync(id);
        }

        public async Task AtivarAsync(Guid id)
        {
            Fornecedor fornecedor = (await ObterFornecedorComEnderecoPorIdAsync(id))!;
            fornecedor.Ativar();
            if (fornecedor.Enderecos is not null && fornecedor.Enderecos.Any())
            {
                foreach (Endereco endereco in fornecedor.Enderecos)
                {
                    if (endereco is not null) endereco.Ativar();
                }
            }            

            await _fornecedorRepository.AtualizarAsync(fornecedor);
        }

        public async Task InativarAsync(Guid id)
        {
            Fornecedor fornecedor = (await ObterFornecedorComEnderecoPorIdAsync(id))!;
            fornecedor.Inativar();
            if (fornecedor.Enderecos is not null && fornecedor.Enderecos.Any())
            {
                foreach (Endereco endereco in fornecedor.Enderecos)
                {
                    if (endereco is not null) endereco.Inativar();
                }
            }

            await _fornecedorRepository.AtualizarAsync(fornecedor);
        }        

        public async Task<Guid> AdicionarEnderecoAsync(AdicionarEnderecoDto enderecoDto)
        {
            return await _fornecedorRepository.AdicionarEnderecoAsync(_mapper.Map<Endereco>(enderecoDto));
        }
        
        public async Task AtualizarEnderecoAsync(AtualizarEnderecoDto enderecoDto)
        {
            await _fornecedorRepository.AtualizarEnderecoAsync(_mapper.Map<Endereco>(enderecoDto));
        }

        public async Task RemoverEnderecoAsync(Guid id)
        {
            await _fornecedorRepository.RemoverEnderecoAsync(id);
        }

        private async Task<Fornecedor?> ObterFornecedorPorIdAsync(Guid id, bool throwException = true)
        {
            Fornecedor? fornecedor = await _fornecedorRepository.ObterPorIdAsync(id);
            if (throwException && fornecedor is null)
            {
                throw new DomainException("Fornecedor não encontrado.");
            }

            return fornecedor;
        }

        private async Task<Fornecedor?> ObterFornecedorPorDocumentoAsync(string documento, bool throwException = true)
        {
            Fornecedor? fornecedor = await _fornecedorRepository.ObterPorDocumentoAsync(documento);
            if (throwException && fornecedor is null)
            {
                throw new DomainException("Fornecedor não encontrado.");
            }

            return fornecedor;
        }

        private async Task<Fornecedor?> ObterFornecedorComEnderecoPorIdAsync(Guid id, bool throwException = true)
        {
            Fornecedor? fornecedor = await _fornecedorRepository.ObterComEnderecoPorIdAsync(id);
            if (throwException && fornecedor is null)
            {
                throw new DomainException("Fornecedor não encontrado.");
            }

            return fornecedor;
        }
    }
}