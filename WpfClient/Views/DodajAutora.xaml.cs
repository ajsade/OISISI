using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Controls;
using WpfClient.Controllers;
using WpfClient.DTO;

namespace WpfClient.Views
{
    // Po uzoru na AddVehicle.xaml.cs iz ValidationExample, vezbe 8.
    public partial class DodajAutora : Window
    {
        public AutorDTO Autor { get; set; } = new AutorDTO();

        private readonly AutorController _controller;

        public DodajAutora(AutorController controller)
        {
            InitializeComponent();
            _controller = controller;
            DataContext = this;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!Autor.IsValid)
                return;

            string? greska = _controller.Add(Autor.ToAutor());

            if (greska != null)
            {
                MessageBox.Show(greska, "Greska",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            DialogResult = true;
        }

        private void Datum_DateValidationError(
            object sender, DatePickerDateValidationErrorEventArgs e)
        {
            e.ThrowException = false;
            Autor.DatumRodjenja = null;
        }
    }
}