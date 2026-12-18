using Core.Models;
using System.ComponentModel;

namespace WpfClient.DTO
{
    // Po uzoru na VehicleDTO.cs iz CRUDExample, vezbe 5.
    public class KnjigaDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string isbn = "";
        public string ISBN
        {
            get { return isbn; }
            set
            {
                if (value != isbn)
                {
                    isbn = value;
                    OnPropertyChanged("ISBN");
                }
            }
        }

        private string naziv = "";
        public string Naziv
        {
            get { return naziv; }
            set
            {
                if (value != naziv)
                {
                    naziv = value;
                    OnPropertyChanged("Naziv");
                }
            }
        }

        private decimal cena;
        public decimal Cena
        {
            get { return cena; }
            set
            {
                if (value != cena)
                {
                    cena = value;
                    OnPropertyChanged("Cena");
                }
            }
        }

        private int godinaIzdanja;
        public int GodinaIzdanja
        {
            get { return godinaIzdanja; }
            set
            {
                if (value != godinaIzdanja)
                {
                    godinaIzdanja = value;
                    OnPropertyChanged("GodinaIzdanja");
                }
            }
        }

        private string zanr = "";
        public string Zanr
        {
            get { return zanr; }
            set
            {
                if (value != zanr)
                {
                    zanr = value;
                    OnPropertyChanged("Zanr");
                }
            }
        }

        public KnjigaDTO(Knjiga knjiga)
        {
            Id = knjiga.Id;
            isbn = knjiga.ISBN;
            naziv = knjiga.Naziv;
            cena = knjiga.Cena;
            godinaIzdanja = knjiga.GodinaIzdanja;
            zanr = knjiga.Zanr;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this,
                    new PropertyChangedEventArgs(name));
            }
        }
    }
}