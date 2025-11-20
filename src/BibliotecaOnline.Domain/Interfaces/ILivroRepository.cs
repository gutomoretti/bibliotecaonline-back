using BibliotecaOnline.Domain.Entities;

namespace BibliotecaOnline.Domain.Interfaces
{
    /// <summary>
    /// Interface específica para repositório de livros
    /// </summary>
    public interface ILivroRepository : IRepository<Livro>
    {
        Task<IEnumerable<Livro>> GetAtivosAsync();
        Task<IEnumerable<Livro>> GetByTituloAsync(string titulo);
        Task<IEnumerable<Livro>> GetByAutorAsync(int autorId);
        Task<IEnumerable<Livro>> GetByGeneroAsync(int generoId);
        Task<IEnumerable<Livro>> GetByAnoPublicacaoAsync(int ano);
        Task<bool> ISBNExistsAsync(string isbn, int? excludeId = null);
        Task<Livro?> GetByISBNAsync(string isbn);
    }
}