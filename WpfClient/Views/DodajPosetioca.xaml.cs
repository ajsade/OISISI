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
                Title = "Izmjena posetioca";
            }

            DataContext = this;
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
                MessageBox.Show(greska, "Greska",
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