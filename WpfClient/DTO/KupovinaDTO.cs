using Core.Models;

namespace WpfClient.DTO
{
    // DTO za tabelu "Kupljene" u dijalogu za izmjenu posetioca.
    // Iz prave Kupovine uzima samo ono sto se vidi u tabeli (ISBN, naziv, datum, ocjena, cijena).
    public class KupovinaDTO
    {
        public int Id { get; set; }
        public string ISBN { get; set; } = "";
        public string Naziv { get; set; } = "";
        public DateTime Datum { get; set; }
        public int Ocena { get; set; }
        public decimal Cena { get; set; }

        public KupovinaDTO(Kupovina kupovina)
        {
            Id = kupovina.Id;
            ISBN = kupovina.Knjiga?.ISBN ?? "";
            Naziv = kupovina.Knjiga?.Naziv ?? "";
            Datum = kupovina.DatumKupovine;
            Ocena = kupovina.Ocena;
            Cena = kupovina.Knjiga?.Cena ?? 0;
        }
    }
}