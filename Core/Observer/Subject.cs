namespace Core.Observer
{
    // Preuzeto sa 6. vjezbi (ObserverExampleGUI, Observer/Subject.cs)
    // Subject pamti spisak onih koji ga prate (observera) i obavijesti ih kad se podaci promijene.
    public class Subject
    {
        private readonly List<IObserver> _observers;

        public Subject()
        {
            _observers = new List<IObserver>();
        }

        // prijava: observer kaze "javi mi kad se nesto promijeni"
        public void Subscribe(IObserver observer)
        {
            _observers.Add(observer);
        }

        // odjava: observer vise ne zeli obavjestenja
        public void Unsubscribe(IObserver observer)
        {
            _observers.Remove(observer);
        }

        // pozove Update() kod svih prijavljenih
        public void NotifyObservers()
        {
            foreach (IObserver observer in _observers)
            {
                observer.Update();
            }
        }
    }
}