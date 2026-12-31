using Core.Models;

namespace WpfClient.DTO
{
    // DTO za tabelu autora izabranog izdavaca (ime, prezime, godine iskustva).
    public class IzdavacAutorDTO
    {
        public int Id { get; set; }
        public string Ime { get; set; } = "";
        public string Prezime { get; set; } = "";
        public int GodineIskustva { get; set; }

        public IzdavacAutorDTO(Autor autor)
        {
            Id = autor.Id;
            Ime = autor.Ime;
            Prezime = autor.Prezime;
            GodineIskustva = autor.GodineIskustva;
        }
    }
}