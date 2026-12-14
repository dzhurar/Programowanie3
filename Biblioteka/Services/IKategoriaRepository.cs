using Biblioteka.Models;

namespace Biblioteka.Services
{
    public interface IKategoriaRepository
    {
        Task<IReadOnlyList<Kategoria>> GetAllAsync();
        Task<int> AddAsync(Kategoria kategoria);
        Task UpdateAsync(Kategoria kategoria);
        Task DeleteAsync(int id);
        Task PrzeniesKsiazkiIUsunKategorieAsync(int zrodlowaKategoriaId, int docelowaKategoriaId);
        Task<IReadOnlyList<StatystykaKategorii>> GetStatystykiAsync();
    }
}
