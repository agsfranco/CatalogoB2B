using CatalogoB2B.Domain.Entities;
using CatalogoB2B.Domain.Interfaces;
using CatalogoB2B.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace CatalogoB2B.Infrastructure.Repositories
{
    public class FornecedorRepository : BaseRepository<Fornecedor>, IFornecedorRepository
    {
        protected readonly DbSet<Endereco> _dbSetEndereco;
        public FornecedorRepository(CatalogoDbContext context) : base(context)
        {
            _dbSetEndereco = context.Set<Endereco>();
        }

        public async Task<Fornecedor?> ObterComEnderecoPorDocumentoAsync(string documento)
        {
            return await _dbSet.AsNoTracking()
                               .Include(f => f.Enderecos)
                               .FirstOrDefaultAsync(f => f.Documento == documento);            
        }

        public async Task<Fornecedor?> ObterComEnderecoPorIdAsync(Guid id)
        {
            return await _dbSet.AsNoTracking()
                               .Include(f => f.Enderecos)
                               .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<Fornecedor?> ObterPorDocumentoAsync(string documento)
        {
            return await _dbSet.AsNoTracking()
                               .FirstOrDefaultAsync(f => f.Documento == documento);
        }

        public async Task<Guid> AdicionarEnderecoAsync(Endereco endereco)
        {
            _dbSetEndereco.Add(endereco);
            await _context.SaveChangesAsync();
            return endereco.Id;
        }

        public async Task AtualizarEnderecoAsync(Endereco endereco)
        {
            _dbSetEndereco.Update(endereco);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverEnderecoAsync(Guid id)
        {
            var endereco = await _dbSetEndereco.FindAsync(id);
            if (endereco != null)
            {
                _dbSetEndereco.Remove(endereco);
                await _context.SaveChangesAsync();
            }
        }
    }
}