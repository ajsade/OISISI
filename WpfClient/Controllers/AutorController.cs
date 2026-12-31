using System;
using System.Collections.Generic;
using System.Text;
using Core.DAO;
using Core.Models;
using Core.Observer;
using Core.Services;
using System.Collections.Generic;

namespace WpfClient.Controllers
{
    // Po uzoru na VehicleController.cs iz MVCExample, vezbe 7.
    public class AutorController
    {
        private readonly AutorDao _dao;
        private readonly AutorService _service;
        public AutorController(AutorDao dao, IzdavacDao izdavacDao, KnjigaDao knjigaDao)
        {
            _dao = dao;
            _service = new AutorService(dao, izdavacDao, knjigaDao);
        }

        public List<Autor> GetAll()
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

        public string? Add(Autor autor)
        {
            return _service.Add(autor);
        }

        public Autor? GetById(int id)
        {
            return _service.GetById(id);
        }

        public string? Update(Autor autor)
        {
            return _service.Update(autor);
        }

        // Knjige koje autoru jos nisu dodate (spec 8.22)
        public List<Knjiga> DostupneKnjige(int autorId)
        {
            return _service.DostupneZaAutora(autorId);
        }

        // Dodavanje knjige autoru (spec 8.22)
        public string? DodajKnjigu(int autorId, int knjigaId)
        {
            return _service.DodajKnjigu(autorId, knjigaId);
        }

        // Uklanjanje knjige sa autora (spec 8.23)
        public string? UkloniKnjigu(int autorId, int knjigaId)
        {
            return _service.UkloniKnjigu(autorId, knjigaId);
        }
        public bool Delete(int id)
        {
            return _service.Delete(id);
        }
    }
}
