using Biblioteka.Models;
using Biblioteka.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;


namespace Biblioteka.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IKsiazkaRepository _ksiazkaRepository;
        private readonly IKategoriaRepository _kategoriaRepository;
        private readonly IDialogService _dialogService;

        public event Action<string>? BladWystapil;
        public MainViewModel(
            IKsiazkaRepository ksiazkaRepository,
            IKategoriaRepository kategoriaRepository,
            IDialogService dialogService)
        {
            _ksiazkaRepository = ksiazkaRepository;
            _kategoriaRepository = kategoriaRepository;
            _dialogService = dialogService;
        }
        [ObservableProperty]
        private ObservableCollection<Ksiazka> _ksiazki = new();

        [ObservableProperty]
        private ObservableCollection<Kategoria> _kategorie = new();

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ZapiszCommand))]
        [NotifyCanExecuteChangedFor(nameof(UsunCommand))]
        private Ksiazka? _wybranaKsiazka;

        private bool CzyWybranoKsiazke() => WybranaKsiazka != null && !WybranaKsiazka.HasErrors;

        [ObservableProperty]
        private string _komunikat = "Gotowe.";

        [RelayCommand]
        private async Task OdswiezAsync()
        {
            try
            {
                Komunikat = "Ładowanie danych...";

                var kategorie = await _kategoriaRepository.GetAllAsync();
                Kategorie = new ObservableCollection<Kategoria>(kategorie);

                var ksiazki = await _ksiazkaRepository.GetAllAsync();
                foreach (var k in ksiazki)
                {
                    k.KategoriaNazwa = Kategorie.FirstOrDefault(kat => kat.Id == k.KategoriaId)?.Nazwa ?? string.Empty;
                }

                Ksiazki = new ObservableCollection<Ksiazka>(ksiazki);
                Komunikat = $"Wczytano {Ksiazki.Count} książek.";
            }
            catch (Exception ex)
            {
                Komunikat = $"Błąd odczytu danych: {ex.Message}";
                _dialogService.Informacja(Komunikat);
            }
        }

        [ObservableProperty]
        private string _frazaWyszukiwania = string.Empty;

        [RelayCommand]
        private async Task SzukajAsync()
        {
            try
            {
                var wyniki = await _ksiazkaRepository.SearchAsync(FrazaWyszukiwania);

                foreach (var k in wyniki)
                {
                    if (string.IsNullOrEmpty(k.KategoriaNazwa))
                    {
                        k.KategoriaNazwa = Kategorie.FirstOrDefault(kat => kat.Id == k.KategoriaId)?.Nazwa ?? string.Empty;
                    }
                }

                Ksiazki = new ObservableCollection<Ksiazka>(wyniki);
                Komunikat = string.IsNullOrWhiteSpace(FrazaWyszukiwania)
                    ? $"Wyświetlono wszystkie książki ({Ksiazki.Count})."
                    : $"Znaleziono {Ksiazki.Count} książek dla frazy \"{FrazaWyszukiwania}\".";
            }
            catch (Exception ex)
            {
                Komunikat = $"Błąd podczas wyszukiwania: {ex.Message}";
                _dialogService.Informacja(Komunikat);
            }
        }

        partial void OnFrazaWyszukiwaniaChanged(string value)
        {
            SzukajCommand.Execute(null);
        }

        [RelayCommand]
        private void WyczyscSzukanie()
        {
            FrazaWyszukiwania = string.Empty;
        }

        [ObservableProperty]
        private ObservableCollection<Kategoria> _kategorieFiltru = new();

        [ObservableProperty]
        private int _wybranaKategoriaId; // 0 = Wszystkie

        partial void OnWybranaKategoriaIdChanged(int value)
        {
            _ = ZastosujFiltrAsync();
        }

        private async Task ZastosujFiltrAsync()
        {
            try
            {
                int? katId = WybranaKategoriaId > 0 ? WybranaKategoriaId : null;
                var ksiazki = await _ksiazkaRepository.GetFilteredAsync(katId, FrazaWyszukiwania);

                foreach (var k in ksiazki)
                {
                    if (string.IsNullOrEmpty(k.KategoriaNazwa))
                    {
                        k.KategoriaNazwa = Kategorie.FirstOrDefault(kat => kat.Id == k.KategoriaId)?.Nazwa ?? string.Empty;
                    }
                }

                Ksiazki = new ObservableCollection<Ksiazka>(ksiazki);
                Komunikat = $"Wyświetlono {Ksiazki.Count} książek.";
            }
            catch (Exception ex)
            {
                Komunikat = $"Błąd filtrowania: {ex.Message}";
                _dialogService.Informacja(Komunikat);
            }
        }

        [RelayCommand]
        private async Task DodajAsync()
        {
            try
            {
                var nowa = new Ksiazka
                {
                    Tytul = "Nowa książka",
                    Autor = "Autor",
                    KategoriaId = Kategorie.FirstOrDefault()?.Id ?? 1
                };

                var id = await _ksiazkaRepository.AddAsync(nowa);
                nowa.Id = id;
                await OdswiezAsync();
                WybranaKsiazka = Ksiazki.FirstOrDefault(x => x.Id == id);
                Komunikat = $"Dodano książkę (Id: {id}).";
            }
            catch (Exception ex)
            {
                Komunikat = $"Błąd dodawania książki: {ex.Message}";
                _dialogService.Informacja(Komunikat);
            }
        }

        [RelayCommand(CanExecute = nameof(CzyWybranoKsiazke))]
        private async Task ZapiszAsync()
        {
            if (WybranaKsiazka == null) return;

            WybranaKsiazka.Waliduj();
            ZapiszCommand.NotifyCanExecuteChanged();

            if (WybranaKsiazka.HasErrors)
            {
                Komunikat = "Popraw błędy walidacji przed zapisem.";
                return;
            }

            try
            {
                await _ksiazkaRepository.UpdateAsync(WybranaKsiazka);
                var wybraneId = WybranaKsiazka.Id;
                await OdswiezAsync();
                WybranaKsiazka = Ksiazki.FirstOrDefault(x => x.Id == wybraneId);
                Komunikat = "Zapisano zmiany.";
            }
            catch (Exception ex)
            {
                Komunikat = $"Błąd zapisu książki: {ex.Message}";
                _dialogService.Informacja(Komunikat);
            }
        }

        [RelayCommand(CanExecute = nameof(CzyWybranoKsiazke))]
        private async Task UsunAsync()
        {
            if (WybranaKsiazka == null) return;

            bool potwierdzono = _dialogService.Potwierdz(
                $"Czy na pewno chcesz usunąć książkę \"{WybranaKsiazka.Tytul}\"?");

            if (!potwierdzono) return;

            try
            {
                await _ksiazkaRepository.DeleteAsync(WybranaKsiazka.Id);
                WybranaKsiazka = null;
                await OdswiezAsync();
                Komunikat = "Usunięto książkę.";
            }
            catch (Exception ex)
            {
                Komunikat = $"Błąd usuwania książki: {ex.Message}";
                _dialogService.Informacja(Komunikat);
            }
        }
        partial void OnWybranaKsiazkaChanged(Ksiazka? oldValue, Ksiazka? newValue)
        {
            if (oldValue is not null)
            {
                oldValue.ErrorsChanged -= WybranaKsiazka_ErrorsChanged;
            }

            if (newValue is not null)
            {
                newValue.ErrorsChanged += WybranaKsiazka_ErrorsChanged;
            }

            ZapiszCommand.NotifyCanExecuteChanged();
        }
        private void WybranaKsiazka_ErrorsChanged(object? sender, System.ComponentModel.DataErrorsChangedEventArgs e)
        {
            ZapiszCommand.NotifyCanExecuteChanged();
        }

        [RelayCommand]
        private async Task ZarzadzajKategoriamiAsync()
        {
            var kategorieVm = new KategorieViewModel(_kategoriaRepository, _dialogService);
            _dialogService.OtworzOknoKategorii(kategorieVm);

            await OdswiezAsync();
        }
        [RelayCommand]
        private void PokazStatystyki()
        {
            var vm = new StatystykiViewModel(_kategoriaRepository, _dialogService);
            _dialogService.OtworzOknoStatystyk(vm);
        }
    }
}
