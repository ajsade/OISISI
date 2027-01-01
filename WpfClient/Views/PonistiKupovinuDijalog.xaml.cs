using static WpfClient.Localization.TranslationSource;
using System.Windows;

namespace WpfClient.Views
{
    // Mali modalni dijalog (slika 9): pita da li je korisnik siguran da zeli da ponisti kupovinu.
    // Odustani (IsCancel) zatvara prozor bez rezultata, a Potvrdi vraca DialogResult = true.
    public partial class PonistiKupovinuDijalog : Window
    {
        // naslov i poruka imaju podrazumijevani tekst za kupovinu; isti dijalog se koristi
        // i za potvrdu uklanjanja knjige sa autora (spec 8.23), pa se tekst moze zadati
        public PonistiKupovinuDijalog(string? naslov = null, string? poruka = null)
        {
            InitializeComponent();

            // null znaci "podrazumijevani tekst" (za ponistavanje kupovine), na trenutnom jeziku
            Title = naslov ?? T("Naslov_PonistiKupovinu");
            PorukaTextBlock.Text = poruka ?? T("Msg_PonistiKupovinu");
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}