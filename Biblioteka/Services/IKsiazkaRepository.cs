using Biblioteka.Models;

namespace Biblioteka.Services
{
    public interface IKsiazkaRepository
    {
        Task<IReadOnlyList<Ksiazka>> GetAllAsync();
        Task<Ksiazka> GetByIdAsync(int id);
        Task<IReadOnlyList<Ksiazka>> SearchAsync(string? fraza);
        Task<IReadOnlyList<Ksiazka>> GetFilteredAsync(int? kategoriaId, string? fraza);
        Task<int> AddAsync(Ksiazka k);
        Task UpdateAsync(Ksiazka k);
        Task DeleteAsync(int id);
    }
}
