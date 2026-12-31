using Core.Models;

namespace WpfClient.DTO
{
    // DTO za knjige na listi zelja: tabela u tabu "Zelje" i spisak u dijalogu "Dodavanje knjige".
    public class ZeljaDTO
    {
        public int Id { get; set; }
        public string ISBN { get; set; } = "";
        public string Naziv { get; set; } = "";
        public string Autor { get; set; } = "";
        public string Izdavac { get; set; } = "";
        public decimal Cena { get; set; }

        // tekst u spisku knjiga u dijalogu (slika 11): "ISBN Naziv"
        public string Opis
        {
            get { return ISBN + "  " + Naziv; }
        }

        public ZeljaDTO(Knjiga knjiga)
        {
            Id = knjiga.Id;
            ISBN = knjiga.ISBN;
            Naziv = knjiga.Naziv;
            Autor = string.Join(", ", knjiga.Autori.Select(a => a.Ime + " " + a.Prezime));
            Izdavac = knjiga.Izdavac?.Naziv ?? "";
            Cena = knjiga.Cena;
        }
    }
}