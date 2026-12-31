using Core.Models;

namespace WpfClient.DTO
{
    // DTO za tabelu izdavaca: sifra, naziv i ime sefa (ili "-" ako sef nije postavljen).
    public class IzdavacDTO
    {
        public int Id { get; set; }
        public string Sifra { get; set; } = "";
        public string Naziv { get; set; } = "";
        public string Sef { get; set; } = "";

        public IzdavacDTO(Izdavac izdavac)
        {
            Id = izdavac.Id;
            Sifra = izdavac.Sifra;
            Naziv = izdavac.Naziv;
            Sef = izdavac.Sef != null ? izdavac.Sef.Ime + " " + izdavac.Sef.Prezime : "-";
        }
    }
}