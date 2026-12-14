using System.Collections.ObjectModel;
using Biblioteka.Models;
using Biblioteka.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Data.SqlClient;

namespace Biblioteka.ViewModels;

public partial class KategorieViewModel : ObservableObject
{
    private readonly IKategoriaRepository _kategoriaRepository;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private ObservableCollection<Kategoria> _kategorie = new();

    [ObservableProperty]
    private Kategoria? _wybranaKategoria;

    [ObservableProperty]
    private string _nazwaEdytowana = string.Empty;

    [ObservableProperty]
    private string _komunikat = string.Empty;

    public KategorieViewModel(IKategoriaRepository kategoriaRepository, IDialogService dialogService)
    {
        _kategoriaRepository = kategoriaRepository;
        _dialogService = dialogService;
    }

    partial void OnWybranaKategoriaChanged(Kategoria? value)
    {
        NazwaEdytowana = value?.Nazwa ?? string.Empty;
    }

    [RelayCommand]
    public async Task WczytajAsync()
    {
        try
        {
            var lista = await _kategoriaRepository.GetAllAsync();
            Kategorie = new ObservableCollection<Kategoria>(lista);
            WybranaKategoria = Kategorie.FirstOrDefault();
            Komunikat = $"Wczytano {Kategorie.Count} kategorii.";
        }
        catch (SqlException ex)
        {
            Komunikat = $"Błąd bazy danych (kod {ex.Number}): {ex.Message}";
            _dialogService.Informacja(Komunikat);
        }
        catch (Exception ex)
        {
            Komunikat = $"Błąd odczytu kategorii: {ex.Message}";
            _dialogService.Informacja(Komunikat);
        }
    }

    [RelayCommand]
    private async Task DodajAsync()
    {
        if (string.IsNullOrWhiteSpace(NazwaEdytowana))
        {
            Komunikat = "Podaj nazwę kategorii.";
            return;
        }

        try
        {
            var nowa = new Kategoria { Nazwa = NazwaEdytowana.Trim() };
            nowa.Id = await _kategoriaRepository.AddAsync(nowa);
            Kategorie.Add(nowa);
            WybranaKategoria = nowa;
            Komunikat = $"Dodano kategorię \"{nowa.Nazwa}\".";
        }
        catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
        {
            Komunikat = "Kategoria o takiej nazwie już istnieje.";
            _dialogService.Informacja(Komunikat);
        }
        catch (SqlException ex)
        {
            Komunikat = $"Błąd SQL ({ex.Number}): {ex.Message}";
            _dialogService.Informacja(Komunikat);
        }
    }

    [RelayCommand]
    private async Task ZapiszAsync()
    {
        if (WybranaKategoria is null || string.IsNullOrWhiteSpace(NazwaEdytowana))
        {
            Komunikat = "Wybierz kategorię i podaj poprawną nazwę.";
            return;
        }

        try
        {
            WybranaKategoria.Nazwa = NazwaEdytowana.Trim();
            await _kategoriaRepository.UpdateAsync(WybranaKategoria);

            var odswiezone = await _kategoriaRepository.GetAllAsync();
            int wybranyId = WybranaKategoria.Id;
            Kategorie = new ObservableCollection<Kategoria>(odswiezone);
            WybranaKategoria = Kategorie.FirstOrDefault(k => k.Id == wybranyId);
            Komunikat = "Zapisano zmiany kategorii.";
        }
        catch (SqlException ex)
        {
            Komunikat = $"Błąd zapisu kategorii ({ex.Number}): {ex.Message}";
            _dialogService.Informacja(Komunikat);
        }
    }

    [RelayCommand]
    private async Task UsunAsync()
    {
        if (WybranaKategoria is null)
        {
            return;
        }

        bool potwierdzono = _dialogService.Potwierdz($"Czy na pewno usunąć kategorię \"{WybranaKategoria.Nazwa}\"?");
        if (!potwierdzono)
        {
            return;
        }

        try
        {
            int idDoUsuniecia = WybranaKategoria.Id;
            await _kategoriaRepository.DeleteAsync(idDoUsuniecia);

            var usuwana = Kategorie.FirstOrDefault(k => k.Id == idDoUsuniecia);
            if (usuwana is not null)
            {
                Kategorie.Remove(usuwana);
            }

            WybranaKategoria = Kategorie.FirstOrDefault();
            Komunikat = "Usunięto kategorię.";
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            // Foreign key constraint violation: books still reference this category
            Komunikat = "Nie można usunąć kategorii, ponieważ są do niej przypisane książki.";
            _dialogService.Informacja(Komunikat);
        }
        catch (SqlException ex)
        {
            Komunikat = $"Błąd usuwania kategorii ({ex.Number}): {ex.Message}";
            _dialogService.Informacja(Komunikat);
        }
    }
    [ObservableProperty]
    private Kategoria? _docelowaKategoria;

    [RelayCommand]
    private async Task PrzeniesIUsunAsync()
    {
        if (WybranaKategoria is null || DocelowaKategoria is null)
        {
            Komunikat = "Wybierz kategorię źródłową oraz docelową.";
            return;
        }

        if (WybranaKategoria.Id == DocelowaKategoria.Id)
        {
            Komunikat = "Wybierz inną kategorię docelową niż usuwana.";
            return;
        }

        bool potwierdzono = _dialogService.Potwierdz(
            $"Przenieść wszystkie książki z \"{WybranaKategoria.Nazwa}\" do \"{DocelowaKategoria.Nazwa}\" i usunąć \"{WybranaKategoria.Nazwa}\"?");
        if (!potwierdzono)
        {
            return;
        }

        try
        {
            int zrodloId = WybranaKategoria.Id;
            await _kategoriaRepository.PrzeniesKsiazkiIUsunKategorieAsync(zrodloId, DocelowaKategoria.Id);

            await WczytajAsync();
            Komunikat = "Przeniesiono książki i usunięto kategorię w ramach transakcji.";
        }
        catch (SqlException ex)
        {
            Komunikat = $"Błąd transakcji SQL ({ex.Number}): wykonano wycofanie zmian.";
            _dialogService.Informacja(Komunikat);
        }
        catch (Exception ex)
        {
            Komunikat = $"Błąd operacji: {ex.Message}";
            _dialogService.Informacja(Komunikat);
        }
    }
}