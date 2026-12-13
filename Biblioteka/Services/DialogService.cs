using System.Windows;

namespace Biblioteka.Services
{
    public class DialogService : IDialogService
    {
        public bool Potwierdz(string wiadomosc)
        {
            var wynik = MessageBox.Show(
                wiadomosc,
                "Potwierdzenie",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            return wynik == MessageBoxResult.Yes;
        }

        public void Informacja(string wiadomosc)
        {
            MessageBox.Show(
                wiadomosc,
                "Informacja",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}