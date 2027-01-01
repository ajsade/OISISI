using static WpfClient.Localization.TranslationSource;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Core.Models;
using Core.Observer;
using WpfClient.Controllers;
using WpfClient.DTO;

namespace WpfClient.Views
{
    // Po uzoru na MainWindow.xaml.cs iz MVCExample, vjezbe 7.
    // Prozor je Observer: kad se izdavac promijeni (npr. novi sef), DAO pozove Update() i tabele se ponovo napune.
    public partial class IzdavaciView : UserControl, IObserver
    {
        public ObservableCollection<IzdavacDTO> Izdavaci { get; set; }
            = new ObservableCollection<IzdavacDTO>();

        // autori izabranog izdavaca (donja tabela)
        public ObservableCollection<IzdavacAutorDTO> Autori { get; set; }
            = new ObservableCollection<IzdavacAutorDTO>();

        private IzdavacController? _controller;

        public IzdavaciView()
        {
            InitializeComponent();
            DataContext = this;

            // kad se prozor zatvori, odjavimo se sa Subject-a
            Unloaded += (s, e) => _controller?.Unsubscribe(this);
        }

        public void PostaviKontroler(IzdavacController controller)
        {
            _controller?.Unsubscribe(this);
            _controller = controller;
            _controller.Subscribe(this);
            Update();
        }

        // poziva je Subject (preko DAO-a) svaki put kad se izdavac promijeni
        public void Update()
        {
            if (_controller == null)
                return;

            // pamtimo izabranog izdavaca da izbor ostane i poslije osvjezavanja
            int? izabraniId = (IzdavaciGrid.SelectedItem as IzdavacDTO)?.Id;

            Izdavaci.Clear();

            foreach (Izdavac izdavac in _controller.GetAll())
            {
                Izdavaci.Add(new IzdavacDTO(izdavac));
            }

            if (izabraniId != null)
                IzdavaciGrid.SelectedItem = Izdavaci.FirstOrDefault(i => i.Id == izabraniId);

            OsvjeziAutore();
        }

        private void IzdavaciGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            OsvjeziAutore();
        }

        // Donja tabela: autori koji su izdavali knjige kod izabranog izdavaca
        private void OsvjeziAutore()
        {
            Autori.Clear();

            if (_controller == null || IzdavaciGrid.SelectedItem is not IzdavacDTO izabran)
                return;

            foreach (Autor autor in _controller.AutoriIzdavaca(izabran.Id))
            {
                Autori.Add(new IzdavacAutorDTO(autor));
            }
        }

        // Dugme "Postavi za sefa izdavaca" (spec 8.26)
        private void PostaviSefa_Click(object sender, RoutedEventArgs e)
        {
            if (_controller == null)
                return;

            if (IzdavaciGrid.SelectedItem is not IzdavacDTO izdavac)
            {
                MessageBox.Show(T("Msg_IzaberiIzdavaca"), T("Naslov_PostavljanjeSefa"),
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (AutoriGrid.SelectedItem is not IzdavacAutorDTO autor)
            {
                MessageBox.Show(T("Msg_IzaberiAutoraSef"), T("Naslov_PostavljanjeSefa"),
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // ako autor ne ispunjava uslov (5 godina iskustva), servis vrati poruku i sef se ne postavlja
            string? greska = _controller.PostaviSefa(izdavac.Id, autor.Id);

            if (greska != null)
            {
                MessageBox.Show(Prevedi(greska), T("Naslov_Greska"),
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }

            // pri uspjehu se tabela osvjezi sama preko Observer-a (Update)
        }
    }
}