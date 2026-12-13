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

        public Task<int> AddAsync(Kategoria kategoria)
        {
            var nextId = _kategorie.Count == 0 ? 1 : _kategorie.Max(x => x.Id) + 1;
            var kopia = new Kategoria
            {
                Id = nextId,
                Nazwa = kategoria.Nazwa
            };
            _kategorie.Add(kopia);
            return Task.FromResult(nextId);
        }

        public Task UpdateAsync(Kategoria kategoria)
        {
            var istniejąca = _kategorie.FirstOrDefault(x => x.Id == kategoria.Id);
            if (istniejąca is not null)
            {
                istniejąca.Nazwa = kategoria.Nazwa;
            }
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var usuwana = _kategorie.FirstOrDefault(x => x.Id == id);
            if (usuwana is not null)
            {
                _kategorie.Remove(usuwana);
            }
            return Task.CompletedTask;
        }
        public async Task PrzeniesKsiazkiIUsunKategorieAsync(int zrodlowaKategoriaId, int docelowaKategoriaId)
        {
            await Task.CompletedTask;
        }

        public async Task<IReadOnlyList<StatystykaKategorii>> GetStatystykiAsync()
        {
            var statystyki = _kategorie.Select(k => new StatystykaKategorii
            {
                KategoriaId = k.Id,
                KategoriaNazwa = k.Nazwa,
                LiczbaKsiazek = 0 // InMemory repository does not track books, so return is 0
            }).ToList();
            return await Task.FromResult(statystyki);
        }
    }
}