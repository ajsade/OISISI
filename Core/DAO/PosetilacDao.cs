using Core.Interfaces; //zbog interfejsa kog klasa implementira
using Core.Models;  //treba nam zbog posjetioca
using Core.Observer; //zbog Subject-a koji obavjestava prozore o promjenama
using Core.Storage;

namespace Core.DAO //"adresa"klase
{
    public class PosetilacDao : IPosetilacDao //implementira ovaj interfejs
    {

        private readonly List<Posetilac> _posetioci;
        private readonly Storage<Posetilac> _storage;
        //lista sa objektima tipa Posjetilac, _posetioci je ime promjelnjive

        public Subject Subject { get; } = new Subject();
        //prozori se prijavljuju na njega, a mi ih obavijestimo poslije svake promjene

        public PosetilacDao() //kontruktor, priprema listu
        {
            _storage = new Storage<Posetilac>("posetioci.txt");
            _posetioci = _storage.Load();

        }

        public List<Posetilac> GetAll() //public da je mogu zvati servisi, konzola..
        {
            return new List<Posetilac>(_posetioci); //pravi se kopija da neko izvana ne bi slucajno obrisao
                                                    //ili dodao nesto u nasu internu listu, mimo adda i deletea
        }
        public Posetilac? GetById(int id)//vrati jednog ili nijednog(u slucaju null)posjetioca
        {
            return _posetioci.FirstOrDefault(p => p.Id == id);
            //prodji kroz listu i daj prvog koji zadovoljava uslov, a ako ne
            //zadovoljava uslov nijedan, daj null
            //za svakog posjetioca p provjeri da li je p.Id jednak trazenom id
        }

        // Save je javna, da je glavni prozor može pozvati iz menija File -> Save.
        // Inače DAO sam snima fajl poslije svake promjene.
        public void Save()
        {
            _storage.Save(_posetioci);

        }

        public void Add(Posetilac posetilac) //primi jednog posjetioca kog konza napravi iz unosa
        {
            int noviId = 1; //napravimo prom za novi id i setujemo je na 1, za prvog posjetioca
            if (_posetioci.Count > 0)//ako lista nije prazna
            {
                noviId = _posetioci.Max(p => p.Id) + 1;
                //max trazi najveci id u listi, ako je najveci 5 dodamo
                //i dobijemo sljedeci slobodan, 6
            }

            posetilac.Id = noviId; //upisemo taj broj u novog posjetioca
            _posetioci.Add(posetilac); //metoda liste koja dodaje posjetioca na kraj nase liste u memoriji
            Save(); //odmah upise cijeli listu u fajl, pa se nista ne gubi i da se program
                    //iznenada ugasi
            Subject.NotifyObservers(); //javimo prozorima da se lista promijenila
        }

        public void Update(Posetilac posetilac)
        {
            Posetilac? postojeci = GetById(posetilac.Id); //trazi posjetioca sa tim Id-jem

            if (postojeci != null) //ako je posjetilac nadjen
            {
                //ne mijenjamo objekat u listi novim, nego prepisemo polja u postojeci,
                //da kupovine i lista zelja (i objekti koji upucuju na njega) ostanu povezani
                postojeci.PrepisiOsnovnePodatke(posetilac);
                Save();  //upisemo odmah izmjene u fajl
                Subject.NotifyObservers(); //javimo prozorima da se lista promijenila
            }
        }

        public bool Delete(int id)
        {
            Posetilac? posetilac = GetById(id); //ptonalazi psojetioca po id-u
            if (posetilac == null)
            {
                return false; //ako ga ne pronadje,metoda tu zavrsi i nema brisanja
            }

            _posetioci.Remove(posetilac); //izbacuje tog psojetyioca iz liste u memoriji. Remove pripada lsiti
            Save(); //upisuje listu u fajl, bez tog obrisanog posjetioca
            Subject.NotifyObservers(); //javimo prozorima da se lista promijenila
            return true; //javlja da je brisanje uspjelo
        }
    }
}