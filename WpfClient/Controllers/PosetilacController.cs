using Core.DAO;
using Core.Models;
using Core.Observer;
using Core.Services;

namespace WpfClient.Controllers
{
    // Po uzoru na VehicleController.cs iz MVCExample, vjezbe 7, a po izgledu uskladjeno sa AutorController.cs.
    // Kontroler prima i vraca prave objekte (Posetilac), nikad DTO.
    public class PosetilacController
    {
        private readonly PosetilacDao _dao;
        private readonly PosetilacService _service;

        public PosetilacController(PosetilacDao dao, KnjigaDao knjigaDao, KupovinaDao kupovinaDao)
        {
            _dao = dao;
            _service = new PosetilacService(dao, knjigaDao, kupovinaDao);
        }

        public List<Posetilac> GetAll()
        {
            return _service.GetAll();
        }

        public Posetilac? GetById(int id)
        {
            return _service.GetById(id);
        }

        // prozor se prijavljuje da bude obavjesten kad se lista posetilaca promijeni
        public void Subscribe(IObserver observer)
        {
            _service.Subscribe(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            _dao.Subject.Unsubscribe(observer);
        }

        // Add i Update vracaju poruku o gresci, ili null ako je sve u redu
        public string? Add(Posetilac posetilac)
        {
            return _service.Add(posetilac);
        }

        public string? Update(Posetilac posetilac)
        {
            return _service.Update(posetilac);
        }

        // Vraca tekst greske ili null ako je kupovina poništena
        public string? PonistiKupovinu(int posetilacId, int kupovinaId)
        {
            return _service.PonistiKupovinu(posetilacId, kupovinaId);
        }


        // Knjige koje se smiju dodati na listu zelja posetioca (nisu kupljene, nisu vec na listi)
        public List<Knjiga> DostupneZaListuZelja(int posetilacId)
        {
            return _service.DostupneZaListuZelja(posetilacId);
        }

        // Vraca tekst greske ili null ako je knjiga dodata na listu zelja
        public string? DodajNaListuZelja(int posetilacId, int knjigaId)
        {
            return _service.DodajNaListuZelja(posetilacId, knjigaId);
        }

        // Pretraga posetilaca po upitu (prazan upit vraca sve)
        public List<Posetilac> Pretrazi(string? upit)
        {
            return _service.Pretrazi(upit);
        }

        // Jedna stranica posetilaca: pretraga + sortiranje + paginacija (spec 8.20)
        public (List<Posetilac> Stavke, int Strana, int UkupnoStrana) PrikaziStranicu(
            string? upit, string? kolona, bool rastuce, int strana, int velicinaStrane)
        {
            return _service.PrikaziStranicu(upit, kolona, rastuce, strana, velicinaStrane);
        }

        // Posetioci koji na listi zelja imaju knjige izabranog autora (spec 8.27)
        public List<Posetilac> PosetiociSaKnjigamaAutora(int autorId, string? upit)
        {
            return _service.PosetiociSaKnjigamaAutora(autorId, upit);
        }

        public bool Delete(int id)
        {
            return _service.Delete(id);
        }
    }
}