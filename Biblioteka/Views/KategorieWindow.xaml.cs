using System.Windows;
using Biblioteka.ViewModels;

namespace Biblioteka.Views;

public partial class KategorieWindow : Window
{
    public KategorieWindow()
    {
        InitializeComponent();
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is KategorieViewModel vm)
        {
            await vm.WczytajAsync();
        }
    }
}