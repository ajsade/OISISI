using System.Globalization;
using Core.Storage.Serialization;
using Core.Utils;
namespace Core.Models
{
    public class Posetilac : ISerializable
    {
        public int Id { get; set; } // kljuc, jedinstveno prepoznaje posjetioca
        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;

        public DateTime DatumRodjenja { get; set; }

        public Adresa Adresa { get; set; } = new Adresa();

        public string KontaktTelefon { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string BrojClanskeKarte { get; set; } = string.Empty;

        public int TrenutnaGodinaClanstva { get; set; }

        public StatusPosetioca Status { get; set; }

        public double ProsecnaOcena { get; set; }

        // VEZE (pravi objekti):
        public List<Knjiga> ListaZelja { get; set; } = new List<Knjiga>();

        public List<Kupovina> Kupovine { get; set; } = new List<Kupovina>();
        // Kupovine se NE cuvaju u fajlu posetioca, jer kupovina vec pamti posetioca
        // (Kupovina.Posetilac). Povezivac ih sam ponovo sastavi pri ucitavanju.

        // PRIVREMENO: ID-jevi knjiga sa liste zelja procitani iz fajla, koristi ih samo Povezivac
        public List<int> UcitanaListaZeljaIds { get; set; } = new List<int>();

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                BrojClanskeKarte,
                Ime,
                Prezime,
                DatumRodjenja.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                Adresa.Ulica,
                Adresa.Broj,
                Adresa.Grad,
                Adresa.Drzava,
                KontaktTelefon,
                Email,
                TrenutnaGodinaClanstva.ToString(),
                Status.ToString(),
                ProsecnaOcena.ToString(CultureInfo.InvariantCulture),
                Ids.Spoji(ListaZelja.Select(k => k.Id))
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            BrojClanskeKarte = values[1];
            Ime = values[2];
            Prezime = values[3];
            DatumRodjenja = DateTime.ParseExact(values[4], "yyyy-MM-dd", CultureInfo.InvariantCulture);

            Adresa = new Adresa
            {
                Ulica = values[5],
                Broj = values[6],
                Grad = values[7],
                Drzava = values[8]
            };

            KontaktTelefon = values[9];
            Email = values[10];
            TrenutnaGodinaClanstva = int.Parse(values[11]);
            Status = Enum.Parse<StatusPosetioca>(values[12]);
            ProsecnaOcena = double.Parse(values[13], CultureInfo.InvariantCulture);
            UcitanaListaZeljaIds = Ids.Razdvoji(values[14]);
        }

        // Koristi DAO pri izmjeni: prepise obicna polja, a veze (kupovine, lista zelja) ostanu netaknute
        public void PrepisiOsnovnePodatke(Posetilac drugi)
        {
            BrojClanskeKarte = drugi.BrojClanskeKarte;
            Ime = drugi.Ime;
            Prezime = drugi.Prezime;
            DatumRodjenja = drugi.DatumRodjenja;
            Adresa = drugi.Adresa;
            KontaktTelefon = drugi.KontaktTelefon;
            Email = drugi.Email;
            TrenutnaGodinaClanstva = drugi.TrenutnaGodinaClanstva;
            Status = drugi.Status;
        }
    }
}