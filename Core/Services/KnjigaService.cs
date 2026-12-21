using Core.Interfaces;
using Core.Models;

namespace Core.Services
{
    public class KnjigaService
    {
        private readonly IKnjigaDao _dao;
        // servis zna i za DAO izdavaca i autora, da bi iz unesenih Id-jeva
        // pronasao prave objekte i povezao ih sa knjigom
        private readonly IIzdavacDao _izdavacDao;
        private readonly IAutorDao _autorDao;

        private readonly IKupovinaDao _kupovinaDao;

        public KnjigaService(IKnjigaDao dao, IIzdavacDao izdavacDao,
                     IAutorDao autorDao, IKupovinaDao kupovinaDao)
        {
            _dao = dao;
            _izdavacDao = izdavacDao;
            _autorDao = autorDao;
            _kupovinaDao = kupovinaDao;
        }

        public List<Knjiga> GetAll()
        {
            return _dao.GetAll();
        }

        public Knjiga? GetById(int id)
        {
            return _dao.GetById(id);
        }

        public Knjiga? GetByIsbn(string isbn)
        {
            return _dao.GetByIsbn(isbn);
        }

        public string? Add(Knjiga knjiga, int? izdavacId, List<int> autorIds)
        {
            string? greska = Validiraj(knjiga);
            if (greska != null)
                return greska;

            if (_dao.GetByIsbn(knjiga.ISBN) != null)
                return "Knjiga sa tim ISBN brojem vec postoji.";

            greska = PronadjiVeze(knjiga, izdavacId, autorIds);
            if (greska != null)
                return greska;

            _dao.Add(knjiga);

            // obrnute veze u memoriji: izdavac i autori moraju znati za novu knjigu
            Povezi(knjiga);
            return null;
        }

        public string? Update(Knjiga knjiga, int? izdavacId, List<int> autorIds)
        {
            Knjiga? postojeca = _dao.GetById(knjiga.Id);
            if (postojeca == null)
                return "Knjiga nije pronadjena.";

            string? greska = Validiraj(knjiga);
            if (greska != null)
                return greska;

            bool zauzet = _dao.GetAll().Any(k => k.ISBN == knjiga.ISBN && k.Id != knjiga.Id);
            if (zauzet)
                return "Druga knjiga vec ima taj ISBN broj.";

            greska = PronadjiVeze(knjiga, izdavacId, autorIds);
            if (greska != null)
                return greska;

            Razvezi(postojeca);   // izbacimo knjigu iz starog izdavaca i starih autora
            _dao.Update(knjiga);  // dao prepise polja (i nove veze) u postojecu knjigu i snimi
            Povezi(postojeca);    // ubacimo knjigu u novog izdavaca i nove autore
            return null;
        }

        public bool Delete(int id)
        {
            Knjiga? knjiga = _dao.GetById(id);

            if (knjiga == null)
                return false;

            // Provera referencijalnih zavisnosti knjige.
            if (_kupovinaDao.GetAll().Any(k =>
                (k.Knjiga?.Id ?? k.UcitanaKnjigaId) == id))
                return false;

            if (knjiga.ListaZelja.Count > 0)
                return false;

            // Uklanjanje veza sa autorima i izdavacem.
            Razvezi(knjiga);

            return _dao.Delete(id);
        }

        // Iz Id-jeva pronadje prave objekte i upise ih u knjigu
        private string? PronadjiVeze(Knjiga knjiga, int? izdavacId, List<int> autorIds)
        {
            knjiga.Izdavac = null;
            if (izdavacId.HasValue)
            {
                Izdavac? izdavac = _izdavacDao.GetById(izdavacId.Value);
                if (izdavac == null)
                    return $"Izdavac sa Id {izdavacId.Value} ne postoji.";
                knjiga.Izdavac = izdavac;
            }

            knjiga.Autori = new List<Autor>();
            foreach (int autorId in autorIds.Distinct())
            {
                Autor? autor = _autorDao.GetById(autorId);
                if (autor == null)
                    return $"Autor sa Id {autorId} ne postoji.";
                knjiga.Autori.Add(autor);
            }

            return null;
        }

        // knjiga -> upise se u izdavaca i autore
        private static void Povezi(Knjiga knjiga)
        {
            knjiga.Izdavac?.Knjige.Add(knjiga);
            foreach (Autor autor in knjiga.Autori)
            {
                autor.Knjige.Add(knjiga);
            }
        }

        // knjiga -> izbaci se iz izdavaca i autora
        private static void Razvezi(Knjiga knjiga)
        {
            knjiga.Izdavac?.Knjige.Remove(knjiga);
            foreach (Autor autor in knjiga.Autori)
            {
                autor.Knjige.Remove(knjiga);
            }
        }

        private string? Validiraj(Knjiga knjiga)
        {
            if (string.IsNullOrWhiteSpace(knjiga.ISBN))
                return "ISBN je obavezan.";

            if (string.IsNullOrWhiteSpace(knjiga.Naziv))
                return "Naziv knjige je obavezan.";

            if (string.IsNullOrWhiteSpace(knjiga.Zanr))
                return "Zanr je obavezan.";

            if (knjiga.GodinaIzdanja <= 0)
                return "Godina izdanja mora biti pozitivna.";

            if (knjiga.Cena < 0)
                return "Cena ne moze biti negativna.";

            if (knjiga.BrojStrana <= 0)
                return "Broj strana mora biti veci od nule.";

            return null;
        }
    }
}