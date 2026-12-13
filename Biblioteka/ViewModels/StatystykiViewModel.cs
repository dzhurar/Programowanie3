using System.Collections.ObjectModel;
using Biblioteka.Models;
using Biblioteka.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Data.SqlClient;

namespace Biblioteka.ViewModels;

public partial class StatystykiViewModel : ObservableObject
{
    private readonly IKategoriaRepository _kategoriaRepository;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private ObservableCollection<StatystykaKategorii> _statystyki = new();

    [ObservableProperty]
    private string _komunikat = string.Empty;

    public StatystykiViewModel(IKategoriaRepository kategoriaRepository, IDialogService dialogService)
    {
        _kategoriaRepository = kategoriaRepository;
        _dialogService = dialogService;
    }

    [RelayCommand]
    public async Task WczytajAsync()
    {
        try
        {
            var dane = await _kategoriaRepository.GetStatystykiAsync();
            Statystyki = new ObservableCollection<StatystykaKategorii>(dane);
            Komunikat = $"Statystyki dla {Statystyki.Count} kategorii.";
        }
        catch (SqlException ex)
        {
            Komunikat = $"Błąd SQL ({ex.Number}): {ex.Message}";
            _dialogService.Informacja(Komunikat);
        }
        catch (Exception ex)
        {
            Komunikat = $"Błąd pobierania statystyk: {ex.Message}";
            _dialogService.Informacja(Komunikat);
        }
    }
}