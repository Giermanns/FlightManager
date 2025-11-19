using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsPresentation;
using MahApps.Metro.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using MaterialDesignThemes.Wpf;

namespace FlightManager
{
    public partial class MainWindow : MetroWindow
    {
        public FlugManager FlugManager { get; set; }
        public Flugdaten NeuerFlug { get; set; }
        public ICommand FlugHinzufuegenCommand { get; private set; }
        public SnackbarMessageQueue SnackbarMessageQueue { get; } = new SnackbarMessageQueue(TimeSpan.FromSeconds(3));


        public MainWindow()
        {
            FlugManager = new FlugManager();
            NeuerFlug = new Flugdaten();

            InitializeComponent();
            DataContext = this;

            FlugHinzufuegenCommand = new RelayCommand(FlugHinzufuegen_Execute, FlugHinzufuegen_CanExecute);

            // GMap.NET initialisieren
            GMaps.Instance.Mode = AccessMode.ServerAndCache;
            FlightMap.MapProvider = OpenStreetMapProvider.Instance;
            FlightMap.Position = new PointLatLng(51.1657, 10.4515); // Deutschland
            FlightMap.MinZoom = 2;
            FlightMap.MaxZoom = 18;
            FlightMap.Zoom = 4;
            FlightMap.ShowCenter = false;
            FlightMap.CanDragMap = true;
            FlightMap.CanDragMap = true;
            FlightMap.DragButton = MouseButton.Left;

            FlightMap.PreviewMouseWheel += FlightMap_PreviewMouseWheel;

            // Marker für bereits vorhandene Flüge
            foreach (var flug in FlugManager.FlugListe)
                AddFlightMarker(flug);
        }

        private void FlugHinzufuegen_Execute(object parameter)
        {
            var neuerEintrag = new Flugdaten
            {
                Callsign = NeuerFlug.Callsign,
                Flugnummer = NeuerFlug.Flugnummer,
                FlugzeugtypCode = NeuerFlug.FlugzeugtypCode,
                Flugzeugtyp = NeuerFlug.Flugzeugtyp,
                Abflug = NeuerFlug.Abflug,
                Ziel = NeuerFlug.Ziel,
                Hoehe = NeuerFlug.Hoehe,
                Geschwindigkeit = NeuerFlug.Geschwindigkeit,
                Breitengrad = NeuerFlug.Breitengrad,
                Laengengrad = NeuerFlug.Laengengrad
            };

            FlugManager.FlugListe.Add(neuerEintrag);
            AddFlightMarker(neuerEintrag);

            NeuerFlug = new Flugdaten();
            DataContext = null;
            DataContext = this;

            FlugManager.SpeichereFlugdaten();

            //MessageBox.Show("Flug erfolgreich hinzugefügt.", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
            // Snackbar anzeigen (statt MessageBox)
            SnackbarMessageQueue.Enqueue("✈️ Flug erfolgreich hinzugefügt!");
        }

        private bool FlugHinzufuegen_CanExecute(object parameter)
        {
            return NeuerFlug != null &&
                   !string.IsNullOrWhiteSpace(NeuerFlug.Callsign) &&
                   !string.IsNullOrWhiteSpace(NeuerFlug.FlugzeugtypCode);
        }

        private void MainWindow_Closed(object sender, EventArgs e)
        {
            FlugManager.SpeichereFlugdaten();
        }

        private void FlightDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ArgumentNullException.ThrowIfNull(e);

            if (FlightDataGrid.SelectedItem is Flugdaten selectedFlight)
            {
                if (selectedFlight.Breitengrad.HasValue && selectedFlight.Laengengrad.HasValue
                    && !double.IsNaN(selectedFlight.Breitengrad.Value) && !double.IsNaN(selectedFlight.Laengengrad.Value))
                {
                    FlightMap.Position = new PointLatLng(selectedFlight.Breitengrad.Value, selectedFlight.Laengengrad.Value);
                }
            }
        }

        // Event-Handler für Mausrad
        private void FlightMap_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            // Map-Zoom anpassen
            if (e.Delta > 0)
                FlightMap.Zoom++;
            else
                FlightMap.Zoom--;

            e.Handled = true; // verhindert, dass der ScrollViewer scrollt
        }

        private void AddFlightMarker(Flugdaten flug)
        {
            if (flug == null
                || !flug.Breitengrad.HasValue || !flug.Laengengrad.HasValue
                || double.IsNaN(flug.Breitengrad.Value)
                || double.IsNaN(flug.Laengengrad.Value))
                return;

            try
            {
                var marker = new GMapMarker(new PointLatLng(flug.Breitengrad.Value, flug.Laengengrad.Value))
                {
                    Shape = new Image
                    {
                        Source = new BitmapImage(new Uri("pack://application:,,,/Assets/plane.png")),
                        Width = 20,
                        Height = 20,
                        ToolTip = $"{flug.Callsign} {flug.Abflug} → {flug.Ziel}"
                    },
                    Offset = new Point(-5, -5)
                };
                FlightMap.Markers.Add(marker);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Hinzufügen des Flugmarkers: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void NumberOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !int.TryParse(e.Text, out _);
        }
    }
}
