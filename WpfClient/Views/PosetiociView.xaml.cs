using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Core.Models;
using Core.Observer;
using WpfClient.Controllers;
using WpfClient.Localization;
using WpfClient.DTO;

namespace WpfClient.Views
{
    // Po uzoru na MainWindow.xaml.cs iz MVCExample, vezbe 7, a po izgledu uskladjeno sa AutoriView.xaml.cs.
    // Prozor je Observer: kad se lista posetilaca promijeni, DAO pozove Update() i tabela se ponovo napuni.
    // Prikaz je uvijek: pretraga -> sortiranje -> jedna stranica (do 16 posetilaca).
    public partial class PosetiociView : UserControl, IObserver
    {
        private const int VelicinaStrane = 16;

        public ObservableCollection<PosetilacDTO> Posetioci { get; set; }
            = new ObservableCollection<PosetilacDTO>();

        public PosetilacDTO? IzabraniPosetilac { get; set; }

        private PosetilacController? _controller;

        // trenutno stanje prikaza; Update() ga primjenjuje pri svakom osvjezavanju
        private string _upit = "";           // upit pretrage (prazan = prikazi sve)
        private string? _sortKolona;          // po kojoj koloni se sortira (null = bez sortiranja)
        private bool _rastuce = true;         // smjer sortiranja
        private int _strana = 1;              // trenutna stranica
        private int _ukupnoStrana = 1;        // ukupan broj stranica

        public PosetiociView()
        {
            InitializeComponent();

            // kad se promijeni jezik, "Strana x / y" se ispisuje iznova
            TranslationSource.Instance.PropertyChanged += (s, e) => OsvjeziTekstStrane();
            DataContext = this;
        }

        public void PostaviKontroler(PosetilacController controller)
        {
            _controller?.Unsubscribe(this);
            _controller = controller;
            _controller.Subscribe(this);
            Update();
        }

        // Poziva je glavni prozor kad se klikne dugme za pretragu (ili Ctrl+F / Enter)
        public void Pretrazi(string upit)
        {
            _upit = upit;
            _strana = 1;   // nova pretraga uvijek pocinje od prve stranice
            Update();
        }

        // Klik na zaglavlje kolone: prvi klik sortira rastuce, ponovni klik mijenja smjer
        private void PosetiociDataGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;   // sortiramo sami (u servisu), da radi zajedno sa pretragom i stranicama

            string kolona = e.Column.SortMemberPath;
            if (string.IsNullOrEmpty(kolona))
                return;

            if (_sortKolona == kolona)
                _rastuce = !_rastuce;
            else
            {
                _sortKolona = kolona;
                _rastuce = true;
            }

            _strana = 1;
            Update();
        }

        private void Prethodna_Click(object sender, RoutedEventArgs e)
        {
            _strana--;
            Update();
        }

        private void Sledeca_Click(object sender, RoutedEventArgs e)
        {
            _strana++;
            Update();
        }

        // poziva je Subject (preko DAO-a) svaki put kad se posetioci promijene
        public void Update()
        {
            if (_controller == null)
                return;

            var (stavke, strana, ukupnoStrana) =
                _controller.PrikaziStranicu(_upit, _sortKolona, _rastuce, _strana, VelicinaStrane);

            Posetioci.Clear();

            foreach (Posetilac posetilac in stavke)
            {
                Posetioci.Add(new PosetilacDTO(posetilac));
            }

            _strana = strana;
            _ukupnoStrana = ukupnoStrana;
            OsvjeziTekstStrane();
            PrethodnaButton.IsEnabled = strana > 1;
            SledecaButton.IsEnabled = strana < ukupnoStrana;

            OsvjeziStrelice();
        }

        // tekst "Strana x / y" na trenutnom jeziku
        private void OsvjeziTekstStrane()
        {
            StranaTextBlock.Text = TranslationSource.F("Txt_Strana", _strana, _ukupnoStrana);
        }

        // strelica u zaglavlju kolone po kojoj je sortirano (gore = rastuce, dole = opadajuce)
        private void OsvjeziStrelice()
        {
            foreach (DataGridColumn kolona in PosetiociDataGrid.Columns)
            {
                if (kolona.SortMemberPath == _sortKolona && _sortKolona != null)
                    kolona.SortDirection = _rastuce
                        ? ListSortDirection.Ascending
                        : ListSortDirection.Descending;
                else
                    kolona.SortDirection = null;
            }
        }
    }
}