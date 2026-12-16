using Core.Interfaces;
using Core.Models;
using Core.Storage;
using Core.Observer;

namespace Core.DAO
{
    public class AutorDao : IAutorDao
    {
        private readonly List<Autor> _autori;
        private readonly Storage<Autor> _storage;

        public AutorDao()
        {
            _storage = new Storage<Autor>("autori.txt");
            _autori = _storage.Load();
        }

        public List<Autor> GetAll()
        {
            return new List<Autor>(_autori);
        }

        public Autor? GetById(int id)
        {
            return _autori.FirstOrDefault(a => a.Id == id);
        }

        // Po uzoru na CRUDExample, vezbe 6.
        public Subject Subject { get; } = new Subject();

        public void Add(Autor autor)
        {
            int noviId = _autori.Count == 0
                ? 1
                : _autori.Max(a => a.Id) + 1;

            autor.Id = noviId;
            _autori.Add(autor);
            Save();
            Subject.NotifyObservers();
        }

        public void Update(Autor autor)
        {
            Autor? postojeci = GetById(autor.Id);

            if (postojeci != null)
            {
                // prepisemo polja u postojeci objekat, da knjige koje upucuju na njega ostanu povezane
                postojeci.PrepisiOsnovnePodatke(autor);
                Save();
                Subject.NotifyObservers();
            }
        }

        public bool Delete(int id)
        {
            Autor? autor = GetById(id);

            if (autor == null)
                return false;

            _autori.Remove(autor);
            Save();
            Subject.NotifyObservers();
            return true;
        }

        private void Save()
        {
            _storage.Save(_autori);
        }
    }
}
