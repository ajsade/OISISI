using Core.Interfaces; //zbog iposetilacdao
using Core.Models;
using Core.Observer;

namespace Core.Services
{
    public class PosetilacService
    {
        private readonly IPosetilacDao _dao;
        private readonly IKnjigaDao _knjigaDao; // treba nam da skinemo posetioca sa lista zelja knjiga
        private readonly IKupovinaDao _kupovinaDao; // treba nam za ponistavanje kupovine

        public PosetilacService(IPosetilacDao dao, IKnjigaDao knjigaDao, IKupovinaDao kupovinaDao)
        {
            _dao = dao;
            _knjigaDao = knjigaDao;
            _kupovinaDao = kupovinaDao;
        }

        public List<Posetilac> GetAll()
        //"pita" DAO za sve posjetioce 
        {
            return _dao.GetAll();
        }

        public Posetilac? GetById(int id)
        //za jednog
        {
            return _dao.GetById(id);
        }
        //postoje da konzola ne ragovara sa dao, nego sevrisom samo

        public void Subscribe(IObserver observer)
        //prozor se prijavljuje preko servisa, ne zna za DAO.
        //Kad se lista posetilaca promijeni, DAO pozove Update() na prijavljenom prozoru
        {
            _dao.Subject.Subscribe(observer);
        }
        public string? Add(Posetilac posetilac)  //vraca poruku o gresci, ako vrati null sve je u redu
        {
            string? greska = Validiraj(posetilac);
            if (greska != null)
            {
                return greska;
            }

            bool postoji = _dao.GetAll().Any(p => p.BrojClanskeKarte == posetilac.BrojClanskeKarte);
            //da li psotoji bar jedan da zavolji uslov za svakog posjetioca da li jenjegov broj broj karte jednak broju koji je stigap
            if (postoji)
            {
                return "Posetilac sa tim brojem članske karte već postoji.";
            }

            _dao.Add(posetilac); //ako su sve provjere prosle, tek tad pzoivao DAO
            return null; //Javi da je uspjelo sve

            //Dakle, servis odlucuje sta smije uci, a DAO samo cita i upisuje
        }

        public string? Update(Posetilac posetilac)
        {
            string? greska = Validiraj(posetilac);
            if (greska != null)
            {
                return greska;
            }

            bool zauzet = _dao.GetAll().Any(p => p.BrojClanskeKarte == posetilac.BrojClanskeKarte && p.Id != posetilac.Id);
            //postoji posjetilac koji ima isti broj karte, a nije taj koji upravo mijenjamo
            if (zauzet)
            {
                return "Drugi posetilac već ima taj broj članske karte.";
            }

            _dao.Update(posetilac);
            return null;
        }

        // Knjige koje posetilac moze dodati na listu zelja (spec 8.16):
        // ne smiju biti ni na njegovoj listi zelja, ni medju njegovim kupljenim knjigama.
        public List<Knjiga> DostupneZaListuZelja(int posetilacId)
        {
            Posetilac? posetilac = _dao.GetById(posetilacId);
            if (posetilac == null)
                return new List<Knjiga>();

            return _knjigaDao.GetAll()
                .Where(k => !posetilac.ListaZelja.Contains(k)
                         && !posetilac.Kupovine.Any(kup => kup.Knjiga == k))
                .ToList();
        }

        // Dodaje knjigu na listu zelja posetioca. Vraca tekst greske ili null ako je uspjelo.
        public string? DodajNaListuZelja(int posetilacId, int knjigaId)
        {
            Posetilac? posetilac = _dao.GetById(posetilacId);
            if (posetilac == null)
                return "Posetilac ne postoji.";

            Knjiga? knjiga = _knjigaDao.GetById(knjigaId);
            if (knjiga == null)
                return "Knjiga ne postoji.";

            if (posetilac.ListaZelja.Contains(knjiga))
                return "Knjiga je već na listi želja.";

            if (posetilac.Kupovine.Any(k => k.Knjiga == knjiga))
                return "Posetilac je već kupio ovu knjigu.";

            // veza u oba smjera: posetilac -> knjiga i knjiga -> posetilac
            posetilac.ListaZelja.Add(knjiga);
            knjiga.ListaZelja.Add(posetilac);

            // snimi posetioca (lista zelja je u posetioci.txt) i javi tabeli da se osvjezi
            _dao.Update(posetilac);
            return null;
        }

