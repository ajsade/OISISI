using static WpfClient.Localization.TranslationSource;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfClient.Controllers;
using WpfClient.DTO;

namespace WpfClient.Views
{
    // Po uzoru na AddVehicle.xaml.cs iz ValidationExample, vezbe 8.
    public partial class DodajAutora : Window
    {
        public AutorDTO Autor { get; set; } = new AutorDTO();

        // knjige autora za tab "Knjige" (tabela je vezana na ovu listu preko Binding-a)
        public ObservableCollection<KnjigaAutoraDTO> Knjige { get; } = new ObservableCollection<KnjigaAutoraDTO>();

        // pravi autor iz Core-a (null pri dodavanju), iz njega citamo knjige
        private readonly Core.Models.Autor? _autorModel;

        private readonly AutorController _controller;

        private readonly bool _izmena;

        public DodajAutora(AutorController controller,
                   Core.Models.Autor? autor = null)
        {
            InitializeComponent();

            _controller = controller;
            _izmena = autor != null;

            // tab Knjige postoji samo pri izmjeni (slika 16); pri dodavanju se prikazuje samo forma
            if (!_izmena)
                KnjigeTab.Visibility = Visibility.Collapsed;

            if (autor != null)
            {
                Autor = new AutorDTO(autor);
                Title = T("Naslov_IzmenaAutora");
                _autorModel = autor;
                OsvjeziKnjige();
            }

            DataContext = this;
        }

        // Puni tabelu "Knjige" knjigama koje je autor napisao (spec 8.21)
        private void OsvjeziKnjige()
        {
            Knjige.Clear();

            if (_autorModel == null)
                return;

            foreach (Core.Models.Knjiga knjiga in _autorModel.Knjige)
                Knjige.Add(new KnjigaAutoraDTO(knjiga));
        }

        // Dugme "Dodaj knjigu" (spec 8.22)
        private void DodajKnjigu_Click(object sender, RoutedEventArgs e)
        {
            if (_autorModel == null)
                return;

            // samo knjige koje autor jos nema
            List<ZeljaDTO> dostupne = _controller.DostupneKnjige(_autorModel.Id)
                .Select(k => new ZeljaDTO(k))
                .ToList();

            if (dostupne.Count == 0)
            {
                MessageBox.Show(T("Msg_NemaKnjigaAutor"),
                    T("Naslov_DodavanjeKnjige"), MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // isti dijalog kao za listu zelja, samo sa dugmetom "Potvrdi"
            DodajNaListuZeljaDijalog dijalog = new DodajNaListuZeljaDijalog(dostupne, T("Btn_Potvrdi"));
            dijalog.Owner = this;

            if (dijalog.ShowDialog() != true || dijalog.IzabranaKnjiga == null)
                return;

            string? greska = _controller.DodajKnjigu(_autorModel.Id, dijalog.IzabranaKnjiga.Id);

            if (greska != null)
            {
                MessageBox.Show(Prevedi(greska), T("Naslov_Greska"),
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            OsvjeziKnjige();
        }

        // Dugme "Ukloni knjigu" (spec 8.23)
        private void UkloniKnjigu_Click(object sender, RoutedEventArgs e)
        {
            if (_autorModel == null)
                return;

            if (KnjigeGrid.SelectedItem is not KnjigaAutoraDTO izabrana)
            {
                MessageBox.Show(T("Msg_IzaberiKnjiguUkloni"),
                    T("Naslov_UkloniKnjigu"), MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // dijalog za potvrdu (slika 18), centriran u odnosu na ovaj prozor
            PonistiKupovinuDijalog dijalog = new PonistiKupovinuDijalog(
                T("Naslov_UklanjanjeKnjige"), T("Msg_UkloniKnjigu"));
            dijalog.Owner = this;

            if (dijalog.ShowDialog() != true)
                return;

            string? greska = _controller.UkloniKnjigu(_autorModel.Id, izabrana.Id);

            if (greska != null)
            {
                MessageBox.Show(Prevedi(greska), T("Naslov_Greska"),
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            OsvjeziKnjige();
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!Autor.IsValid)
                return;

            string? greska;

            if (_izmena)
                greska = _controller.Update(Autor.ToAutor());
            else
                greska = _controller.Add(Autor.ToAutor());

            if (greska != null)
            {
                MessageBox.Show(Prevedi(greska), T("Naslov_Greska"),
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            DialogResult = true;
        }

        private void Datum_DateValidationError(
            object sender, DatePickerDateValidationErrorEventArgs e)
        {
            e.ThrowException = false;
            Autor.DatumRodjenja = null;
        }
    }
}