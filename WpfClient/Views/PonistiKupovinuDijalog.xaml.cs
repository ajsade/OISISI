using System.Windows;

namespace WpfClient.Views
{
    // Mali modalni dijalog (slika 9): pita da li je korisnik siguran da zeli da ponisti kupovinu.
    // Odustani (IsCancel) zatvara prozor bez rezultata, a Potvrdi vraca DialogResult = true.
    public partial class PonistiKupovinuDijalog : Window
    {
        public PonistiKupovinuDijalog()
        {
            InitializeComponent();
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}