using FlightManager;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Xml.Serialization;

public class FlugManager : INotifyPropertyChanged
{
    private readonly string _dateiname = "Flugdaten.xml";

    public ObservableCollection<Flugdaten> FlugListe { get; set; } = new ObservableCollection<Flugdaten>();

    public FlugManager()
    {
        LadeFlugdaten();
        FlugListe.CollectionChanged += (s, e) => OnPropertyChanged(nameof(Durchschnittshoehe));
        FlugListe.CollectionChanged += (s, e) => OnPropertyChanged(nameof(Durchschnittsgeschwindigkeit));
        FlugListe.CollectionChanged += (s, e) => OnPropertyChanged(nameof(BeliebtesteRoute));
    }

    public void SpeichereFlugdaten()
    {
        try
        {
            var serializer = new XmlSerializer(typeof(ObservableCollection<Flugdaten>));
            using (TextWriter writer = new StreamWriter(_dateiname))
            {
                serializer.Serialize(writer, FlugListe);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fehler beim Speichern: {ex.Message}");
        }
    }

    public void LadeFlugdaten()
    {
        if (!File.Exists(_dateiname)) return;

        try
        {
            var serializer = new XmlSerializer(typeof(ObservableCollection<Flugdaten>));
            using (TextReader reader = new StreamReader(_dateiname))
            {
                if (serializer.Deserialize(reader) is ObservableCollection<Flugdaten> geladeneListe)
                {
                    // Behalte die existierende ObservableCollection-Instanz (Bindings bleiben intakt)
                    FlugListe.Clear();
                    foreach (var f in geladeneListe)
                    {
                        FlugListe.Add(f);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fehler beim Laden: {ex.Message}");
            FlugListe = new ObservableCollection<Flugdaten>();
        }
    }

    // --------------------
    // Statistiken
    // --------------------
    public double Durchschnittshoehe =>
        FlugListe.Count > 0 ? FlugListe.Average(f => f.Hoehe ?? 0) : 0;

    public double Durchschnittsgeschwindigkeit =>
        FlugListe.Count > 0 ? FlugListe.Average(f => f.Geschwindigkeit ?? 0) : 0;

    public string BeliebtesteRoute
    {
        get
        {
            if (FlugListe.Count == 0) return "-";

            return FlugListe
                .GroupBy(f => f.AbflugZiel)
                .OrderByDescending(g => g.Count())
                .First()
                .Key;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string propName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
}
