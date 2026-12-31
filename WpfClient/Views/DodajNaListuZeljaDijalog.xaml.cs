using System.Windows;
using System.Windows.Controls;
using WpfClient.DTO;

namespace WpfClient.Views
{
    // Dijalog sa slike 11: spisak knjiga koje posetilac moze da stavi na listu zelja.
    // Izbor knjige i klik na "Dodaj" vraca DialogResult = true, a izabrana knjiga je u IzabranaKnjiga.
    public partial class DodajNaListuZeljaDijalog : Window
    {
        public List<ZeljaDTO> Knjige { get; }

        public ZeljaDTO? IzabranaKnjiga { get; private set; }

        public DodajNaListuZeljaDijalog(List<ZeljaDTO> knjige)
        {
            InitializeComponent();

            Knjige = knjige;
            DataContext = this;
        }

        // "Dodaj" je ukljuceno samo dok je neka knjiga izabrana
        private void Lista_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DodajButton.IsEnabled = KnjigeLista.SelectedItem != null;
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            IzabranaKnjiga = KnjigeLista.SelectedItem as ZeljaDTO;

            if (IzabranaKnjiga == null)
                return;

            DialogResult = true;
        }
    }
}