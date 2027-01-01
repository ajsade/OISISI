using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Core.DAO;
using Core.Services;
using WpfClient.Controllers;
using WpfClient.Views;
using WpfClient.DTO;

namespace WpfClient
{
    public partial class MainWindow : Window
    {
        // tajmer koji svake sekunde osvjezi sat u status baru
        private readonly DispatcherTimer _sat = new DispatcherTimer();

        private readonly AutorDao _autorDao = new AutorDao();
        private readonly KnjigaDao _knjigaDao = new KnjigaDao();
        private readonly IzdavacDao _izdavacDao = new IzdavacDao();
        private readonly PosetilacDao _posetilacDao = new PosetilacDao();
        private readonly KupovinaDao _kupovinaDao = new KupovinaDao();

        private readonly AutorController _autorController;
        private readonly IzdavacController _izdavacController;
        private readonly KnjigaController _knjigaController;
        private readonly PosetilacController _posetilacController;
        private readonly PoredjenjeController _poredjenjeController;
        public MainWindow()
        {
            InitializeComponent();

            // Povezivanje ucitanih entiteta po uzoru na ConsoleClient.
            Povezivac.PoveziSve(
                _autorDao.GetAll(),
                _knjigaDao.GetAll(),
                _izdavacDao.GetAll(),
                _posetilacDao.GetAll(),
                _kupovinaDao.GetAll());

            _izdavacController = new IzdavacController(_izdavacDao);
            _autorController = new AutorController(_autorDao, _izdavacDao, _knjigaDao);
            AutoriPanel.PostaviKontroler(_autorController);

            _knjigaController = new KnjigaController(_knjigaDao, _izdavacDao, _autorDao, _kupovinaDao);
            KnjigePanel.PostaviKontroler(_knjigaController);

            _posetilacController = new PosetilacController(_posetilacDao, _knjigaDao, _kupovinaDao);
            PosetiociPanel.PostaviKontroler(_posetilacController);

            _poredjenjeController = new PoredjenjeController(_posetilacDao, _knjigaDao, _kupovinaDao);

            // prozor zauzima 3/4 sirine i visine ekrana (centriranje je u XAML-u)
            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;

            _sat.Interval = TimeSpan.FromSeconds(1);
            _sat.Tick += (s, e) => OsvjeziDatumIVrijeme();
            _sat.Start();

            OsvjeziDatumIVrijeme();
            OsvjeziNazivTaba();
            Loaded += (s, e) => OsvjeziNazivTaba();
        }

        // ---------- status bar ----------

        private void OsvjeziDatumIVrijeme()
        {
            DateTime sada = DateTime.Now;
            DatumTextBlock.Text = sada.ToString("dd.MM.yyyy.");
            VrijemeTextBlock.Text = sada.ToString("HH:mm:ss");
        }

        private void OsvjeziNazivTaba()
        {
            if (TabTextBlock == null)
            {
                return; // SelectionChanged se moze pozvati prije nego sto je prozor sklopljen
            }

            if (GlavniTabControl.SelectedItem is TabItem tab)
            {
                TabTextBlock.Text = tab.Header?.ToString() ?? "";
            }
        }

        private void GlavniTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // ovaj dogadjaj stize i iz kontrola unutar taba, pa gledamo samo izbor taba
            if (e.Source == GlavniTabControl)
            {
                OsvjeziNazivTaba();
            }
        }

        // ---------- File ----------

