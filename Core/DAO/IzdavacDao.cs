using Core.Interfaces;
using Core.Models;
using Core.Storage;
using Core.Observer;

namespace Core.DAO
{
    public class IzdavacDao : IIzdavacDao
    {
        private readonly List<Izdavac> _izdavaci;

        private readonly Storage<Izdavac> _storage;

        // Po uzoru na CRUDExample, vezbe 6: pregledi se prijave na Subject i dobiju obavijest kad se izdavac promijeni
        public Subject Subject { get; } = new Subject();
        public IzdavacDao()
        {
            _storage = new Storage<Izdavac>("izdavaci.txt");
            _izdavaci = _storage.Load();
        }

        public List<Izdavac> GetAll() //vraca kopiju liste, da niko izvana ne mijenja nasu internu listu mimo Add i Delete
        {
            return new List<Izdavac>(_izdavaci);
        }

        public Izdavac? GetById(int id) //vraca jednog ili nijednog izdavaca
        {
            return _izdavaci.FirstOrDefault(i => i.Id == id);
        }

        public void Save() //upise listu izdavaca u izdavaci.txt (serijalizacija)
        {
            _storage.Save(_izdavaci);
        }

        public void Add(Izdavac izdavac)//primi jednog izdavaca kog ce konzola napraviti iz unosa
        {
            izdavac.Id = _izdavaci.Count == 0 ? 1 : _izdavaci.Max(i => i.Id) + 1; //novi Id = najveci + 1
            _izdavaci.Add(izdavac); //doda ga na kraj liste u memoriji
            Save(); //odmah upise cijelu listu u fajl
        }

        public void Update(Izdavac izdavac)
        {
            Izdavac? postojeci = GetById(izdavac.Id);
            if (postojeci != null)
            {
                //ne mijenjamo objekat u listi novim, nego prepisemo polja u postojeci,
                //da ostali objekti (knjige...) koji upucuju na njega i dalje upucuju na pravi
                postojeci.PrepisiOsnovnePodatke(izdavac);
                Save();
                Subject.NotifyObservers();
            }
        }

        public bool Delete(int id)
        {
            Izdavac? izdavac = GetById(id); //pronalazi izdavaca
            if (izdavac == null)
            {
                return false;
            }

            _izdavaci.Remove(izdavac); //izbaci ga
            Save(); //upise izmjene u fajl
            return true;
        }
    }
}