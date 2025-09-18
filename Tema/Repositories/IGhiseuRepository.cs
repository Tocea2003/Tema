using Tema.Models;

namespace Tema.Repositories
{
    public interface IGhiseuRepository : IRepository<Ghiseu>
    {
        Task<bool> MarkAsActiveAsync(int id);
        Task<bool> MarkAsInactiveAsync(int id);
        Task<IEnumerable<Ghiseu>> GetActiveGhiseeAsync();
    }
}