using Core.Interfaces;
using Core.Models;
using Core.Storage;
using Core.Observer;

namespace Core.DAO
{
    public class KnjigaDao : IKnjigaDao
    {
        private readonly List<Knjiga> _knjige;
        private readonly Storage<Knjiga> _storage;

        // Po uzoru na CRUDExample, vezbe 6.
        public Subject Subject { get; } = new Subject();

        public KnjigaDao()
        {
            _storage = new Storage<Knjiga>("knjige.txt");
            _knjige = _storage.Load();
        }

        public List<Knjiga> GetAll()
        {
            return new List<Knjiga>(_knjige);
        }

        public Knjiga? GetById(int id)
        {
            return _knjige.FirstOrDefault(k => k.Id == id);
        }

        public Knjiga? GetByIsbn(string isbn)
        {
            return _knjige.FirstOrDefault(k => k.ISBN == isbn);
        }

        public void Add(Knjiga knjiga)
        {
            knjiga.Id = _knjige.Count == 0 ? 1 : _knjige.Max(k => k.Id) + 1;
            _knjige.Add(knjiga);
            Save();
            Subject.NotifyObservers();
        }

        public void Update(Knjiga knjiga)
        {
            Knjiga? postojeca = GetById(knjiga.Id);

            if (postojeca != null)
            {
                // prepisemo polja u postojeci objekat, da kupovine i liste zelja ostanu povezani
                postojeca.PrepisiOsnovnePodatke(knjiga);
                Save();
                Subject.NotifyObservers();
            }
        }

        public bool Delete(int id)
        {
            Knjiga? knjiga = GetById(id);

            if (knjiga == null)
                return false;

            _knjige.Remove(knjiga);
            Save();
            Subject.NotifyObservers();
            return true;
        }

        private void Save()
        {
            _storage.Save(_knjige);
        }
    }
}