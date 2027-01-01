using Core.Interfaces;
using Core.Models;

namespace Core.Services
{
    // Poredjenje posetilaca po dvije knjige (spec 8.29).
    // Posetilaca vraca u grupama, a tekstualna pretraga koristi ista pravila kao i inace (PosetilacService.Pretrazi).
    public class PoredjenjeService
    {
        private readonly PosetilacService _posetilacService;

        public PoredjenjeService(IPosetilacDao posetilacDao, IKnjigaDao knjigaDao, IKupovinaDao kupovinaDao)
        {
            _posetilacService = new PosetilacService(posetilacDao, knjigaDao, kupovinaDao);
        }

        // Grupa 1: posetioci koji na listi zelja imaju obje izabrane knjige
        public List<Posetilac> ObjeNaListiZelja(int prvaKnjigaId, int drugaKnjigaId, string? upit)
        {
            List<Posetilac> grupa = _posetilacService.GetAll()
                .Where(p => p.ListaZelja.Any(k => k.Id == prvaKnjigaId)
                         && p.ListaZelja.Any(k => k.Id == drugaKnjigaId))
                .ToList();

            return _posetilacService.Pretrazi(grupa, upit);
        }

        // Grupa 2: posetioci koji su kupili prvu knjigu, a nisu kupili drugu
        public List<Posetilac> KupiliPrvuNeDrugu(int prvaKnjigaId, int drugaKnjigaId, string? upit)
        {
            List<Posetilac> grupa = _posetilacService.GetAll()
                .Where(p => p.Kupovine.Any(k => k.Knjiga != null && k.Knjiga.Id == prvaKnjigaId)
                         && !p.Kupovine.Any(k => k.Knjiga != null && k.Knjiga.Id == drugaKnjigaId))
                .ToList();

            return _posetilacService.Pretrazi(grupa, upit);
        }
    }
}