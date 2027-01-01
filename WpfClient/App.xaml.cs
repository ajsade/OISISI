using System.Globalization;
using System.Windows;
using WpfClient.Localization;

namespace WpfClient
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public const string SRB = "sr-RS";
        public const string ENG = "en-US";

        // Promjena jezika u bilo kom trenutku (po uzoru na LocalizationExample, vezbe 8)
        public void ChangeLanguage(string jezik)
        {
            CultureInfo kultura = new CultureInfo(jezik);
            CultureInfo.CurrentCulture = kultura;
            CultureInfo.CurrentUICulture = kultura;
            TranslationSource.Instance.CurrentCulture = kultura;
        }
    }

}