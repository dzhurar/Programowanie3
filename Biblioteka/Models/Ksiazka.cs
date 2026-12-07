using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Biblioteka.Models
{
    public partial class Ksiazka : ObservableValidator
    {
        [ObservableProperty]
        private int id;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Tytuł jest wymagany.")]
        private string tytul = string.Empty;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Autor jest wymagany.")]
        private string autor = string.Empty;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Range(1450, int.MaxValue, ErrorMessage = "Rok wydania musi być nie mniejszy niż 1450.")]
        [CustomValidation(typeof(Ksiazka), nameof(WalidujRokWydania))]
        private int? rokWydania;

        [ObservableProperty]
        private int kategoriaId;

        [ObservableProperty]
        private bool przeczytana;

        [ObservableProperty]
        private string kategoriaNazwa = string.Empty;

        public static ValidationResult? WalidujRokWydania(int? rok, ValidationContext context)
        {
            if (rok is null)
            {
                return ValidationResult.Success;
            }

            int biezacyRok = DateTime.Today.Year;
            if (rok > biezacyRok)
            {
                return new ValidationResult($"Rok wydania nie może przekraczać {biezacyRok}.");
            }

            return ValidationResult.Success;
        }
        public void Waliduj()
        {
            ValidateAllProperties();
        }
    }
}