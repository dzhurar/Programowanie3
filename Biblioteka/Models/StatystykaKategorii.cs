namespace Biblioteka.Models;

public class StatystykaKategorii
{
    public int KategoriaId { get; set; }
    public string KategoriaNazwa { get; set; } = string.Empty;
    public int LiczbaKsiazek { get; set; }
    public int LiczbaPrzeczytanych { get; set; }
}