using System.Collections.ObjectModel;
using System.Windows.Controls;
using Core.Models;
using Core.Observer;
using WpfClient.DTO;
using WpfClient.Controllers;

namespace WpfClient.Views
{
    // Po uzoru na MainWindow.xaml.cs iz MVCExample, vezbe 7.
    public partial class AutoriView : UserControl, IObserver
    {
        public ObservableCollection<AutorDTO> Autori { get; set; }
            = new ObservableCollection<AutorDTO>();

        public AutorDTO? IzabraniAutor { get; set; }

        private AutorController? _controller;

        public AutoriView()
        {
            InitializeComponent();
            DataContext = this;
        }

        public void PostaviKontroler(AutorController controller)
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

            Autori.Clear();

            foreach (Autor autor in _controller.GetAll())
            {
                Autori.Add(new AutorDTO(autor));
            }
        }
    }
}