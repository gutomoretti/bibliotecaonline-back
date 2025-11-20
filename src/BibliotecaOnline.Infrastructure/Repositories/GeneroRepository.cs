using BibliotecaOnline.Domain.Entities;
using BibliotecaOnline.Domain.Interfaces;
using BibliotecaOnline.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaOnline.Infrastructure.Repositories
{
    /// <summary>
    /// Repositório específico para gêneros
    /// </summary>
    public class GeneroRepository : Repository<Genero>, IGeneroRepository
    {
        public GeneroRepository(BibliotecaContext context) : base(context)
        {
        }

        public async Task<Genero?> GetByNomeAsync(string nome)
        {
            return await _context.Generos
                .FirstOrDefaultAsync(g => g.Nome.ToLower() == nome.ToLower());
        }

        public async Task<IEnumerable<Genero>> GetAtivosAsync()
        {
            return await _context.Generos
                .Where(g => g.Ativo)
                .OrderBy(g => g.Nome)
                .ToListAsync();
        }

        public async Task<bool> NomeExistsAsync(string nome, int? excludeId = null)
        {
            var query = _context.Generos.Where(g => g.Nome.ToLower() == nome.ToLower());
            
            if (excludeId.HasValue)
            {
                query = query.Where(g => g.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }
    }
}