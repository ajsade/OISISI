using Core.Interfaces;
using Core.Models;

namespace Core.Services
{
    public class AutorService
    {
        private readonly IAutorDao _dao;
        private readonly IIzdavacDao _izdavacDao;
        private readonly IKnjigaDao _knjigaDao;

        public AutorService(IAutorDao dao, IIzdavacDao izdavacDao, IKnjigaDao knjigaDao)
        {
            _dao = dao;
            _izdavacDao = izdavacDao;
            _knjigaDao = knjigaDao;
        }
        public List<Autor> GetAll()
        {
            return _dao.GetAll();
        }

        public Autor? GetById(int id)
        {
            return _dao.GetById(id);
        }

        public string? Add(Autor autor)
        {
            string? greska = Validiraj(autor);
            if (greska != null)
                return greska;

            bool postoji = _dao.GetAll().Any(a =>
                a.BrojLicneKarte == autor.BrojLicneKarte);

            if (postoji)
                return "Autor sa tim brojem licne karte vec postoji.";

            _dao.Add(autor);
            return null;
        }

        public string? Update(Autor autor)
        {
            if (_dao.GetById(autor.Id) == null)
                return "Autor nije pronadjen.";

            string? greska = Validiraj(autor);
            if (greska != null)
                return greska;

            bool zauzet = _dao.GetAll().Any(a =>
                a.BrojLicneKarte == autor.BrojLicneKarte
                && a.Id != autor.Id);

            if (zauzet)
                return "Drugi autor vec ima taj broj licne karte.";

            _dao.Update(autor);
            return null;
        }

        // Knjige koje se mogu dodati autoru (spec 8.22): sve koje jos nisu medju njegovim knjigama
        public List<Knjiga> DostupneZaAutora(int autorId)
        {
            Autor? autor = _dao.GetById(autorId);
            if (autor == null)
                return new List<Knjiga>();

            return _knjigaDao.GetAll()
                .Where(k => !autor.Knjige.Contains(k))
                .ToList();
        }

        // Dodavanje knjige autoru (spec 8.22).
        // Veza se cuva u knjizi (knjiga pamti svoje autore), pa se snima knjiga;
        // a u memoriji se azuriraju obje strane veze.
        public string? DodajKnjigu(int autorId, int knjigaId)
        {
            Autor? autor = _dao.GetById(autorId);
            if (autor == null)
                return "Autor nije pronadjen.";

            Knjiga? knjiga = _knjigaDao.GetById(knjigaId);
            if (knjiga == null)
                return "Knjiga nije pronadjena.";

            if (autor.Knjige.Contains(knjiga))
                return "Autor vec ima tu knjigu.";

            autor.Knjige.Add(knjiga);
            knjiga.Autori.Add(autor);
            _knjigaDao.Update(knjiga);   // snimi knjigu i javi pregledima da se osvjeze
            return null;
        }

        // Uklanjanje knjige iz liste knjiga autora (spec 8.23)
        public string? UkloniKnjigu(int autorId, int knjigaId)
        {
            Autor? autor = _dao.GetById(autorId);
            if (autor == null)
                return "Autor nije pronadjen.";

            Knjiga? knjiga = _knjigaDao.GetById(knjigaId);
            if (knjiga == null || !autor.Knjige.Contains(knjiga))
                return "Autor nema tu knjigu.";

            autor.Knjige.Remove(knjiga);
            knjiga.Autori.Remove(autor);
            _knjigaDao.Update(knjiga);
            return null;
        }
        public bool Delete(int id)
        {
            Autor? autor = _dao.GetById(id);

            if (autor == null)
                return false;

            // Provera referencijalnih zavisnosti autora.
            if (autor.Knjige.Count > 0)
                return false;

            if (_izdavacDao.GetAll().Any(i => i.Sef?.Id == id))
                return false;

            return _dao.Delete(id);
        }

        private string? Validiraj(Autor autor)
        {
            if (string.IsNullOrWhiteSpace(autor.Ime) ||
                string.IsNullOrWhiteSpace(autor.Prezime))
                return "Ime i prezime su obavezni.";

            if (string.IsNullOrWhiteSpace(autor.BrojLicneKarte))
                return "Broj licne karte je obavezan.";

            int at = autor.Email.IndexOf('@');
            int tacka = at < 0 ? -1 : autor.Email.IndexOf('.', at);

            if (at <= 0 || tacka < at + 2 ||
                tacka == autor.Email.Length - 1)
            {
                return "E-mail adresa nije ispravna.";
            }

            if (autor.GodineIskustva < 0)
                return "Godine iskustva ne mogu biti negativne.";

            if (autor.DatumRodjenja > DateTime.Today)
                return "Datum rodjenja ne moze biti u buducnosti.";

            return null;
        }
    }
}
