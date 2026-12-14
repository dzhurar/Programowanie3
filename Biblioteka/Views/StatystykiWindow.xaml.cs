using System.Windows;
using Biblioteka.ViewModels;

namespace Biblioteka.Views;

public partial class StatystykiWindow : Window
{
    public StatystykiWindow()
    {
        InitializeComponent();
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is StatystykiViewModel vm)
        {
            await vm.WczytajAsync();
        }
    }
}