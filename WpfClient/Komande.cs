using System.Windows.Input;

namespace WpfClient
{
    // Sve komande glavnog prozora na jednom mjestu.
    // Svaka komanda ima tekst, ime i precicu na tastaturi (akcelerator).
    // Meni i tastatura koriste istu komandu, pa precica radi i kad meni nije otvoren.
    public static class Komande
    {
        // Pretraga (dugme u toolbaru): Ctrl+F; isto radi i Enter u polju za pretragu
        public static readonly RoutedUICommand Pretrazi = new RoutedUICommand(
            "Search", "Pretrazi", typeof(Komande),
            new InputGestureCollection { new KeyGesture(Key.F, ModifierKeys.Control) });
        public static readonly RoutedUICommand Novi = new RoutedUICommand(
            "New", "Novi", typeof(Komande),
            new InputGestureCollection { new KeyGesture(Key.N, ModifierKeys.Control) });

        public static readonly RoutedUICommand Sacuvaj = new RoutedUICommand(
            "Save", "Sacuvaj", typeof(Komande),
            new InputGestureCollection { new KeyGesture(Key.S, ModifierKeys.Control) });

        public static readonly RoutedUICommand OtvoriPosetioce = new RoutedUICommand(
            "Posetioci", "OtvoriPosetioce", typeof(Komande),
            new InputGestureCollection { new KeyGesture(Key.D1, ModifierKeys.Control) });

        public static readonly RoutedUICommand OtvoriKnjige = new RoutedUICommand(
            "Knjige", "OtvoriKnjige", typeof(Komande),
            new InputGestureCollection { new KeyGesture(Key.D2, ModifierKeys.Control) });

        public static readonly RoutedUICommand OtvoriAutore = new RoutedUICommand(
            "Autori", "OtvoriAutore", typeof(Komande),
            new InputGestureCollection { new KeyGesture(Key.D3, ModifierKeys.Control) });

        public static readonly RoutedUICommand OtvoriIzdavace = new RoutedUICommand(
            "Izdavaci", "OtvoriIzdavace", typeof(Komande),
            new InputGestureCollection { new KeyGesture(Key.D4, ModifierKeys.Control) });

        public static readonly RoutedUICommand Zatvori = new RoutedUICommand(
            "Close", "Zatvori", typeof(Komande),
            new InputGestureCollection { new KeyGesture(Key.Q, ModifierKeys.Control) });

        public static readonly RoutedUICommand Izmijeni = new RoutedUICommand(
            "Edit", "Izmijeni", typeof(Komande),
            new InputGestureCollection { new KeyGesture(Key.E, ModifierKeys.Control) });

        public static readonly RoutedUICommand Obrisi = new RoutedUICommand(
            "Delete", "Obrisi", typeof(Komande),
            new InputGestureCollection { new KeyGesture(Key.D, ModifierKeys.Control) });

        // Posetioci koji na listi zelja imaju knjige izabranog autora (spec 8.27): Ctrl+P
        public static readonly RoutedUICommand PosetiociAutora = new RoutedUICommand(
            "Posetioci autora", "PosetiociAutora", typeof(Komande),
            new InputGestureCollection { new KeyGesture(Key.P, ModifierKeys.Control) });

        // Poredjenje posetilaca po dvije knjige (spec 8.29): Ctrl+K
        public static readonly RoutedUICommand PoredjenjePosetilaca = new RoutedUICommand(
            "Poređenje posetilaca", "PoredjenjePosetilaca", typeof(Komande),
            new InputGestureCollection { new KeyGesture(Key.K, ModifierKeys.Control) });

        // Promjena jezika (spec 8.32): Ctrl+Shift+S srpski, Ctrl+Shift+E engleski
        public static readonly RoutedUICommand Srpski = new RoutedUICommand(
            "Srpski", "Srpski", typeof(Komande),
            new InputGestureCollection { new KeyGesture(Key.S, ModifierKeys.Control | ModifierKeys.Shift) });

        public static readonly RoutedUICommand Engleski = new RoutedUICommand(
            "English", "Engleski", typeof(Komande),
            new InputGestureCollection { new KeyGesture(Key.E, ModifierKeys.Control | ModifierKeys.Shift) });

        public static readonly RoutedUICommand ODijalogu = new RoutedUICommand(
            "About", "ODijalogu", typeof(Komande),
            new InputGestureCollection { new KeyGesture(Key.F1) });
    }
}