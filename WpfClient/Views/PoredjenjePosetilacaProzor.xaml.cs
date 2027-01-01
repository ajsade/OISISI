using static WpfClient.Localization.TranslationSource;
using System.Collections.ObjectModel;
using System.Windows;
using Core.Models;
using WpfClient.Controllers;
using WpfClient.DTO;

namespace WpfClient.Views
{
    // Prozor iz specifikacije 8.29: referent bira prvu i drugu knjigu, pa dobija dvije grupe posetilaca:
    //   1) obje knjige su na listi zelja,
    //   2) kupili su prvu knjigu, a nisu drugu.
    // Pretraga radi medju prikazanim posetiocima u obje tabele.
    public partial class PoredjenjePosetilacaProzor : Window
    {
        public ObservableCollection<PosetilacDTO> ObjeNaListi { get; } = new ObservableCollection<PosetilacDTO>();
        public ObservableCollection<PosetilacDTO> KupiliPrvu { get; } = new ObservableCollection<PosetilacDTO>();

        private readonly PoredjenjeController _controller;

        // izabrane knjige (postavi ih dugme "Prikazi"); -1 dok nista nije prikazano
        private int _prvaId = -1;
        private int _drugaId = -1;

        public PoredjenjePosetilacaProzor(PoredjenjeController controller, KnjigaController knjigaController)
        {
            InitializeComponent();

            _controller = controller;

            // obje padajuce liste nude sve knjige ("ISBN  Naziv")
            List<ZeljaDTO> knjige = knjigaController.GetAll().Select(k => new ZeljaDTO(k)).ToList();
            PrvaCombo.ItemsSource = knjige;
            DrugaCombo.ItemsSource = knjige.ToList();

            DataContext = this;
        }

        // Dugme "Prikazi": provjeri izbor knjiga pa napuni obje tabele
        private void Prikazi_Click(object sender, RoutedEventArgs e)
        {
            if (PrvaCombo.SelectedItem is not ZeljaDTO prva || DrugaCombo.SelectedItem is not ZeljaDTO druga)
            {
                MessageBox.Show(T("Msg_IzaberiDveKnjige"), T("Naslov_Poredjenje"),
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // knjige moraju biti razlicite
            if (prva.Id == druga.Id)
            {
                MessageBox.Show(T("Msg_RazliciteKnjige"), T("Naslov_Poredjenje"),
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _prvaId = prva.Id;
            _drugaId = druga.Id;

            Osvjezi(PretragaTextBox.Text);
        }

        private void Pretrazi_Click(object sender, RoutedEventArgs e)
        {
            if (_prvaId < 0)
            {
                MessageBox.Show(T("Msg_PrvoPrikazi"), T("Naslov_Poredjenje"),
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            Osvjezi(PretragaTextBox.Text);
        }

        // Puni obje tabele posetiocima koji zadovoljavaju uslov (i upit pretrage)
        private void Osvjezi(string upit)
        {
            ObjeNaListi.Clear();
            foreach (Posetilac p in _controller.ObjeNaListiZelja(_prvaId, _drugaId, upit))
                ObjeNaListi.Add(new PosetilacDTO(p));

            KupiliPrvu.Clear();
            foreach (Posetilac p in _controller.KupiliPrvuNeDrugu(_prvaId, _drugaId, upit))
                KupiliPrvu.Add(new PosetilacDTO(p));
        }
    }
}