using System.Collections.ObjectModel;
using System.Windows;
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

            Title = "Posetioci autora: " + autor.Ime + " " + autor.Prezime;

            DataContext = this;
            Osvjezi("");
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