using System.Windows;

namespace WpfClient.Views
{
    // Mali modalni dijalog (slika 9): pita da li je korisnik siguran da zeli da ponisti kupovinu.
    // Odustani (IsCancel) zatvara prozor bez rezultata, a Potvrdi vraca DialogResult = true.
    public partial class PonistiKupovinuDijalog : Window
    {
        // naslov i poruka imaju podrazumijevani tekst za kupovinu; isti dijalog se koristi
        // i za potvrdu uklanjanja knjige sa autora (spec 8.23), pa se tekst moze zadati
        public PonistiKupovinuDijalog(
            string naslov = "Poništi kupovinu",
            string poruka = "Da li ste sigurni da želite da poništite kupovinu?")
        {
            InitializeComponent();

            Title = naslov;
            PorukaTextBlock.Text = poruka;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}