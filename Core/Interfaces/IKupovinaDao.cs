using Core.Models;

namespace Core.Interfaces
{
    public interface IKupovinaDao
    {
        List<Kupovina> GetAll();
        void Add(Kupovina kupovina);
        bool Delete(int id);
    }
}