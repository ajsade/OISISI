using Core.Models;

namespace WpfClient.DTO
{
    // DTO za tabelu u tabu "Knjige" dijaloga Izmjena autora (spec 8.21):
    // ISBN, naziv, godina izdanja i zanr knjige koju je autor napisao.
    public class KnjigaAutoraDTO
    {
        public int Id { get; set; }
        public string ISBN { get; set; } = "";
        public string Naziv { get; set; } = "";
        public int GodinaIzdanja { get; set; }
        public string Zanr { get; set; } = "";

        public KnjigaAutoraDTO(Knjiga knjiga)
        {
            Id = knjiga.Id;
            ISBN = knjiga.ISBN;
            Naziv = knjiga.Naziv;
            GodinaIzdanja = knjiga.GodinaIzdanja;
            Zanr = knjiga.Zanr;
        }
    }
}