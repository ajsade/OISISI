using System.ComponentModel;
using System.Globalization;
using Core.Models;

namespace WpfClient.DTO
{
    // Po uzoru na VehicleDTO.cs iz CRUDExample (vezbe 5) i ValidationExample (vezbe 8).
    // Prosireno za dijalog dodavanja/izmjene knjige: validacija, izdavac i autori, pretvaranje u Knjiga.
    // Cena, godina izdanja i broj strana se u dijalogu kucaju kao tekst (pa mogu da se provjere),
    // a tabela i dalje dobija pravi broj preko Cena i GodinaIzdanja.
    public class KnjigaDTO : INotifyPropertyChanged, IDataErrorInfo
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

        private string cenaTekst = "";
        public string CenaTekst
        {
            get { return cenaTekst; }
            set
            {
                if (value != cenaTekst)
                {
                    cenaTekst = value;
                    OnPropertyChanged("CenaTekst");
                }
            }
        }

        private string godinaIzdanjaTekst = "";
        public string GodinaIzdanjaTekst
        {
            get { return godinaIzdanjaTekst; }
            set
            {
                if (value != godinaIzdanjaTekst)
                {
                    godinaIzdanjaTekst = value;
                    OnPropertyChanged("GodinaIzdanjaTekst");
                }
            }
        }

        private string brojStranaTekst = "";
        public string BrojStranaTekst
        {
            get { return brojStranaTekst; }
            set
            {
                if (value != brojStranaTekst)
                {
                    brojStranaTekst = value;
                    OnPropertyChanged("BrojStranaTekst");
                }
            }
        }

        // izabrani izdavac (samo Id; pravog izdavaca pronalazi servis)
        private int? izdavacId;
        public int? IzdavacId
        {
            get { return izdavacId; }
            set
            {
                if (value != izdavacId)
                {
                    izdavacId = value;
                    OnPropertyChanged("IzdavacId");
                }
            }
        }

        // izabrani autori (samo Id-jevi)
        private List<int> autorIds = new List<int>();
        public List<int> AutorIds
        {
            get { return autorIds; }
            set
            {
                autorIds = value;
                OnPropertyChanged("AutorIds");
            }
        }

        // pravi brojevi za tabelu (iz teksta); ako tekst nije ispravan, vrati 0
        public decimal Cena
        {
            get { return ProcitajCenu(cenaTekst) ?? 0; }
        }

        public int GodinaIzdanja
        {
            get { return int.TryParse(godinaIzdanjaTekst, out int godina) ? godina : 0; }
        }

        public int BrojStrana
        {
            get { return int.TryParse(brojStranaTekst, out int strane) ? strane : 0; }
        }

        public KnjigaDTO()
        {
        }

        public KnjigaDTO(Knjiga knjiga)
        {
            Id = knjiga.Id;
            isbn = knjiga.ISBN;
            naziv = knjiga.Naziv;
            zanr = knjiga.Zanr;
            cenaTekst = knjiga.Cena.ToString("0.00", CultureInfo.InvariantCulture);
            godinaIzdanjaTekst = knjiga.GodinaIzdanja.ToString();
            brojStranaTekst = knjiga.BrojStrana.ToString();
            izdavacId = knjiga.Izdavac?.Id;
            autorIds = knjiga.Autori.Select(a => a.Id).ToList();
        }

        // iz DTO-a pravi pravu knjigu (bez veza); izdavac i autori se prosljedjuju posebno kao Id-jevi
        // (po uzoru na ToVehicle() iz ValidationExample, vezbe 8)
        public Knjiga ToKnjiga()
        {
            return new Knjiga
            {
                Id = Id,
                ISBN = ISBN,
                Naziv = Naziv,
                Zanr = Zanr,
                GodinaIzdanja = GodinaIzdanja,
                Cena = Cena,
                BrojStrana = BrojStrana
            };
        }

        // cena moze da se ukuca i sa zarezom (12,50) i sa tackom (12.50)
        private static decimal? ProcitajCenu(string tekst)
        {
            string normalizovano = tekst.Trim().Replace(',', '.');

            if (decimal.TryParse(normalizovano, NumberStyles.Number,
                                 CultureInfo.InvariantCulture, out decimal cena))
            {
                return cena;
            }

            return null;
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
                    case "ISBN":
                        return ProveriTekst(ISBN);

                    case "Naziv":
                        return ProveriTekst(Naziv);

                    case "Zanr":
                        return ProveriTekst(Zanr);

                    case "CenaTekst":
                        decimal? cena = ProcitajCenu(CenaTekst);
                        if (cena == null || cena < 0)
                            return "Unesite cenu (broj, nije negativan).";
                        break;

                    case "GodinaIzdanjaTekst":
                        if (!int.TryParse(GodinaIzdanjaTekst, out int godina) || godina <= 0)
                            return "Unesite ceo broj veci od nule.";
                        break;

                    case "BrojStranaTekst":
                        if (!int.TryParse(BrojStranaTekst, out int strane) || strane <= 0)
                            return "Unesite ceo broj veci od nule.";
                        break;

                    case "IzdavacId":
                        if (!IzdavacId.HasValue)
                            return "Izaberite izdavaca.";
                        break;

                    case "AutorIds":
                        if (AutorIds.Count == 0)
                            return "Izaberite bar jednog autora.";
                        break;
                }

                return string.Empty;
            }
        }

        private readonly string[] _validatedProperties =
        {
            "ISBN", "Naziv", "Zanr", "CenaTekst", "GodinaIzdanjaTekst",
            "BrojStranaTekst", "IzdavacId", "AutorIds"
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