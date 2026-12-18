using System.Collections.ObjectModel;
using System.Windows.Controls;
using Core.Models;
using Core.Observer;
using WpfClient.Controllers;
using WpfClient.DTO;

namespace WpfClient.Views
{
    // Po uzoru na MainWindow.xaml.cs iz MVCExample, vezbe 7, a po izgledu uskladjeno sa AutoriView.xaml.cs.
    // Prozor je Observer: kad se lista posetilaca promijeni, DAO pozove Update() i tabela se ponovo napuni.
    public partial class PosetiociView : UserControl, IObserver
    {
        public ObservableCollection<PosetilacDTO> Posetioci { get; set; }
            = new ObservableCollection<PosetilacDTO>();

        public PosetilacDTO? IzabraniPosetilac { get; set; }

        private PosetilacController? _controller;

        public PosetiociView()
        {
            InitializeComponent();
            DataContext = this;
        }

        public void PostaviKontroler(PosetilacController controller)
        {
            _controller?.Unsubscribe(this);
            _controller = controller;
            _controller.Subscribe(this);
            Update();
        }

        // poziva je Subject (preko DAO-a) svaki put kad se posetioci promijene
        public void Update()
        {
            if (_controller == null)
                return;

            Posetioci.Clear();

            foreach (Posetilac posetilac in _controller.GetAll())
            {
                Posetioci.Add(new PosetilacDTO(posetilac));
            }
        }
    }
}