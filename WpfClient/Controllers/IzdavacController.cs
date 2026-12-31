using Core.DAO;
using Core.Models;
using Core.Observer;
using Core.Services;

namespace WpfClient.Controllers
{
    // Po uzoru na VehicleController.cs iz MVCExample, vjezbe 7.
    // Izmedju prozora sa izdavacima i IzdavacService-a (pravila).
    public class IzdavacController
    {
        private readonly IzdavacDao _dao;
        private readonly IzdavacService _service;

        public IzdavacController(IzdavacDao dao)
        {
            _dao = dao;
            _service = new IzdavacService(dao);
        }

        public List<Izdavac> GetAll()
        {
            return _service.GetAll();
        }

        public void Subscribe(IObserver observer)
        {
            _dao.Subject.Subscribe(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            _dao.Subject.Unsubscribe(observer);
        }

        // Autori koji su izdavali knjige kod izdavaca (spec 8.26)
        public List<Autor> AutoriIzdavaca(int izdavacId)
        {
            return _service.AutoriIzdavaca(izdavacId);
        }

        // Postavljanje sefa izdavaca; vraca tekst greske ili null (spec 8.26)
        public string? PostaviSefa(int izdavacId, int autorId)
        {
            return _service.PostaviSefa(izdavacId, autorId);
        }
    }
}