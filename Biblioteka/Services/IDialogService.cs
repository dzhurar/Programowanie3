using Biblioteka.ViewModels;

namespace Biblioteka.Services
{
    public interface IDialogService
    {
        bool Potwierdz(string wiadomosc);
        void Informacja(string wiadomosc);
        void OtworzOknoKategorii(KategorieViewModel viewModel);
        void OtworzOknoStatystyk(StatystykiViewModel viewModel);
    }
}