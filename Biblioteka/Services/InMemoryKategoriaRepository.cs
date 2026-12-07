using Biblioteka.Models;

namespace Biblioteka.Services
{
    public class InMemoryKategoriaRepository : IKategoriaRepository
    {
        private readonly List<Kategoria> _kategorie;

        public InMemoryKategoriaRepository()
        {
            _kategorie = new List<Kategoria>
            {
                new Kategoria { Id = 1, Nazwa = "Fantastyka" },
                new Kategoria { Id = 2, Nazwa = "Kryminał" },
                new Kategoria { Id = 3, Nazwa = "Biografie" },
                new Kategoria { Id = 4, Nazwa = "Programowanie" }
            };
        }

        public Task<IReadOnlyList<Kategoria>> GetAllAsync()
        {
            var kopie = _kategorie
                .Select(k => new Kategoria
                {
                    Id = k.Id,
                    Nazwa = k.Nazwa
                })
                .ToList();

            return Task.FromResult<IReadOnlyList<Kategoria>>(kopie);
        }
    }
}