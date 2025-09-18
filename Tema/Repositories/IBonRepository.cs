using Tema.Models;

namespace Tema.Repositories
{
    public interface IBonRepository : IRepository<Bon>
    {
        Task<bool> MarkAsInProgressAsync(int id);
        Task<bool> MarkAsReceivedAsync(int id);
        Task<bool> MarkAsClosedAsync(int id);
        Task<IEnumerable<Bon>> GetBonuriByGhiseuAsync(int ghiseuId);
    }
}