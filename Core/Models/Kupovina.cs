using System.Globalization;
using Core.Storage.Serialization;

namespace Core.Models
{
    public class Kupovina : ISerializable
    {
        public int Id { get; set; }

        // VEZE (pravi objekti):
        public Posetilac? Posetilac { get; set; }
        public Knjiga? Knjiga { get; set; }

        public DateTime DatumKupovine { get; set; }

        public int Ocena { get; set; }

        public string Komentar { get; set; } = string.Empty;

        // PRIVREMENO: ID-jevi procitani iz fajla, koristi ih samo Povezivac
        public int UcitanPosetilacId { get; set; }
        public int UcitanaKnjigaId { get; set; }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                (Posetilac != null ? Posetilac.Id : UcitanPosetilacId).ToString(),
                (Knjiga != null ? Knjiga.Id : UcitanaKnjigaId).ToString(),
                DatumKupovine.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                Ocena.ToString(),
                Komentar
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            UcitanPosetilacId = int.Parse(values[1]);
            UcitanaKnjigaId = int.Parse(values[2]);
            DatumKupovine = DateTime.ParseExact(values[3], "yyyy-MM-dd", CultureInfo.InvariantCulture);
            Ocena = int.Parse(values[4]);
            Komentar = values[5];
        }
    }
}