using System.ComponentModel;
using System.Globalization;
using System.Resources;
using System.Windows.Data;

namespace WpfClient.Localization
{
    // Lokalizacija (spec 8.32), po uzoru na LocalizationExample sa vezbi 8.
    // Jedini objekat ove klase (Instance) cuva trenutni jezik i vraca prevod po kljucu iz Resources.resx
    // (srpski) odnosno Resources.en-US.resx (engleski).
    public class TranslationSource : INotifyPropertyChanged
    {
        public static TranslationSource Instance { get; } = new TranslationSource();

        // "WpfClient.Localization.Resources" = prostor imena + naziv fajla Resources.resx
        private readonly ResourceManager _resourceManager =
            new ResourceManager("WpfClient.Localization.Resources", typeof(TranslationSource).Assembly);

        private CultureInfo _currentCulture = new CultureInfo("sr-RS");

        // prevod po kljucu; ako kljuca nema, vraca sam kljuc (da se odmah vidi sta fali)
        public string this[string key]
        {
            get { return _resourceManager.GetString(key, _currentCulture) ?? "!" + key + "!"; }
        }

        public CultureInfo CurrentCulture
        {
            get { return _currentCulture; }
            set
            {
                if (!Equals(_currentCulture, value))
                {
                    _currentCulture = value;
                    // prazan naziv = "promijenilo se sve", pa se svi {ns:Loc ...} izrazi osvjeze
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        // ---------- pomocne metode za tekstove u C# kodu (poruke, naslovi) ----------

        // T("Kljuc") = prevod na trenutnom jeziku
        public static string T(string key)
        {
            return Instance[key];
        }

        // F("Kljuc", a, b) = prevod u kome se {0}, {1} zamjenjuju vrijednostima
        public static string F(string key, params object?[] args)
        {
            return string.Format(Instance[key], args);
        }

        private static readonly Dictionary<string, string> PorukeEngleski = new Dictionary<string, string>
        {
            { "Autor sa tim brojem licne karte vec postoji.", "An author with that ID card number already exists." },
            { "Autor nije pronadjen.", "The author was not found." },
            { "Drugi autor vec ima taj broj licne karte.", "Another author already has that ID card number." },
            { "Knjiga nije pronadjena.", "The book was not found." },
            { "Autor vec ima tu knjigu.", "The author already has that book." },
            { "Autor nema tu knjigu.", "The author does not have that book." },
            { "Ime i prezime su obavezni.", "First name and last name are required." },
            { "Broj licne karte je obavezan.", "The ID card number is required." },
            { "E-mail adresa nije ispravna.", "The e-mail address is not valid." },
            { "Godine iskustva ne mogu biti negativne.", "Years of experience cannot be negative." },
            { "Datum rodjenja ne moze biti u buducnosti.", "The date of birth cannot be in the future." },
            { "Šifra izdavača je obavezna.", "The publisher code is required." },
            { "Naziv izdavača je obavezan.", "The publisher name is required." },
            { "Izdavač sa tom šifrom već postoji.", "A publisher with that code already exists." },
            { "Izdavač nije pronađen.", "The publisher was not found." },
            { "Drugi izdavač već ima tu šifru.", "Another publisher already has that code." },
            { "Autor nije izdavao knjige kod ovog izdavača.", "The author has not published books with this publisher." },
            { "Autor mora imati najmanje 5 godina iskustva da bi postao šef izdavača.", "The author must have at least 5 years of experience to become the publisher head." },
            { "Taj autor je već šef ovog izdavača.", "That author is already the head of this publisher." },
            { "Knjiga sa tim ISBN brojem vec postoji.", "A book with that ISBN already exists." },
            { "Druga knjiga vec ima taj ISBN broj.", "Another book already has that ISBN." },
            { "ISBN je obavezan.", "The ISBN is required." },
            { "Naziv knjige je obavezan.", "The book title is required." },
            { "Zanr je obavezan.", "The genre is required." },
            { "Godina izdanja mora biti pozitivna.", "The year of publication must be positive." },
            { "Cena ne moze biti negativna.", "The price cannot be negative." },
            { "Broj strana mora biti veci od nule.", "The number of pages must be greater than zero." },
            { "Posetilac sa tim brojem članske karte već postoji.", "A visitor with that membership card number already exists." },
            { "Drugi posetilac već ima taj broj članske karte.", "Another visitor already has that membership card number." },
            { "Posetilac ne postoji.", "The visitor does not exist." },
            { "Knjiga ne postoji.", "The book does not exist." },
            { "Knjiga je već na listi želja.", "The book is already on the wishlist." },
            { "Posetilac je već kupio ovu knjigu.", "The visitor has already bought this book." },
            { "Kupovina ne postoji.", "The purchase does not exist." },
            { "Kupovina nije mogla biti poništena.", "The purchase could not be cancelled." },
            { "Broj članske karte je obavezan.", "The membership card number is required." },
            { "Godina članstva mora biti veća od nule.", "The membership year must be greater than zero." },
            { "Datum rođenja ne može biti u budućnosti.", "The date of birth cannot be in the future." },
        };

        // Servisi (Core) vracaju poruke greske na srpskom. Ovdje ih prevodimo tek pri prikazu,
        // pa Core i ConsoleClient ostaju nepromijenjeni. Nepoznata poruka se prikazuje kakva jeste.
        public static string Prevedi(string? poruka)
        {
            if (poruka == null)
                return "";

            if (Instance.CurrentCulture.TwoLetterISOLanguageName == "en"
                && PorukeEngleski.TryGetValue(poruka, out string? engleski))
                return engleski;

            return poruka;
        }
    }

    // {ns:Loc Kljuc} u XAML-u: veza (Binding) na TranslationSource, pa se tekst sam promijeni kad se promijeni jezik
    public class LocExtension : Binding
    {
        public LocExtension(string name) : base("[" + name + "]")
        {
            Mode = BindingMode.OneWay;
            Source = TranslationSource.Instance;
        }
    }
}