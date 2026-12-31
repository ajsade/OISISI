using System.ComponentModel;
using System.Text.RegularExpressions;
using Core.Models;

namespace WpfClient.DTO
{
    // Po uzoru na VehicleDTO.cs iz CRUDExample (vjezbe 5) i ValidationExample (vjezbe 8),
    // a po izgledu uskladjeno sa AutorDTO.cs.
    // DTO postoji samo u GUI sloju: prozor i tabela rade sa njim, a kontroler dobija pravi Posetilac.
    public class PosetilacDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        public int Id { get; set; }

        private string brojClanskeKarte = "";
        public string BrojClanskeKarte
        {
            get { return brojClanskeKarte; }
            set
            {
                if (value != brojClanskeKarte)
                {
                    brojClanskeKarte = value;
                    OnPropertyChanged("BrojClanskeKarte");
                }
            }
        }

        private string ime = "";
        public string Ime
        {
            get { return ime; }
            set
            {
                if (value != ime)
                {
                    ime = value;
                    OnPropertyChanged("Ime");
                }
            }
        }

        private string prezime = "";
        public string Prezime
        {
            get { return prezime; }
            set
            {
                if (value != prezime)
                {
                    prezime = value;
                    OnPropertyChanged("Prezime");
                }
            }
        }

        private string kontaktTelefon = "";
        public string KontaktTelefon
        {
            get { return kontaktTelefon; }
            set
            {
                if (value != kontaktTelefon)
                {
                    kontaktTelefon = value;
                    OnPropertyChanged("KontaktTelefon");
                }
            }
        }

        private string email = "";
        public string Email
        {
            get { return email; }
            set
            {
                if (value != email)
                {
                    email = value;
                    OnPropertyChanged("Email");
                }
            }
        }

        private string trenutnaGodinaClanstva = "";
        public string TrenutnaGodinaClanstva
        {
            get { return trenutnaGodinaClanstva; }
            set
            {
                if (value != trenutnaGodinaClanstva)
                {
                    trenutnaGodinaClanstva = value;
                    OnPropertyChanged("TrenutnaGodinaClanstva");
                }
            }
        }

        private string ulica = "";
        public string Ulica
        {
            get { return ulica; }
            set
            {
                if (value != ulica)
                {
                    ulica = value;
                    OnPropertyChanged("Ulica");
                }
            }
        }

        private string broj = "";
        public string Broj
        {
            get { return broj; }
            set
            {
                if (value != broj)
                {
                    broj = value;
                    OnPropertyChanged("Broj");
                }
            }
        }

        private string grad = "";
        public string Grad
        {
            get { return grad; }
            set
            {
                if (value != grad)
                {
                    grad = value;
                    OnPropertyChanged("Grad");
                }
            }
        }

        private string drzava = "";
        public string Drzava
        {
            get { return drzava; }
            set
            {
                if (value != drzava)
                {
                    drzava = value;
                    OnPropertyChanged("Drzava");
                }
            }
        }

        private DateTime? datumRodjenja;
        public DateTime? DatumRodjenja
        {
            get { return datumRodjenja; }
            set
            {
                if (value != datumRodjenja)
                {
                    datumRodjenja = value;
                    OnPropertyChanged("DatumRodjenja");
                }
            }
        }

        private StatusPosetioca status = StatusPosetioca.Redovan;
        public StatusPosetioca Status
        {
            get { return status; }
            set
            {
                if (value != status)
                {
                    status = value;
                    OnPropertyChanged("Status");
                }
            }
        }
        // prosjecna ocjena za kolonu u tabeli (samo za prikaz i sortiranje, ne unosi se u dijalogu)
        public double ProsecnaOcena { get; set; }

        // jedna kolona "Adresa" u tabeli
        public string AdresaTekst
        {
            get { return $"{Ulica} {Broj}, {Grad}, {Drzava}"; }
        }

        public PosetilacDTO()
        {
        }

