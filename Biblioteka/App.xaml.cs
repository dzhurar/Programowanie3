using Biblioteka.Services;
using Biblioteka.ViewModels;
using System.Configuration;
using System.Windows;

namespace Biblioteka;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        string connectionString = ConfigurationManager.ConnectionStrings["BibliotekaDb"]?.ConnectionString
                    ?? throw new InvalidOperationException("Brak connection stringa 'BibliotekaDb' w App.config.");

        IKsiazkaRepository ksiazkaRepository = new SqlKsiazkaRepository(connectionString);
        IKategoriaRepository kategoriaRepository = new SqlKategoriaRepository(connectionString);
        IDialogService dialogService = new DialogService();

        var mainViewModel = new MainViewModel(ksiazkaRepository, kategoriaRepository, dialogService);

        var mainWindow = new MainWindow
        {
            DataContext = mainViewModel
        };

        mainWindow.Show();
    }
}

