using BibliotecaOnline.Domain.Entities;

namespace BibliotecaOnline.Domain.Interfaces
{
    /// <summary>
    /// Interface específica para repositório de autores
    /// </summary>
    public interface IAutorRepository : IRepository<Autor>
    {
        Task<IEnumerable<Autor>> GetAtivosAsync();
        Task<IEnumerable<Autor>> GetByNomeAsync(string nome);
        Task<bool> NomeExistsAsync(string nome, int? excludeId = null);
    }
}