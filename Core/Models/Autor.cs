using Core.Storage.Serialization;
using System.Globalization;

namespace Core.Models
{
    public class Autor : ISerializable
    {
        public int Id { get; set; }
        public string Ime { get; set; } = "";
        public string Prezime { get; set; } = "";
        public DateTime DatumRodjenja { get; set; }
        public Adresa Adresa { get; set; } = new Adresa();
        public string Telefon { get; set; } = "";
        public string Email { get; set; } = "";
        public string BrojLicneKarte { get; set; } = "";
        public int GodineIskustva { get; set; }

        public List<Knjiga> Knjige { get; set; } = new();
        // Knjige se NE cuvaju u fajlu autora, jer knjiga vec pamti svoje autore
        // (Knjiga.Autori). Povezivac ih sam ponovo sastavi pri ucitavanju.

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                Ime,
                Prezime,
                DatumRodjenja.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                Adresa.Ulica,
                Adresa.Broj,
                Adresa.Grad,
                Adresa.Drzava,
                Telefon,
                Email,
                BrojLicneKarte,
                GodineIskustva.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            Ime = values[1];
            Prezime = values[2];
            DatumRodjenja = DateTime.ParseExact(
                values[3], "yyyy-MM-dd", CultureInfo.InvariantCulture);

            Adresa = new Adresa
            {
                Ulica = values[4],
                Broj = values[5],
                Grad = values[6],
                Drzava = values[7]
            };

            Telefon = values[8];
            Email = values[9];
            BrojLicneKarte = values[10];
            GodineIskustva = int.Parse(values[11]);
        }

        // Koristi DAO pri izmjeni: prepise obicna polja, a veze ostanu netaknute
        public void PrepisiOsnovnePodatke(Autor drugi)
        {
            Ime = drugi.Ime;
            Prezime = drugi.Prezime;
            DatumRodjenja = drugi.DatumRodjenja;
            Adresa = drugi.Adresa;
            Telefon = drugi.Telefon;
            Email = drugi.Email;
            BrojLicneKarte = drugi.BrojLicneKarte;
            GodineIskustva = drugi.GodineIskustva;
        }
    }
}