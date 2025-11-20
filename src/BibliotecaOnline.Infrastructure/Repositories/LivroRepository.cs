using BibliotecaOnline.Domain.Entities;
using BibliotecaOnline.Domain.Interfaces;
using BibliotecaOnline.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaOnline.Infrastructure.Repositories
{
    /// <summary>
    /// Repositório específico para livros
    /// </summary>
    public class LivroRepository : Repository<Livro>, ILivroRepository
    {
        public LivroRepository(BibliotecaContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Livro>> GetAtivosAsync()
        {
            return await _context.Livros
                .Include(l => l.Autor)
                .Include(l => l.Genero)
                .Where(l => l.Ativo)
                .OrderBy(l => l.Titulo)
                .ToListAsync();
        }

        public async Task<IEnumerable<Livro>> GetByTituloAsync(string titulo)
        {
            return await _context.Livros
                .Include(l => l.Autor)
                .Include(l => l.Genero)
                .Where(l => l.Titulo.ToLower().Contains(titulo.ToLower()) && l.Ativo)
                .OrderBy(l => l.Titulo)
                .ToListAsync();
        }

        public async Task<IEnumerable<Livro>> GetByAutorAsync(int autorId)
        {
            return await _context.Livros
                .Include(l => l.Autor)
                .Include(l => l.Genero)
                .Where(l => l.AutorId == autorId && l.Ativo)
                .OrderBy(l => l.Titulo)
                .ToListAsync();
        }

        public async Task<IEnumerable<Livro>> GetByGeneroAsync(int generoId)
        {
            return await _context.Livros
                .Include(l => l.Autor)
                .Include(l => l.Genero)
                .Where(l => l.GeneroId == generoId && l.Ativo)
                .OrderBy(l => l.Titulo)
                .ToListAsync();
        }

        public async Task<IEnumerable<Livro>> GetByAnoPublicacaoAsync(int ano)
        {
            return await _context.Livros
                .Include(l => l.Autor)
                .Include(l => l.Genero)
                .Where(l => l.AnoPublicacao == ano && l.Ativo)
                .OrderBy(l => l.Titulo)
                .ToListAsync();
        }

        public async Task<bool> ISBNExistsAsync(string isbn, int? excludeId = null)
        {
            if (string.IsNullOrEmpty(isbn))
                return false;

            var query = _context.Livros.Where(l => l.ISBN == isbn);
            
            if (excludeId.HasValue)
            {
                query = query.Where(l => l.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<Livro?> GetByISBNAsync(string isbn)
        {
            return await _context.Livros
                .Include(l => l.Autor)
                .Include(l => l.Genero)
                .FirstOrDefaultAsync(l => l.ISBN == isbn);
        }

        public override async Task<Livro?> GetByIdAsync(int id)
        {
            return await _context.Livros
                .Include(l => l.Autor)
                .Include(l => l.Genero)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public override async Task<IEnumerable<Livro>> GetAllAsync()
        {
            return await _context.Livros
                .Include(l => l.Autor)
                .Include(l => l.Genero)
                .OrderBy(l => l.Titulo)
                .ToListAsync();
        }
    }
}