        // Ponistavanje kupovine (spec 8.14): kupovina se brise, a knjiga se vraca na listu zelja posetioca.
        // Vraca tekst greske ili null ako je sve uspjelo.
        public string? PonistiKupovinu(int posetilacId, int kupovinaId)
        {
            Posetilac? posetilac = _dao.GetById(posetilacId);
            if (posetilac == null)
                return "Posetilac ne postoji.";

            Kupovina? kupovina = posetilac.Kupovine.FirstOrDefault(k => k.Id == kupovinaId);
            if (kupovina == null || kupovina.Knjiga == null)
                return "Kupovina ne postoji.";

            Knjiga knjiga = kupovina.Knjiga;

            // 1) brisanje kupovine (KupovinaDao sam skida veze i snima kupovine.txt)
            if (!_kupovinaDao.Delete(kupovinaId))
                return "Kupovina nije mogla biti poništena.";

            // 2) knjiga ide na listu zelja posetioca (veza u oba smjera)
            if (!posetilac.ListaZelja.Contains(knjiga))
                posetilac.ListaZelja.Add(knjiga);
            if (!knjiga.ListaZelja.Contains(posetilac))
                knjiga.ListaZelja.Add(posetilac);

            // 3) nova prosecna ocjena posetioca (0 ako nema vise kupovina)
            posetilac.ProsecnaOcena = posetilac.Kupovine.Count == 0
                ? 0
                : posetilac.Kupovine.Average(k => k.Ocena);

            // 4) snimi posetioca (lista zelja i ocjena) i javi tabeli da se osvjezi
            _dao.Update(posetilac);
            return null;
        }

        // Pretraga posetilaca (spec 8.19). Upit je jedna, dvije ili tri rijeci razdvojene zarezima:
        //   1 rijec  -> prezime sadrzi rijec
        //   2 rijeci -> prezime sadrzi prvu, ime sadrzi drugu
        //   3 rijeci -> broj clanske karte sadrzi prvu, ime drugu, prezime trecu
        // Pretraga ne pravi razliku izmedju velikih i malih slova. Prazan upit vraca sve posetioce.
        public List<Posetilac> Pretrazi(string? upit)
        {
            return Pretrazi(_dao.GetAll(), upit);
        }

        // ista pravila pretrage, ali nad zadatom listom posetilaca (npr. nad rezultatom neke druge pretrage)
        public List<Posetilac> Pretrazi(List<Posetilac> svi, string? upit)
        {
            if (string.IsNullOrWhiteSpace(upit))
                return svi;

            // razdvoji po zarezu, skini razmake i izbaci prazne rijeci
            string[] reci = upit.Split(',')
                .Select(r => r.Trim())
                .Where(r => r.Length > 0)
                .ToArray();

            if (reci.Length == 0)
                return svi;

            // vise od tri rijeci nije validan upit
            if (reci.Length > 3)
                return new List<Posetilac>();

            StringComparison bezRazlike = StringComparison.OrdinalIgnoreCase;

            return svi.Where(p =>
            {
                if (reci.Length == 1)
                    return p.Prezime.Contains(reci[0], bezRazlike);

                if (reci.Length == 2)
                    return p.Prezime.Contains(reci[0], bezRazlike)
                        && p.Ime.Contains(reci[1], bezRazlike);

                return p.BrojClanskeKarte.Contains(reci[0], bezRazlike)
                    && p.Ime.Contains(reci[1], bezRazlike)
                    && p.Prezime.Contains(reci[2], bezRazlike);
            }).ToList();
        }

