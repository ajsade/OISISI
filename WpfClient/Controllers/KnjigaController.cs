using Core.DAO;
using Core.Models;
using Core.Observer;
using Core.Services;

namespace WpfClient.Controllers
{
    // Po uzoru na VehicleController.cs iz MVCExample, vezbe 7.
    public class KnjigaController
    {
        private readonly KnjigaDao _dao;
        private readonly KnjigaService _service;
        // za padajucu listu izdavaca i listu autora u dijalogu
        private readonly IzdavacService _izdavacService;
        private readonly AutorService _autorService;

        public KnjigaController(KnjigaDao dao,
                        IzdavacDao izdavacDao,
                        AutorDao autorDao,
                        KupovinaDao kupovinaDao)
        {
            _dao = dao;
            _service = new KnjigaService(dao, izdavacDao, autorDao, kupovinaDao);
            _izdavacService = new IzdavacService(izdavacDao);
            _autorService = new AutorService(autorDao, izdavacDao, dao);
        }

        public List<Knjiga> GetAll()
        {
            return _service.GetAll();
        }

        public Knjiga? GetById(int id)
        {
            return _service.GetById(id);
        }

        public List<Izdavac> GetAllIzdavaci()
        {
            return _izdavacService.GetAll();
        }

        public List<Autor> GetAllAutori()
        {
            return _autorService.GetAll();
        }

        public void Subscribe(IObserver observer)
        {
            _dao.Subject.Subscribe(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            _dao.Subject.Unsubscribe(observer);
        }

        // Add i Update vracaju poruku o gresci, ili null ako je sve u redu
        public string? Add(Knjiga knjiga, int? izdavacId, List<int> autorIds)
        {
            return _service.Add(knjiga, izdavacId, autorIds);
        }

        public string? Update(Knjiga knjiga, int? izdavacId, List<int> autorIds)
        {
            return _service.Update(knjiga, izdavacId, autorIds);
        }

        public bool Delete(int id)
        {
            return _service.Delete(id);
        }
    }
}