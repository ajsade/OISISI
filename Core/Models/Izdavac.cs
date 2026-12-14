using Core.Storage.Serialization;

namespace Core.Models
{
    public class Izdavac : ISerializable
    {
        public int Id { get; set; }                       // kljuc

        public string Sifra { get; set; } = string.Empty; // obican atribut, vise nije kljuc

        public string Naziv { get; set; } = string.Empty;

        // VEZE (pravi objekti):
        public Autor? Sef { get; set; }                   // moze biti prazan
        public List<Knjiga> Knjige { get; set; } = new List<Knjiga>();
        // Knjige se NE cuvaju u fajlu izdavaca, jer knjiga vec pamti svog izdavaca
        // (Knjiga.Izdavac). Povezivac ih sam ponovo sastavi pri ucitavanju.

        // Spisak autora se NE cuva nigdje: to su svi autori cije su knjige kod ovog izdavaca
        // (spec 8.31), pa se uvijek izracuna iz knjiga i ne moze postati neusklasen.
        public List<Autor> Autori
        {
            get { return Knjige.SelectMany(k => k.Autori).Distinct().ToList(); }
        }

        // PRIVREMENO: ID-jevi procitani iz fajla, koristi ih samo Povezivac
        public int? UcitanSefId { get; set; }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                Sifra,
                Naziv,
                Sef != null ? Sef.Id.ToString() : (UcitanSefId.HasValue ? UcitanSefId.Value.ToString() : "")
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            Sifra = values[1];
            Naziv = values[2];
            UcitanSefId = values[3].Length == 0 ? null : int.Parse(values[3]);
        }

        // Koristi DAO pri izmjeni: prepise obicna polja, a veze ostanu netaknute
        public void PrepisiOsnovnePodatke(Izdavac drugi)
        {
            Sifra = drugi.Sifra;
            Naziv = drugi.Naziv;
        }
    }
}