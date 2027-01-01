using static WpfClient.Localization.TranslationSource;
using System.Windows;
using System.Windows.Controls;
using Core.Models;
using WpfClient.Controllers;
using WpfClient.DTO;

namespace WpfClient.Views
{
    // Po uzoru na AddVehicle.xaml.cs iz ValidationExample, vezbe 8, a po izgledu uskladjeno sa DodajAutora.xaml.cs.
    // Isti prozor sluzi za dodavanje i za izmjenu knjige.
    public partial class DodajKnjigu : Window
    {
        public KnjigaDTO Knjiga { get; set; } = new KnjigaDTO();

        // izdavaci za padajucu listu
        public List<Izdavac> Izdavaci { get; }

        private readonly List<Autor> _autori;

        private readonly KnjigaController _controller;

        private readonly bool _izmena;

        public DodajKnjigu(KnjigaController controller,
                           Core.Models.Knjiga? knjiga = null)
        {
            InitializeComponent();

            _controller = controller;
            _izmena = knjiga != null;

            Izdavaci = controller.GetAllIzdavaci();
            _autori = controller.GetAllAutori();

            if (knjiga != null)
            {
                Knjiga = new KnjigaDTO(knjiga);
                Title = T("Naslov_IzmjenaKnjige");
            }

            DataContext = this;

            // lista autora (vise njih moze biti izabrano)
            AutoriListBox.ItemsSource = _autori;

            // kod izmjene unaprijed oznaci autore koje knjiga vec ima
            foreach (Autor autor in _autori)
            {
                if (Knjiga.AutorIds.Contains(autor.Id))
                {
                    AutoriListBox.SelectedItems.Add(autor);
                }
            }

            OsvjeziPorukuOAutorima();
        }

        // ListBox ne moze da se veze (binding) na vise izabranih stavki, pa izbor prepisujemo u DTO ovdje
        private void AutoriListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Knjiga.AutorIds = AutoriListBox.SelectedItems
                .Cast<Autor>()
                .Select(a => a.Id)
                .ToList();

            OsvjeziPorukuOAutorima();
        }

        private void OsvjeziPorukuOAutorima()
        {
            AutoriGreskaTextBlock.Text = Knjiga["AutorIds"];
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!Knjiga.IsValid)
                return;

            string? greska;

            if (_izmena)
                greska = _controller.Update(Knjiga.ToKnjiga(), Knjiga.IzdavacId, Knjiga.AutorIds);
            else
                greska = _controller.Add(Knjiga.ToKnjiga(), Knjiga.IzdavacId, Knjiga.AutorIds);

            if (greska != null)
            {
                MessageBox.Show(Prevedi(greska), T("Naslov_Greska"),
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            DialogResult = true;
        }
    }
}