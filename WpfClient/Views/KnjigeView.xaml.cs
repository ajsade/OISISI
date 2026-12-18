using System.Collections.ObjectModel;
using System.Windows.Controls;
using Core.Models;
using Core.Observer;
using WpfClient.DTO;
using WpfClient.Controllers;

namespace WpfClient.Views
{
    // Po uzoru na MainWindow.xaml.cs iz MVCExample, vezbe 7.
    public partial class KnjigeView : UserControl, IObserver
    {
        public ObservableCollection<KnjigaDTO> Knjige { get; set; }
            = new ObservableCollection<KnjigaDTO>();

        public KnjigaDTO? IzabranaKnjiga { get; set; }

        private KnjigaController? _controller;

        public KnjigeView()
        {
            InitializeComponent();
            DataContext = this;
        }

        public void PostaviKontroler(KnjigaController controller)
        {
            _controller?.Unsubscribe(this);
            _controller = controller;
            _controller.Subscribe(this);
            Update();
        }

        public void Update()
        {
            if (_controller == null)
                return;

            Knjige.Clear();

            foreach (Knjiga knjiga in _controller.GetAll())
            {
                Knjige.Add(new KnjigaDTO(knjiga));
            }
        }
    }
}