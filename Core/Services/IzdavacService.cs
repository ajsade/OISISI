using Core.Interfaces;
using Core.Models;

namespace Core.Services
{
    public class IzdavacService
    {
        private readonly IIzdavacDao _dao;
        //servis drzi DAO za izdavace, preko interfejsa, pa ga ne zanima
        //kako je DAO napravljen

        public IzdavacService(IIzdavacDao dao)
        {
            _dao = dao; //konstruktor prima dao izvana i upisuje ga u polje _dao
                        //da ga ostale metode mogu koristiti
        }

        public List<Izdavac> GetAll()
        //pita DAO za izdavace i vraca ih dalje
        {
            return _dao.GetAll();
        }

        public Izdavac? GetById(int id) //trazi jednog izdavaca po Id-ju
        {
            return _dao.GetById(id);
        }

        public string? Add(Izdavac izdavac)
        {
            //prvo provjera da naziv i sifra nisu prazni
            if (string.IsNullOrWhiteSpace(izdavac.Sifra))
            {
                return "Šifra izdavača je obavezna.";
            }

            if (string.IsNullOrWhiteSpace(izdavac.Naziv))
            {
                return "Naziv izdavača je obavezan.";
            }

            bool postoji = _dao.GetAll().Any(i => i.Sifra == izdavac.Sifra);
            //postoji li bar jedan izdavac sa istom sifrom
            if (postoji)
            {
                return "Izdavač sa tom šifrom već postoji.";
            }
            //tek kad prodjemo sve provjere, zovemo dao.
            _dao.Add(izdavac);
            return null;
        }

        public string? Update(Izdavac izdavac)
        {
            if (string.IsNullOrWhiteSpace(izdavac.Naziv))
            {
                return "Naziv izdavača je obavezan.";
            }

            if (_dao.GetById(izdavac.Id) == null)
            {
                return "Izdavač nije pronađen.";
            }

            if (string.IsNullOrWhiteSpace(izdavac.Sifra))
            {
                return "Šifra izdavača je obavezna.";
            }

            //sifra je obican atribut, ali ostaje jedinstvena medju izdavacima
            bool zauzeta = _dao.GetAll().Any(i => i.Sifra == izdavac.Sifra && i.Id != izdavac.Id);
            if (zauzeta)
            {
                return "Drugi izdavač već ima tu šifru.";
            }

            _dao.Update(izdavac);
            return null;
        }

        // Autori koji su izdavali knjige kod izdavaca (spec 8.26): izracunava se iz njegovih knjiga
        public List<Autor> AutoriIzdavaca(int izdavacId)
        {
            Izdavac? izdavac = _dao.GetById(izdavacId);
            if (izdavac == null)
                return new List<Autor>();

            return izdavac.Autori;
        }

        // Postavljanje novog sefa izdavaca (spec 8.26).
        // Sef moze postati samo autor koji ima najmanje 5 godina iskustva.
        public const int MinGodinaIskustvaSefa = 5;

        public string? PostaviSefa(int izdavacId, int autorId)
        {
            Izdavac? izdavac = _dao.GetById(izdavacId);
            if (izdavac == null)
                return "Izdavač nije pronađen.";

            // birati se moze samo medju autorima koji su izdavali knjige kod ovog izdavaca
            Autor? autor = izdavac.Autori.FirstOrDefault(a => a.Id == autorId);
            if (autor == null)
                return "Autor nije izdavao knjige kod ovog izdavača.";

            // poruka je fiksan tekst (broj 5 je isti kao MinGodinaIskustvaSefa), da bi se mogla prevesti u WpfClient-u
            if (autor.GodineIskustva < MinGodinaIskustvaSefa)
                return "Autor mora imati najmanje 5 godina iskustva da bi postao šef izdavača.";

            if (izdavac.Sef == autor)
                return "Taj autor je već šef ovog izdavača.";

            izdavac.Sef = autor;
            _dao.Update(izdavac);   // snimi u fajl i javi pregledima da se osvjeze
            return null;
        }
        public bool Delete(int id)
        {
            return _dao.Delete(id);
        }
    }
}