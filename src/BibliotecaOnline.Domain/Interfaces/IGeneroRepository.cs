using BibliotecaOnline.Domain.Entities;

namespace BibliotecaOnline.Domain.Interfaces
{
    /// <summary>
    /// Interface específica para repositório de gêneros
    /// </summary>
    public interface IGeneroRepository : IRepository<Genero>
    {
        Task<Genero?> GetByNomeAsync(string nome);
        Task<IEnumerable<Genero>> GetAtivosAsync();
        Task<bool> NomeExistsAsync(string nome, int? excludeId = null);
    }
}