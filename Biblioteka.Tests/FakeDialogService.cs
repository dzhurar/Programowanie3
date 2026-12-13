using Biblioteka.Services;
using Biblioteka.ViewModels;

namespace Biblioteka.Tests;

public sealed class FakeDialogService : IDialogService
{
    public bool PotwierdzOdpowiedz { get; set; } = true;
    public List<string> Informacje { get; } = new();

    public void Informacja(string komunikat)
    {
        Informacje.Add(komunikat);
    }

    public bool Potwierdz(string pytanie)
    {
        return PotwierdzOdpowiedz;
    }

    public void OtworzOknoKategorii(KategorieViewModel viewModel)
    {
    }

    public void OtworzOknoStatystyk(StatystykiViewModel viewModel)
    {
    }
}