        // Jedna stranica posetilaca (spec 8.20): prvo pretraga, pa sortiranje, pa izbor stranice.
        // Tako pretraga, sortiranje i paginacija rade zajedno i ne kvare jedno drugo.
        // kolona je naziv svojstva posetioca po kojem se sortira (null = bez sortiranja).
        public (List<Posetilac> Stavke, int Strana, int UkupnoStrana) PrikaziStranicu(
            string? upit, string? kolona, bool rastuce, int strana, int velicinaStrane)
        {
            List<Posetilac> rezultat = Sortiraj(Pretrazi(upit), kolona, rastuce);

            int ukupnoStrana = Math.Max(1, (int)Math.Ceiling(rezultat.Count / (double)velicinaStrane));
            strana = Math.Clamp(strana, 1, ukupnoStrana);

            List<Posetilac> stavke = rezultat
                .Skip((strana - 1) * velicinaStrane)
                .Take(velicinaStrane)
                .ToList();

            return (stavke, strana, ukupnoStrana);
        }

        // Sortiranje (spec 8.20): tekst se poredi abecedno (bez razlike velikih i malih slova),
        // a brojevi (godina clanstva, prosjecna ocjena) brojcano.
        private static List<Posetilac> Sortiraj(List<Posetilac> lista, string? kolona, bool rastuce)
        {
            StringComparer tekst = StringComparer.CurrentCultureIgnoreCase;

            switch (kolona)
            {
                case "BrojClanskeKarte":
                    return Poredi(lista, p => p.BrojClanskeKarte, tekst, rastuce);
                case "Ime":
                    return Poredi(lista, p => p.Ime, tekst, rastuce);
                case "Prezime":
                    return Poredi(lista, p => p.Prezime, tekst, rastuce);
                case "Status":
                    return Poredi(lista, p => p.Status.ToString(), tekst, rastuce);
                case "TrenutnaGodinaClanstva":
                    return Poredi(lista, p => p.TrenutnaGodinaClanstva, Comparer<int>.Default, rastuce);
                case "ProsecnaOcena":
                    return Poredi(lista, p => p.ProsecnaOcena, Comparer<double>.Default, rastuce);
                default:
                    return lista;
            }
        }

        private static List<Posetilac> Poredi<T>(
            List<Posetilac> lista, Func<Posetilac, T> kljuc, IComparer<T> poredjenje, bool rastuce)
        {
            return (rastuce
                ? lista.OrderBy(kljuc, poredjenje)
                : lista.OrderByDescending(kljuc, poredjenje)).ToList();
        }

        // Posetioci koji na listi zelja imaju bar jednu knjigu izabranog autora (spec 8.27).
        // Svaki posetilac se pojavljuje samo jednom, bez obzira na broj knjiga tog autora.
        // upit je tekstualna pretraga medju tim posetiocima (isto pravilo kao i inace).
        public List<Posetilac> PosetiociSaKnjigamaAutora(int autorId, string? upit)
        {
            List<Posetilac> posetioci = _dao.GetAll()
                .Where(p => p.ListaZelja.Any(k => k.Autori.Any(a => a.Id == autorId)))
                .ToList();

            return Pretrazi(posetioci, upit);
        }

        public bool Delete(int id)
        {
            Posetilac? posetilac = _dao.GetById(id);
            if (posetilac == null)
                return false;

            // Referencijalni integritet: posetilac sa kupovinama se ne brise
            if (posetilac.Kupovine.Count > 0)
                return false;

            // Skini posetioca sa lista zelja svih knjiga, da ne ostane "visece" veze
            foreach (Knjiga knjiga in _knjigaDao.GetAll())
                knjiga.ListaZelja.Remove(posetilac);

            return _dao.Delete(id);
        }


        private string? Validiraj(Posetilac posetilac)
        {
            if (string.IsNullOrWhiteSpace(posetilac.BrojClanskeKarte))
            {
                return "Broj članske karte je obavezan.";
            }

            int at = posetilac.Email.IndexOf('@');
            int tacka = at < 0 ? -1 : posetilac.Email.IndexOf('.', at);

            if (at <= 0 || tacka < at + 2 || tacka == posetilac.Email.Length - 1)
            {
                return "E-mail adresa nije ispravna.";
            }

            if (posetilac.TrenutnaGodinaClanstva <= 0)
            {
                return "Godina članstva mora biti veća od nule.";
            }

            if (posetilac.DatumRodjenja > DateTime.Today)
            {
                return "Datum rođenja ne može biti u budućnosti.";
            }

            return null;
        }

    }
}