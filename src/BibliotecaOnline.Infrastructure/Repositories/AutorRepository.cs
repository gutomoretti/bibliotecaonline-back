using BibliotecaOnline.Domain.Entities;
using BibliotecaOnline.Domain.Interfaces;
using BibliotecaOnline.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaOnline.Infrastructure.Repositories
{
    /// <summary>
    /// Repositório específico para autores
    /// </summary>
    public class AutorRepository : Repository<Autor>, IAutorRepository
    {
        public AutorRepository(BibliotecaContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Autor>> GetAtivosAsync()
        {
            return await _context.Autores
                .Where(a => a.Ativo)
                .OrderBy(a => a.Nome)
                .ToListAsync();
        }

        public async Task<IEnumerable<Autor>> GetByNomeAsync(string nome)
        {
            return await _context.Autores
                .Where(a => a.Nome.ToLower().Contains(nome.ToLower()) && a.Ativo)
                .OrderBy(a => a.Nome)
                .ToListAsync();
        }

        public async Task<bool> NomeExistsAsync(string nome, int? excludeId = null)
        {
            var query = _context.Autores.Where(a => a.Nome.ToLower() == nome.ToLower());
            
            if (excludeId.HasValue)
            {
                query = query.Where(a => a.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }
    }
}