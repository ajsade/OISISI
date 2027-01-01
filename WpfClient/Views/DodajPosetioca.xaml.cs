using static WpfClient.Localization.TranslationSource;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Core.Models;
using WpfClient.Controllers;
using WpfClient.DTO;

namespace WpfClient.Views
{
    // Po uzoru na AddVehicle.xaml.cs iz ValidationExample, vezbe 8, a po izgledu uskladjeno sa DodajAutora.xaml.cs.
    // Isti prozor sluzi za dodavanje i za izmjenu posetioca.
    public partial class DodajPosetioca : Window
    {
        public PosetilacDTO Posetilac { get; set; } = new PosetilacDTO();

        // vrijednosti za padajucu listu statusa (Redovan, Vip)
        public Array StatusiPosetioca { get; } = Enum.GetValues(typeof(StatusPosetioca));

        // kupovine posetioca za tab "Kupljene" (tabela je vezana na ovu listu preko Binding-a)
        public ObservableCollection<KupovinaDTO> Kupljene { get; } = new ObservableCollection<KupovinaDTO>();

        // knjige na listi zelja posetioca za tab "Zelje" (tabela je vezana na ovu listu preko Binding-a)
        public ObservableCollection<ZeljaDTO> Zelje { get; } = new ObservableCollection<ZeljaDTO>();

        // pravi posetilac iz Core-a (null pri dodavanju), iz njega citamo kupovine
        private readonly Core.Models.Posetilac? _posetilacModel;

        private readonly PosetilacController _controller;

        private readonly bool _izmena;

        public DodajPosetioca(PosetilacController controller,
                              Core.Models.Posetilac? posetilac = null)
        {
            InitializeComponent();

            _controller = controller;
            _izmena = posetilac != null;

            // tabovi Kupljene i Zelje postoje samo pri izmjeni (slika 6),
            // a pri dodavanju se prikazuje samo forma (slika 5)
            if (!_izmena)
            {
                KupljeneTab.Visibility = Visibility.Collapsed;
                ZeljeTab.Visibility = Visibility.Collapsed;
            }

            if (posetilac != null)
            {
                Posetilac = new PosetilacDTO(posetilac);
                Title = T("Naslov_IzmjenaPosetioca");
                _posetilacModel = posetilac;
                OsvjeziKupljene();
                OsvjeziZelje();
            }

            DataContext = this;
        }

        // Puni tabelu "Kupljene" iz kupovina posetioca i racuna prosjecnu ocjenu i potrosnju
        private void OsvjeziKupljene()
        {
            Kupljene.Clear();

            if (_posetilacModel == null)
                return;

            foreach (Kupovina kupovina in _posetilacModel.Kupovine)
                Kupljene.Add(new KupovinaDTO(kupovina));

            if (Kupljene.Count == 0)
            {
                ProsecnaOcenaTextBlock.Text = F("Txt_ProsecnaOcena", "-");
                PotrosenoTextBlock.Text = F("Txt_Potroseno", "0");
                return;
            }

            double prosek = Kupljene.Average(k => k.Ocena);
            decimal ukupno = Kupljene.Sum(k => k.Cena);

            ProsecnaOcenaTextBlock.Text =
                F("Txt_ProsecnaOcena", prosek.ToString("0.0", CultureInfo.InvariantCulture));
            PotrosenoTextBlock.Text =
                F("Txt_Potroseno", ukupno.ToString("0.##", CultureInfo.InvariantCulture));
        }

        // Puni tabelu "Zelje" knjigama sa liste zelja posetioca
        private void OsvjeziZelje()
        {
            Zelje.Clear();

            if (_posetilacModel == null)
                return;

            foreach (Knjiga knjiga in _posetilacModel.ListaZelja)
                Zelje.Add(new ZeljaDTO(knjiga));
        }

        // Dugme "Dodaj" u tabu Zelje (spec 8.16)
        private void DodajZelju_Click(object sender, RoutedEventArgs e)
        {
            if (_posetilacModel == null)
                return;

            // samo knjige koje posetilac nije kupio i nema vec na listi zelja
            List<ZeljaDTO> dostupne = _controller.DostupneZaListuZelja(_posetilacModel.Id)
                .Select(k => new ZeljaDTO(k))
                .ToList();

            if (dostupne.Count == 0)
            {
                MessageBox.Show(T("Msg_NemaKnjigaZelje"),
                    T("Naslov_DodavanjeKnjige"), MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            DodajNaListuZeljaDijalog dijalog = new DodajNaListuZeljaDijalog(dostupne);
            dijalog.Owner = this;

            if (dijalog.ShowDialog() != true || dijalog.IzabranaKnjiga == null)
                return;

            string? greska = _controller.DodajNaListuZelja(_posetilacModel.Id, dijalog.IzabranaKnjiga.Id);

            if (greska != null)
            {
                MessageBox.Show(Prevedi(greska), T("Naslov_Greska"),
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            OsvjeziZelje();
        }

        // Dugme "Ponisti kupovinu" (spec 8.14)
        private void PonistiKupovinu_Click(object sender, RoutedEventArgs e)
        {
            if (_posetilacModel == null)
                return;

            if (KupljeneGrid.SelectedItem is not KupovinaDTO izabrana)
            {
                MessageBox.Show(T("Msg_IzaberiKupovinu"),
                    T("Naslov_PonistiKupovinu"), MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // modalni dijalog za potvrdu, centriran u odnosu na ovaj prozor
            PonistiKupovinuDijalog dijalog = new PonistiKupovinuDijalog();
            dijalog.Owner = this;

            if (dijalog.ShowDialog() != true)
                return;

            string? greska = _controller.PonistiKupovinu(_posetilacModel.Id, izabrana.Id);

            if (greska != null)
            {
                MessageBox.Show(Prevedi(greska), T("Naslov_Greska"),
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // kupovina je nestala iz modela, pa tabelu i zbir punimo iznova;
            // ponistena knjiga je presla na listu zelja, pa osvjezavamo i tabelu "Zelje"
            OsvjeziKupljene();
            OsvjeziZelje();
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!Posetilac.IsValid)
                return;

            string? greska;

            if (_izmena)
                greska = _controller.Update(Posetilac.ToPosetilac());
            else
                greska = _controller.Add(Posetilac.ToPosetilac());

            if (greska != null)
            {
                MessageBox.Show(Prevedi(greska), T("Naslov_Greska"),
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            DialogResult = true;
        }

        // ako se u polje za datum ukuca nesto sto nije datum, DTO dobije "prazan datum" pa se prikaze greska
        private void Datum_DateValidationError(
            object sender, DatePickerDateValidationErrorEventArgs e)
        {
            e.ThrowException = false;
            Posetilac.DatumRodjenja = null;
        }
    }
}