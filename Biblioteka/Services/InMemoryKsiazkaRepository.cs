using Biblioteka.Models;

namespace Biblioteka.Services
{
    public class InMemoryKsiazkaRepository : IKsiazkaRepository
    {
        private readonly List<Ksiazka> _ksiazki;

        public InMemoryKsiazkaRepository()
        {
            _ksiazki = new List<Ksiazka>
            {
                new Ksiazka { Id = 6, Tytul = "Harry Potter i Kamień Filozoficzny", Autor = "J.K. Rowling", RokWydania = 1997, KategoriaId = 1, Przeczytana = true },
                new Ksiazka { Id = 7, Tytul = "Władca Pierścieni", Autor = "J.R.R. Tolkien", RokWydania = 1954, KategoriaId = 1, Przeczytana = false },
                new Ksiazka { Id = 8, Tytul = "Zbrodnia i kara", Autor = "Fiodor Dostojewski", RokWydania = 1866, KategoriaId = 2, Przeczytana = true },
                new Ksiazka { Id = 9, Tytul = "Lalka", Autor = "Bolesław Prus", RokWydania = 1890, KategoriaId = 2, Przeczytana = false },
                new Ksiazka { Id = 10, Tytul = "Atomowe nawyki", Autor = "James Clear", RokWydania = null, KategoriaId = 3, Przeczytana = false },
                new Ksiazka { Id = 11, Tytul = "Sapiens. Od zwierząt do bogów", Autor = "Yuval Noah Harari", RokWydania = 2011, KategoriaId = 3, Przeczytana = true },
                new Ksiazka { Id = 12, Tytul = "Efektywny programista", Autor = "Robert C. Martin", RokWydania = null, KategoriaId = 4, Przeczytana = false },
                new Ksiazka { Id = 13, Tytul = "Diuna", Autor = "Frank Herbert", RokWydania = 1965, KategoriaId = 1, Przeczytana = true },
                new Ksiazka { Id = 14, Tytul = "Dziewczyna z pociągu", Autor = "Paula Hawkins", RokWydania = null, KategoriaId = 2, Przeczytana = false },
                new Ksiazka { Id = 15, Tytul = "Steve Jobs. Biografia", Autor = "Walter Isaacson", RokWydania = 2011, KategoriaId = 3, Przeczytana = true }
            };
        }

        public Task<IReadOnlyList<Ksiazka>> GetAllAsync()
        {
            var kopie = _ksiazki.Select(KopiujKsiazke).ToList();
            return Task.FromResult<IReadOnlyList<Ksiazka>>(kopie);
        }

        public Task<Ksiazka?> GetByIdAsync(int id)
        {
            var ksiazka = _ksiazki.FirstOrDefault(x => x.Id == id);
            return Task.FromResult(ksiazka == null ? null : KopiujKsiazke(ksiazka));
        }

        public Task<IReadOnlyList<Ksiazka>> SearchAsync(string? fraza)
        {
            if (string.IsNullOrWhiteSpace(fraza))
            {
                return GetAllAsync();
            }

            string wzorzec = fraza.Trim();
            var dopasowane = _ksiazki
                .Where(k =>
                    k.Tytul.Contains(wzorzec, StringComparison.OrdinalIgnoreCase) ||
                    k.Autor.Contains(wzorzec, StringComparison.OrdinalIgnoreCase))
                .Select(KopiujKsiazke)
                .ToList();

            return Task.FromResult<IReadOnlyList<Ksiazka>>(dopasowane);
        }

        public Task<IReadOnlyList<Ksiazka>> GetFilteredAsync(int? kategoriaId, string? fraza)
        {
            IEnumerable<Ksiazka> query = _ksiazki.Select(KopiujKsiazke);

            if (kategoriaId.HasValue && kategoriaId.Value > 0)
            {
                query = query.Where(k => k.KategoriaId == kategoriaId.Value);
            }

            if (!string.IsNullOrWhiteSpace(fraza))
            {
                string wzorzec = fraza.Trim();
                query = query.Where(k =>
                    k.Tytul.Contains(wzorzec, StringComparison.OrdinalIgnoreCase) ||
                    k.Autor.Contains(wzorzec, StringComparison.OrdinalIgnoreCase));
            }

            return Task.FromResult<IReadOnlyList<Ksiazka>>(query.ToList());
        }

        public bool SymulujBladDodawania { get; set; }

        public Task<int> AddAsync(Ksiazka k)
        {
            if (SymulujBladDodawania)
            {
                throw new InvalidOperationException("Symulowany błąd zapisu w repozytorium (AddAsync).");
            }

            var nextId = _ksiazki.Count == 0 ? 1 : _ksiazki.Max(x => x.Id) + 1;
            var kopia = KopiujKsiazke(k);
            kopia.Id = nextId;
            _ksiazki.Add(kopia);
            return Task.FromResult(nextId);
        }

        public Task UpdateAsync(Ksiazka k)
        {
            var istniejąca = _ksiazki.FirstOrDefault(x => x.Id == k.Id);
            if (istniejąca != null)
            {
                istniejąca.Tytul = k.Tytul;
                istniejąca.Autor = k.Autor;
                istniejąca.RokWydania = k.RokWydania;
                istniejąca.KategoriaId = k.KategoriaId;
                istniejąca.Przeczytana = k.Przeczytana;
                istniejąca.KategoriaNazwa = k.KategoriaNazwa;
            }

            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var ksiazka = _ksiazki.FirstOrDefault(x => x.Id == id);
            if (ksiazka != null)
            {
                _ksiazki.Remove(ksiazka);
            }

            return Task.CompletedTask;
        }

        private static Ksiazka KopiujKsiazke(Ksiazka zrodlo)
        {
            return new Ksiazka
            {
                Id = zrodlo.Id,
                Tytul = zrodlo.Tytul,
                Autor = zrodlo.Autor,
                RokWydania = zrodlo.RokWydania,
                KategoriaId = zrodlo.KategoriaId,
                Przeczytana = zrodlo.Przeczytana,
                KategoriaNazwa = zrodlo.KategoriaNazwa
            };
        }
    }
}