        // iz pravog posetioca pravi DTO (za tabelu i za dijalog izmjene)
        public PosetilacDTO(Posetilac posetilac)
        {
            Id = posetilac.Id;
            ProsecnaOcena = posetilac.ProsecnaOcena;
            brojClanskeKarte = posetilac.BrojClanskeKarte;
            ime = posetilac.Ime;
            prezime = posetilac.Prezime;
            datumRodjenja = posetilac.DatumRodjenja;
            kontaktTelefon = posetilac.KontaktTelefon;
            email = posetilac.Email;
            trenutnaGodinaClanstva = posetilac.TrenutnaGodinaClanstva.ToString();
            status = posetilac.Status;
            ulica = posetilac.Adresa.Ulica;
            broj = posetilac.Adresa.Broj;
            grad = posetilac.Adresa.Grad;
            drzava = posetilac.Adresa.Drzava;
        }

        // iz DTO-a pravi pravog posetioca; kontroler radi samo sa pravim objektima
        // (po uzoru na ToVehicle() iz ValidationExample, vezbe 8)
        public Posetilac ToPosetilac()
        {
            return new Posetilac
            {
                Id = Id,
                BrojClanskeKarte = BrojClanskeKarte,
                Ime = Ime,
                Prezime = Prezime,
                DatumRodjenja = DatumRodjenja!.Value,
                KontaktTelefon = KontaktTelefon,
                Email = Email,
                TrenutnaGodinaClanstva = int.Parse(TrenutnaGodinaClanstva),
                Status = Status,
                Adresa = new Adresa
                {
                    Ulica = Ulica,
                    Broj = Broj,
                    Grad = Grad,
                    Drzava = Drzava
                }
            };
        }

        // ---------- validacija (IDataErrorInfo), po uzoru na ValidationExample, vezbe 8 ----------

        public string Error => string.Empty;

        // obavezno polje, bez znakova koji bi pokvarili tekstualni fajl
        private string ProveriTekst(string vrednost)
        {
            if (string.IsNullOrWhiteSpace(vrednost))
                return "Polje je obavezno.";

            if (vrednost.Contains('|') || vrednost.Contains(';')
                || vrednost.Contains('\n') || vrednost.Contains('\r'))
                return "Unos sadrzi nedozvoljene znakove.";

            return string.Empty;
        }

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case "BrojClanskeKarte":
                    case "Ime":
                    case "Prezime":
                    case "KontaktTelefon":
                    case "Ulica":
                    case "Broj":
                    case "Grad":
                    case "Drzava":
                        return ProveriTekst(GetTekst(columnName));

                    case "Email":
                        if (ProveriTekst(Email) != string.Empty)
                            return ProveriTekst(Email);

                        if (!Regex.IsMatch(Email, @"^[^@\s]+@[^@.\s]+(\.[^@.\s]+)+$"))
                            return "E-mail adresa nije ispravna.";
                        break;

                    case "DatumRodjenja":
                        if (!DatumRodjenja.HasValue)
                            return "Datum rodjenja je obavezan.";

                        if (DatumRodjenja.Value > DateTime.Today)
                            return "Datum ne moze biti u buducnosti.";
                        break;

                    case "TrenutnaGodinaClanstva":
                        if (!int.TryParse(TrenutnaGodinaClanstva, out int godina) || godina <= 0)
                            return "Unesite ceo broj veci od nule.";
                        break;
                }

                return string.Empty;
            }
        }

        // pomocna: vrati tekst polja po imenu (da ne pisemo isti poziv osam puta)
        private string GetTekst(string ime)
        {
            switch (ime)
            {
                case "BrojClanskeKarte": return BrojClanskeKarte;
                case "Ime": return Ime;
                case "Prezime": return Prezime;
                case "KontaktTelefon": return KontaktTelefon;
                case "Ulica": return Ulica;
                case "Broj": return Broj;
                case "Grad": return Grad;
                default: return Drzava;
            }
        }

        private readonly string[] _validatedProperties =
        {
            "BrojClanskeKarte", "Ime", "Prezime", "DatumRodjenja",
            "KontaktTelefon", "Email", "TrenutnaGodinaClanstva",
            "Ulica", "Broj", "Grad", "Drzava"
        };

        public bool IsValid
        {
            get
            {
                foreach (var property in _validatedProperties)
                {
                    if (this[property] != string.Empty)
                        return false;
                }

                return true;
            }
        }

        // ---------- INotifyPropertyChanged ----------

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
                PropertyChanged(this, new PropertyChangedEventArgs("IsValid"));
            }
        }
    }
}