using Biblioteka.Services;
using Biblioteka.ViewModels;
using System.Windows;

namespace Biblioteka;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        IKsiazkaRepository ksiazkaRepository = new InMemoryKsiazkaRepository();
        IKategoriaRepository kategoriaRepository = new InMemoryKategoriaRepository();

        var mainViewModel = new MainViewModel(ksiazkaRepository, kategoriaRepository);

        var mainWindow = new MainWindow
        {
            DataContext = mainViewModel
        };

        mainWindow.Show();
    }
}