        private void Novi_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (GlavniTabControl.SelectedItem == AutoriTab)
            {
                DodajAutora dijalog = new DodajAutora(_autorController);
                dijalog.Owner = this;
                dijalog.ShowDialog();
            }
            else if (GlavniTabControl.SelectedItem == PosetiociTab)
            {
                DodajPosetioca dijalog = new DodajPosetioca(_posetilacController);
                dijalog.Owner = this;
                dijalog.ShowDialog();
            }
            else if (GlavniTabControl.SelectedItem == KnjigeTab)
            {
                DodajKnjigu dijalog = new DodajKnjigu(_knjigaController);
                dijalog.Owner = this;
                dijalog.ShowDialog();
            }
        }

        private void Sacuvaj_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            _autorDao.Save();
            _knjigaDao.Save();
            _izdavacDao.Save();
            _posetilacDao.Save();
            _kupovinaDao.Save();

            MessageBox.Show("Podaci su sačuvani.", "Save",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OtvoriPosetioce_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            GlavniTabControl.SelectedItem = PosetiociTab;
        }

        private void OtvoriKnjige_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            GlavniTabControl.SelectedItem = KnjigeTab;
        }

        private void OtvoriAutore_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            GlavniTabControl.SelectedItem = AutoriTab;
        }

        // File -> Open -> Izdavaci (Ctrl+4): otvara poseban prozor za izdavace.
        private void OtvoriIzdavace_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            // novi prozor, a unutar njega prikaz izdavaca i autora izabranog izdavaca (spec 8.26)
            IzdavaciView pregled = new IzdavaciView();
            pregled.PostaviKontroler(_izdavacController);

            Window prozor = new Window
            {
                Title = "Izdavači",
                Content = pregled,
                Owner = this,                                          // pripada glavnom prozoru
                Width = 600,
                Height = 500,
                WindowStartupLocation = WindowStartupLocation.CenterOwner // centriran u odnosu na glavni
            };

            prozor.Show();
        }

        private void Zatvori_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            Close();
        }

        // ---------- Edit ----------

        private void Izmijeni_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (GlavniTabControl.SelectedItem == AutoriTab)
            {
                if (AutoriPanel.IzabraniAutor == null)
                {
                    MessageBox.Show("Izaberite autora za izmenu.");
                    return;
                }

                var autor = _autorController.GetById(
                    AutoriPanel.IzabraniAutor.Id);

                if (autor == null)
                    return;

                DodajAutora dijalog = new DodajAutora(_autorController, autor);
                dijalog.Owner = this;
                dijalog.ShowDialog();
            }
            else if (GlavniTabControl.SelectedItem == PosetiociTab)
            {
                if (PosetiociPanel.IzabraniPosetilac == null)
                {
                    MessageBox.Show("Izaberite posetioca za izmjenu.");
                    return;
                }

                var posetilac = _posetilacController.GetById(
                    PosetiociPanel.IzabraniPosetilac.Id);

                if (posetilac == null)
                    return;

                DodajPosetioca dijalog = new DodajPosetioca(_posetilacController, posetilac);
                dijalog.Owner = this;
                dijalog.ShowDialog();
            }
            else if (GlavniTabControl.SelectedItem == KnjigeTab)
            {
                if (KnjigePanel.IzabranaKnjiga == null)
                {
                    MessageBox.Show("Izaberite knjigu za izmjenu.");
                    return;
                }

                var knjiga = _knjigaController.GetById(
                    KnjigePanel.IzabranaKnjiga.Id);

                if (knjiga == null)
                    return;

                DodajKnjigu dijalog = new DodajKnjigu(_knjigaController, knjiga);
                dijalog.Owner = this;
                dijalog.ShowDialog();
            }
        }

        private void Obrisi_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (GlavniTabControl.SelectedItem == PosetiociTab)
            {
                if (PosetiociPanel.IzabraniPosetilac == null)
                {
                    MessageBox.Show("Izaberite posetioca za brisanje.");
                    return;
                }

                PosetilacDTO izabrani = PosetiociPanel.IzabraniPosetilac;

                MessageBoxResult odgovor = MessageBox.Show(
                    "Da li ste sigurni da želite da obrišete posetioca "
                        + izabrani.Ime + " " + izabrani.Prezime + "?",
                    "Brisanje posetioca",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (odgovor == MessageBoxResult.Yes)
                {
                    // Delete vraca false ako posetilac ima kupovine (referencijalni integritet)
                    if (!_posetilacController.Delete(izabrani.Id))
                    {
                        MessageBox.Show(
                            "Posetilac se ne može obrisati jer ima kupovine.",
                            "Greška",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                    }
                }
            }

            // Po uzoru na MVCExample, vezbe 7.
            else if (GlavniTabControl.SelectedItem == AutoriTab)
            {
                if (AutoriPanel.IzabraniAutor == null)
                {
                    MessageBox.Show("Izaberite autora za brisanje.");
                    return;
                }

                AutorDTO izabrani = AutoriPanel.IzabraniAutor;

                MessageBoxResult odgovor = MessageBox.Show(
                    "Da li ste sigurni da želite da obrišete autora "
                    + izabrani.Ime + " " + izabrani.Prezime + "?",
                    "Brisanje autora",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (odgovor == MessageBoxResult.Yes)
                {
                    if (!_autorController.Delete(izabrani.Id))
                    {
                        MessageBox.Show(
                            "Autor nije pronađen ili je povezan sa knjigama ili izdavačem.",
                            "Greška",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                    }
                }
            }
            // Po uzoru na MVCExample, vezbe 7.
            else if (GlavniTabControl.SelectedItem == KnjigeTab)
            {
                if (KnjigePanel.IzabranaKnjiga == null)
                {
                    MessageBox.Show("Izaberite knjigu za brisanje.");
                    return;
                }

                KnjigaDTO izabrana = KnjigePanel.IzabranaKnjiga;

                MessageBoxResult odgovor = MessageBox.Show(
                    "Da li ste sigurni da želite da obrišete knjigu "
                    + izabrana.Naziv + "?",
                    "Brisanje knjige",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (odgovor == MessageBoxResult.Yes)
                {
                    if (!_knjigaController.Delete(izabrana.Id))
                    {
                        MessageBox.Show(
                            "Knjiga nije pronađena ili je povezana sa kupovinama ili listama želja.",
                            "Greška",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                    }
                }
            }
        }

        // ---------- Pretraga ----------

        // Dugme za pretragu / Ctrl+F / Enter u polju: pretrazuje entitete u izabranom tabu.
        private void Pretrazi_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            string upit = PretragaTextBox.Text;

            if (GlavniTabControl.SelectedItem == PosetiociTab)
            {
                PosetiociPanel.Pretrazi(upit);
            }
            // pretraga autora i knjiga se dodaje ovdje, kao nova grana (else if)
        }

        // Edit -> Posetioci autora (Ctrl+P): prozor sa posetiocima koji na listi zelja imaju knjige izabranog autora (spec 8.27)
        private void PosetiociAutora_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (GlavniTabControl.SelectedItem != AutoriTab || AutoriPanel.IzabraniAutor == null)
            {
                MessageBox.Show("Izaberite autora u tabu Autori.", "Posetioci autora",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var autor = _autorController.GetById(AutoriPanel.IzabraniAutor.Id);

            if (autor == null)
                return;

            PosetiociAutoraProzor prozor = new PosetiociAutoraProzor(_posetilacController, autor);
            prozor.Owner = this;   // centriran u odnosu na glavni prozor
            prozor.Show();
        }

        // Edit -> Poredjenje posetilaca po knjigama (Ctrl+K): prozor sa dvije knjige i grupama posetilaca (spec 8.29)
        private void PoredjenjePosetilaca_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            PoredjenjePosetilacaProzor prozor = new PoredjenjePosetilacaProzor(_poredjenjeController, _knjigaController);
            prozor.Owner = this;   // centriran u odnosu na glavni prozor
            prozor.Show();
        }

        // ---------- Help ----------

        // Help -> About (F1): verzija, kratak opis aplikacije i biografije autora.
        private void ODijalogu_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            // svaki element niza je jedan red teksta, a "" je prazan red izmedju pasusa
            string[] redovi =
            {
                "Sajam knjiga",
                "Verzija 1.0",
                "",
                "Aplikacija za administraciju sajma knjiga: evidencija posetilaca, autora, knjiga i izdavaca.",
                "",
                "Autori:",
                "",
                "Vanja Samardžić",
                "Studentkinja treće godine Fakulteta tehničkih nauka u Novom Sadu, na smjeru Računarstvo i automatika.",
                "",
                "Ajsa Demirović",
                "Studentkinja Fakulteta tehničkih nauka u Novom Sadu, na smjeru Računarstvo i automatika."
            };

            MessageBox.Show(string.Join(Environment.NewLine, redovi), "About",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}