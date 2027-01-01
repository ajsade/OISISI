using Core.DAO;
using Core.Models;
using Core.Services;

namespace WpfClient.Controllers
{
    // Po uzoru na VehicleController.cs iz MVCExample, vjezbe 7.
    // Izmedju prozora za poredjenje posetilaca i PoredjenjeService-a (spec 8.29).
    public class PoredjenjeController
    {
        private readonly PoredjenjeService _service;

        public PoredjenjeController(PosetilacDao posetilacDao, KnjigaDao knjigaDao, KupovinaDao kupovinaDao)
        {
            _service = new PoredjenjeService(posetilacDao, knjigaDao, kupovinaDao);
        }

        // Posetioci koji imaju obje knjige na listi zelja
        public List<Posetilac> ObjeNaListiZelja(int prvaKnjigaId, int drugaKnjigaId, string? upit)
        {
            return _service.ObjeNaListiZelja(prvaKnjigaId, drugaKnjigaId, upit);
        }

        // Posetioci koji su kupili prvu knjigu, a nisu drugu
        public List<Posetilac> KupiliPrvuNeDrugu(int prvaKnjigaId, int drugaKnjigaId, string? upit)
        {
            return _service.KupiliPrvuNeDrugu(prvaKnjigaId, drugaKnjigaId, upit);
        }
    }
}