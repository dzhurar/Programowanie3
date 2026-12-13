namespace Biblioteka.Services
{
    public interface IDialogService
    {
        bool Potwierdz(string wiadomosc);
        void Informacja(string wiadomosc);
    }
}