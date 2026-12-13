using Biblioteka.Services;
using Biblioteka.ViewModels;

namespace Biblioteka.Tests;

public class MainViewModelTests
{
    private static MainViewModel CreateViewModel(out FakeDialogService dialogService)
    {
        // Use in-memory repositories so tests run without SQL Server
        var ksiazkaRepo = new InMemoryKsiazkaRepository();
        var kategoriaRepo = new InMemoryKategoriaRepository();
        dialogService = new FakeDialogService();

        return new MainViewModel(ksiazkaRepo, kategoriaRepo, dialogService);
    }

    [Fact]
    public async Task OdswiezCommand_ShouldLoadInitialBooksAndCategories()
    {
        // Arrange
        var vm = CreateViewModel(out _);

        // Act
        await vm.OdswiezCommand.ExecuteAsync(null);

        // Assert
        Assert.NotEmpty(vm.Kategorie);
        Assert.NotEmpty(vm.Ksiazki);
    }

    [Fact]
    public async Task DodajAndZapisz_ShouldAddNewBookToCollection()
    {
        // Arrange
        var vm = CreateViewModel(out _);
        await vm.OdswiezCommand.ExecuteAsync(null);
        int initialCount = vm.Ksiazki.Count;

        // Act
        await vm.DodajCommand.ExecuteAsync(null);
        Assert.NotNull(vm.WybranaKsiazka);

        vm.WybranaKsiazka!.Tytul = "Testowa książka";
        vm.WybranaKsiazka.Autor = "Jan Kowalski";
        vm.WybranaKsiazka.KategoriaId = vm.Kategorie.First().Id;

        await vm.ZapiszCommand.ExecuteAsync(null);

        // Assert
        Assert.Equal(initialCount + 1, vm.Ksiazki.Count);
        Assert.Contains(vm.Ksiazki, k => k.Tytul == "Testowa książka" && k.Autor == "Jan Kowalski");
    }

    [Fact]
    public async Task UsunCommand_WhenConfirmed_ShouldDeleteSelectedBook()
    {
        // Arrange
        var vm = CreateViewModel(out var dialog);
        dialog.PotwierdzOdpowiedz = true;
        await vm.OdswiezCommand.ExecuteAsync(null);

        var toDelete = vm.Ksiazki.First();
        vm.WybranaKsiazka = toDelete;
        int initialCount = vm.Ksiazki.Count;

        // Act
        await vm.UsunCommand.ExecuteAsync(null);

        // Assert
        Assert.Equal(initialCount - 1, vm.Ksiazki.Count);
        Assert.DoesNotContain(vm.Ksiazki, k => k.Id == toDelete.Id);
    }
}