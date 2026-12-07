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

        public event Action<string>? BladWystapil;
        public MainViewModel(
            IKsiazkaRepository ksiazkaRepository,
            IKategoriaRepository kategoriaRepository)
        {
            _ksiazkaRepository = ksiazkaRepository;
            _kategoriaRepository = kategoriaRepository;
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

        [RelayCommand]
        private async Task OdswiezAsync()
        {
            try
            {
                var kategorie = await _kategoriaRepository.GetAllAsync();
                Kategorie = new ObservableCollection<Kategoria>(kategorie);

                var ksiazki = await _ksiazkaRepository.GetAllAsync();
                foreach (var k in ksiazki)
                {
                    k.KategoriaNazwa = Kategorie.FirstOrDefault(kat => kat.Id == k.KategoriaId)?.Nazwa ?? string.Empty;
                }

                Ksiazki = new ObservableCollection<Ksiazka>(ksiazki);
            }
            catch(Exception ex)
            {
                BladWystapil?.Invoke($"Nie udało się pobrać danych: {ex.Message}");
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
            }
            catch (Exception ex)
            {
                BladWystapil?.Invoke($"Nie udało się dodać książki: {ex.Message}");
            }
        }

        [RelayCommand(CanExecute = nameof(CzyWybranoKsiazke))]
        private async Task ZapiszAsync()
        {
            if (WybranaKsiazka == null) return;

            WybranaKsiazka.Waliduj();
            ZapiszCommand.NotifyCanExecuteChanged();

            if (WybranaKsiazka.HasErrors) return;
            try
            {
                await _ksiazkaRepository.UpdateAsync(WybranaKsiazka);
                var wybraneId = WybranaKsiazka.Id;
                await OdswiezAsync();
                WybranaKsiazka = Ksiazki.FirstOrDefault(x => x.Id == wybraneId);
            }
            catch (Exception ex)
            {
                BladWystapil?.Invoke($"Nie udało się zapisać książki: {ex.Message}");
            }
        }

        [RelayCommand(CanExecute = nameof(CzyWybranoKsiazke))]
        private async Task UsunAsync()
        {
            if (WybranaKsiazka == null) return;

            try
            {
                await _ksiazkaRepository.DeleteAsync(WybranaKsiazka.Id);
                WybranaKsiazka = null;
                await OdswiezAsync();
            }
            catch (Exception ex)
            {
                BladWystapil?.Invoke($"Nie udało się usunąć książki: {ex.Message}");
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

    }
}
