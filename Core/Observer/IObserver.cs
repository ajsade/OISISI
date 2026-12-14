namespace Core.Observer
{
    // Preuzeto sa 6. vjezbi (ObserverExampleGUI, Observer/IObserver.cs)
    // Svako ko zeli da bude obavijesten o promjeni podataka implementira ovaj interfejs.
    public interface IObserver
    {
        void Update();
    }
}