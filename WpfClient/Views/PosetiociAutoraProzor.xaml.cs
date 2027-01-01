using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using WpfClient.Localization;
using Core.Models;
using WpfClient.Controllers;
using WpfClient.DTO;

namespace WpfClient.Views
{
    // Prozor iz specifikacije 8.27: posetioci koji na listi zelja imaju bar jednu knjigu izabranog autora.
    // Svaki posetilac je u tabeli jednom, a pretraga radi samo medju prikazanim posetiocima.
    public partial class PosetiociAutoraProzor : Window
    {
        public ObservableCollection<PosetilacDTO> Posetioci { get; } = new ObservableCollection<PosetilacDTO>();

        private readonly PosetilacController _controller;
        private readonly Autor _autor;

        public PosetiociAutoraProzor(PosetilacController controller, Autor autor)
        {
            InitializeComponent();

            _controller = controller;
            _autor = autor;

            OsvjeziNaslov();

            // prozor je nemodalan, pa se naslov mijenja i kad se promijeni jezik
            PropertyChangedEventHandler promjenaJezika = (s, e) => OsvjeziNaslov();
            TranslationSource.Instance.PropertyChanged += promjenaJezika;
            Closed += (s, e) => TranslationSource.Instance.PropertyChanged -= promjenaJezika;

            DataContext = this;
            Osvjezi("");
        }

        private void OsvjeziNaslov()
        {
            Title = TranslationSource.F("Txt_PosetiociAutora", _autor.Ime, _autor.Prezime);
        }

        // Puni tabelu posetiocima koji zadovoljavaju kriterijum (i upit pretrage)
        private void Osvjezi(string upit)
        {
            Posetioci.Clear();

            foreach (Posetilac posetilac in _controller.PosetiociSaKnjigamaAutora(_autor.Id, upit))
            {
                Posetioci.Add(new PosetilacDTO(posetilac));
            }
        }

        private void Pretrazi_Click(object sender, RoutedEventArgs e)
        {
            Osvjezi(PretragaTextBox.Text);
        }
    }
}