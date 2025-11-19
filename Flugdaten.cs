using System.ComponentModel;

namespace FlightManager
{

    /// <summary>
    /// Repräsentiert die Daten eines einzelnen Fluges.
    /// </summary>
    [Serializable]
    public class Flugdaten : INotifyPropertyChanged
    {
        private string _callsign = string.Empty;
        public string Callsign
        {
            get => _callsign;
            set { _callsign = value; OnPropertyChanged(nameof(Callsign)); }
        }

        private string _flugnummer = string.Empty;
        public string Flugnummer
        {
            get => _flugnummer;
            set { _flugnummer = value; OnPropertyChanged(nameof(Flugnummer)); }
        }

        private string _flugzeugtypCode = string.Empty;
        public string FlugzeugtypCode
        {
            get => _flugzeugtypCode;
            set { _flugzeugtypCode = value; OnPropertyChanged(nameof(FlugzeugtypCode)); }
        }

        private string _flugzeugtyp = string.Empty;
        public string Flugzeugtyp
        {
            get => _flugzeugtyp;
            set { _flugzeugtyp = value; OnPropertyChanged(nameof(Flugzeugtyp)); }
        }

        private string _abflug = string.Empty;
        public string Abflug
        {
            get => _abflug;
            set { _abflug = value; OnPropertyChanged(nameof(Abflug)); }
        }

        private string _ziel = string.Empty;
        public string Ziel
        {
            get => _ziel;
            set { _ziel = value; OnPropertyChanged(nameof(Ziel)); }
        }

        private int? _hoehe;
        public int? Hoehe
        {
            get => _hoehe;
            set { _hoehe = value; OnPropertyChanged(nameof(Hoehe)); }
        }

        private int? _geschwindigkeit;
        public int? Geschwindigkeit
        {
            get => _geschwindigkeit;
            set { _geschwindigkeit = value; OnPropertyChanged(nameof(Geschwindigkeit)); }
        }

        private double? _breitengrad;
        public double? Breitengrad
        {
            get => _breitengrad;
            set { _breitengrad = value; OnPropertyChanged(nameof(Breitengrad)); }
        }

        private double? _laengengrad;
        public double? Laengengrad
        {
            get => _laengengrad;
            set { _laengengrad = value; OnPropertyChanged(nameof(Laengengrad)); }
        }

        public string AbflugZiel => $"{Abflug} → {Ziel}";

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}