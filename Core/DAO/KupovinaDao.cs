using Core.Interfaces;
using Core.Models;
using Core.Storage;

namespace Core.DAO
{
    public class KupovinaDao : IKupovinaDao
    {
        private readonly List<Kupovina> _kupovine;
        private readonly Storage<Kupovina> _storage;

        public KupovinaDao()
        {
            _storage = new Storage<Kupovina>("kupovine.txt");
            _kupovine = _storage.Load();
        }

        public List<Kupovina> GetAll()
        {
            return new List<Kupovina>(_kupovine);
        }

        public void Add(Kupovina kupovina)
        {
            kupovina.Id = _kupovine.Count == 0 ? 1 : _kupovine.Max(k => k.Id) + 1;
            _kupovine.Add(kupovina);

            // odrzavamo veze u memoriji: posetilac i knjiga moraju znati za novu kupovinu
            if (kupovina.Posetilac != null)
            {
                kupovina.Posetilac.Kupovine.Add(kupovina);
            }

            if (kupovina.Posetilac != null && kupovina.Knjiga != null &&
                !kupovina.Knjiga.Kupili.Contains(kupovina.Posetilac))
            {
                kupovina.Knjiga.Kupili.Add(kupovina.Posetilac);
            }

            Save();
        }

        public bool Delete(int id)
        {
            Kupovina? kupovina = _kupovine.FirstOrDefault(k => k.Id == id);
            if (kupovina == null)
            {
                return false;
            }

            _kupovine.Remove(kupovina);
            kupovina.Posetilac?.Kupovine.Remove(kupovina);

            // posetilac ostaje u knjiga.Kupili samo ako ima jos neku kupovinu te knjige
            if (kupovina.Posetilac != null && kupovina.Knjiga != null &&
                !kupovina.Posetilac.Kupovine.Any(k => k.Knjiga == kupovina.Knjiga))
            {
                kupovina.Knjiga.Kupili.Remove(kupovina.Posetilac);
            }

            Save();
            return true;
        }

        private void Save()
        {
            _storage.Save(_kupovine);
        }
    }
}