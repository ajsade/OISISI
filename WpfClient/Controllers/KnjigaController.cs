using Core.DAO;
using Core.Models;
using Core.Observer;
using Core.Services;
using System.Collections.Generic;

namespace WpfClient.Controllers
{
    // Po uzoru na VehicleController.cs iz MVCExample, vezbe 7.
    public class KnjigaController
    {
        private readonly KnjigaDao _dao;
        private readonly KnjigaService _service;

        public KnjigaController(KnjigaDao dao,
                                IzdavacDao izdavacDao,
                                AutorDao autorDao)
        {
            _dao = dao;
            _service = new KnjigaService(dao, izdavacDao, autorDao);
        }

        public List<Knjiga> GetAll()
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
    }
}