using System.Globalization;
using Core.Models;
using Core.Services;
using ConsoleClient.Utils;

namespace ConsoleClient.Controllers
{
    public class KnjigaController
    {
        private readonly KnjigaService _service;

        public KnjigaController(KnjigaService service)
        {
            _service = service;
        }

        public void PrikaziSve()
        {
            List<Knjiga> knjige = _service.GetAll();

            if (knjige.Count == 0)
            {
                Console.WriteLine("Nema knjiga.");
                return;
            }

            foreach (Knjiga k in knjige)
            {
                Console.WriteLine($"Id: {k.Id}");
                Console.WriteLine($"  ISBN: {k.ISBN}");
                Console.WriteLine($"  Naziv: {k.Naziv}");
                Console.WriteLine($"  Zanr: {k.Zanr}");
                Console.WriteLine($"  Godina izdanja: {k.GodinaIzdanja}");
                Console.WriteLine($"  Cena: {k.Cena:F2}");
                Console.WriteLine($"  Broj strana: {k.BrojStrana}");
                Console.WriteLine($"  Izdavac: {(k.Izdavac != null ? k.Izdavac.Naziv : "nema")}");
                Console.WriteLine($"  Autori: {(k.Autori.Count == 0 ? "nema" : string.Join(", ", k.Autori.Select(a => a.Ime + " " + a.Prezime)))}");
                Console.WriteLine();
            }
        }

        private static decimal ProcitajCenu()
        {
            while (true)
            {
                Console.Write("Cena: ");
                string unos = (Console.ReadLine() ?? "")
                    .Trim().Replace(',', '.');

                if (decimal.TryParse(unos,
                    NumberStyles.AllowLeadingSign |
                    NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out decimal cena))
                {
                    return cena;
                }

                Console.WriteLine("Neispravna cena.");
            }
        }

        // Id izdavaca; Enter znaci "nema izdavaca"
        private static int? ProcitajIdIzdavaca()
        {
            while (true)
            {
                Console.Write("Id izdavaca (Enter ako nema): ");
                string unos = Console.ReadLine()?.Trim() ?? "";

                if (unos.Length == 0)
                    return null;

                if (int.TryParse(unos, out int id))
                    return id;

                Console.WriteLine("Neispravan Id.");
            }
        }

        // Id-jevi autora odvojeni zarezom, npr. 1,3; Enter znaci "nema autora"
        private static List<int> ProcitajIdeveAutora()
        {
            while (true)
            {
                Console.Write("Id-jevi autora odvojeni zarezom (Enter ako nema): ");
                string unos = Console.ReadLine()?.Trim() ?? "";

                if (unos.Length == 0)
                    return new List<int>();

                List<int> ids = new List<int>();
                bool ispravno = true;
                foreach (string dio in unos.Split(','))
                {
                    if (int.TryParse(dio.Trim(), out int id))
                        ids.Add(id);
                    else
                        ispravno = false;
                }

                if (ispravno)
                    return ids;

                Console.WriteLine("Neispravan unos, ocekujem brojeve odvojene zarezom.");
            }
        }

        private Knjiga UnesiPodatke(int id = 0)
        {
            Knjiga knjiga = new Knjiga();
            knjiga.Id = id;

            knjiga.ISBN = Unos.ProcitajTekst("ISBN: ");
            knjiga.Naziv = Unos.ProcitajTekst("Naziv: ");
            knjiga.Zanr = Unos.ProcitajTekst("Zanr: ");
            knjiga.GodinaIzdanja =
                Unos.ProcitajCijeliBroj("Godina izdanja: ");
            knjiga.Cena = ProcitajCenu();
            knjiga.BrojStrana =
                Unos.ProcitajCijeliBroj("Broj strana: ");

            return knjiga;
        }

        public void Dodaj()
        {
            Console.WriteLine("--- Nova knjiga ---");

            Knjiga knjiga = UnesiPodatke();
            int? izdavacId = ProcitajIdIzdavaca();
            List<int> autorIds = ProcitajIdeveAutora();
            string? greska = _service.Add(knjiga, izdavacId, autorIds);

            Console.WriteLine(greska == null
                ? "Knjiga je dodata."
                : "Greska: " + greska);
        }

        public void Izmijeni()
        {
            Console.WriteLine("--- Izmena knjige ---");

            int id = Unos.ProcitajCijeliBroj("Id knjige: ");
            Knjiga? knjiga = _service.GetById(id);

            if (knjiga == null)
            {
                Console.WriteLine("Knjiga nije pronadjena.");
                return;
            }

            Console.WriteLine($"Menjate: {knjiga.Naziv}");

            Knjiga izmenjena = UnesiPodatke(knjiga.Id);
            int? izdavacId = ProcitajIdIzdavaca();
            List<int> autorIds = ProcitajIdeveAutora();
            string? greska = _service.Update(izmenjena, izdavacId, autorIds);

            Console.WriteLine(greska == null
                ? "Knjiga je izmenjena."
                : "Greska: " + greska);
        }

        public void Obrisi()
        {
            Console.WriteLine("--- Brisanje knjige ---");

            int id = Unos.ProcitajCijeliBroj("Id knjige: ");
            Knjiga? knjiga = _service.GetById(id);

            if (knjiga == null)
            {
                Console.WriteLine("Knjiga nije pronadjena.");
                return;
            }

            bool potvrda = Unos.ProcitajDaNe(
                $"Da li zelite da obrisete knjigu {knjiga.Naziv}?");

            if (!potvrda)
            {
                Console.WriteLine("Brisanje otkazano.");
                return;
            }

            Console.WriteLine(_service.Delete(id)
                ? "Knjiga je obrisana."
                : "Brisanje nije uspelo.");
        }

        public void Meni()
        {
            while (true)
            {
                Console.WriteLine("\n--- KNJIGE ---");
                Console.WriteLine("1. Prikazi sve");
                Console.WriteLine("2. Dodaj");
                Console.WriteLine("3. Izmeni");
                Console.WriteLine("4. Obrisi");
                Console.WriteLine("0. Nazad");
                Console.Write("Izbor: ");

                switch (Console.ReadLine())
                {
                    case "1": PrikaziSve(); break;
                    case "2": Dodaj(); break;
                    case "3": Izmijeni(); break;
                    case "4": Obrisi(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Nepoznata opcija.");
                        break;
                }
            }
        }
    }
}