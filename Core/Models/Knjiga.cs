using System.Globalization;
using Core.Storage.Serialization;
using Core.Utils;

namespace Core.Models
{
    public class Knjiga : ISerializable
    {
        public int Id { get; set; }                        // kljuc
        public string ISBN { get; set; } = string.Empty;   // obican atribut, vise nije kljuc
        public string Naziv { get; set; } = string.Empty;
        public string Zanr { get; set; } = string.Empty;
        public int GodinaIzdanja { get; set; }
        public decimal Cena { get; set; }
        public int BrojStrana { get; set; }

        // VEZE (pravi objekti):
        public List<Autor> Autori { get; set; } = new();
        public Izdavac? Izdavac { get; set; }
        public List<Posetilac> Kupili { get; set; } = new();       // posetioci koji su kupili knjigu
        public List<Posetilac> ListaZelja { get; set; } = new();   // posetioci koji je imaju na listi zelja
        // Kupili i ListaZelja se NE cuvaju u fajlu knjige: njih Povezivac sastavi iz
        // fajla kupovina i iz liste zelja posetilaca.

        // PRIVREMENO: ID-jevi procitani iz fajla, koristi ih samo Povezivac
        public List<int> UcitaniAutoriIds { get; set; } = new();
        public int? UcitanIzdavacId { get; set; }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                ISBN,
                Naziv,
                Zanr,
                GodinaIzdanja.ToString(),
                Cena.ToString(CultureInfo.InvariantCulture),
                BrojStrana.ToString(),
                Ids.Spoji(Autori.Select(a => a.Id)),
                Izdavac != null ? Izdavac.Id.ToString() : (UcitanIzdavacId.HasValue ? UcitanIzdavacId.Value.ToString() : "")
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            ISBN = values[1];
            Naziv = values[2];
            Zanr = values[3];
            GodinaIzdanja = int.Parse(values[4]);
            Cena = decimal.Parse(values[5], CultureInfo.InvariantCulture);
            BrojStrana = int.Parse(values[6]);
            UcitaniAutoriIds = Ids.Razdvoji(values[7]);
            UcitanIzdavacId = values[8].Length == 0 ? null : int.Parse(values[8]);
        }

        // Koristi DAO pri izmjeni: prepise obicna polja i veze koje knjiga sama cuva
        // (autori, izdavac); Kupili i ListaZelja ostaju netaknuti
        public void PrepisiOsnovnePodatke(Knjiga drugi)
        {
            ISBN = drugi.ISBN;
            Naziv = drugi.Naziv;
            Zanr = drugi.Zanr;
            GodinaIzdanja = drugi.GodinaIzdanja;
            Cena = drugi.Cena;
            BrojStrana = drugi.BrojStrana;
            Autori = drugi.Autori;
            Izdavac = drugi.Izdavac;
        }

        public override string ToString()
        {
            return $"{ISBN} - {Naziv} ({GodinaIzdanja})";
        }
    }
}