using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TaludiaCalendarApp.Models;
using TaludiaCalendarApp.Services;
namespace TaludiaCalendarApp
{
    public partial class MainWindow : Window
    {
        private readonly CalendarService _calendarService;
        private readonly ObservableCollection<string> _vehiculos;
        private readonly ObservableCollection<string> _trabajadores;
        private readonly ObservableCollection<string> _obras;
        private List<CalendarEventDto> _currentEvents;

        public MainWindow()
        {
            InitializeComponent();
            _calendarService = new CalendarService();

            // Inicializar colecciones observables
            _vehiculos = new ObservableCollection<string>();
            _trabajadores = new ObservableCollection<string>();
            _obras = new ObservableCollection<string>();
            _currentEvents = new List<CalendarEventDto>();

            // Configurar las listas
            ConfigurarListas();

            // Establecer fecha actual
            FechaDatePicker.SelectedDate = DateTime.Today;
        }

        private void ConfigurarListas()
        {
            // Datos de ejemplo
            _vehiculos.Add("Camión Mercedes 001");
            _vehiculos.Add("Excavadora CAT 320");
            _vehiculos.Add("Furgoneta Ford Transit");

            _trabajadores.Add("Juan Pérez");
            _trabajadores.Add("María García");
            _trabajadores.Add("Carlos López");

            _obras.Add("Obra A - Construcción Plaza");
            _obras.Add("Obra B - Rehabilitación Edificio");
            _obras.Add("Obra C - Urbanización Norte");

            // Asignar las colecciones a las listas
            VehiculosListBox.ItemsSource = _vehiculos;
            TrabajadoresListBox.ItemsSource = _trabajadores;
            ObrasListBox.ItemsSource = _obras;
        }

        // Eventos para gestionar vehículos
        private void AgregarVehiculo_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(VehiculoTextBox.Text))
            {
                _vehiculos.Add(VehiculoTextBox.Text);
                VehiculoTextBox.Clear();
            }
        }

        private void EliminarVehiculo_Click(object sender, RoutedEventArgs e)
        {
            if (VehiculosListBox.SelectedItem != null)
            {
                _vehiculos.Remove(VehiculosListBox.SelectedItem.ToString());
            }
        }

        // Eventos para gestionar trabajadores
        private void AgregarTrabajador_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TrabajadorTextBox.Text))
            {
                _trabajadores.Add(TrabajadorTextBox.Text);
                TrabajadorTextBox.Clear();
            }
        }

        private void EliminarTrabajador_Click(object sender, RoutedEventArgs e)
        {
            if (TrabajadoresListBox.SelectedItem != null)
            {
                _trabajadores.Remove(TrabajadoresListBox.SelectedItem.ToString());
            }
        }

        // Eventos para gestionar obras
        private void AgregarObra_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(ObraTextBox.Text))
            {
                _obras.Add(ObraTextBox.Text);
                ObraTextBox.Clear();
            }
        }

        private void EliminarObra_Click(object sender, RoutedEventArgs e)
        {
            if (ObrasListBox.SelectedItem != null)
            {
                _obras.Remove(ObrasListBox.SelectedItem.ToString());
            }
        }

        // Cargar eventos del calendario
        private async void CargarEventos_Click(object sender, RoutedEventArgs e)
        {
            if (FechaDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Por favor, selecciona una fecha.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            StatusTextBlock.Text = "Cargando eventos...";
            CargarEventosBtn.IsEnabled = false;

            try
            {
                DateTime fechaSeleccionada = FechaDatePicker.SelectedDate.Value;
                _currentEvents = await _calendarService.FetchEventsAsync(fechaSeleccionada);

                ActualizarCalendarioSemanal(fechaSeleccionada);
                StatusTextBlock.Text = $"Eventos cargados: {_currentEvents.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar eventos: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                StatusTextBlock.Text = "Error al cargar eventos";
            }
            finally
            {
                CargarEventosBtn.IsEnabled = true;
            }
        }

        private void ActualizarCalendarioSemanal(DateTime fechaSeleccionada)
        {
            // Obtener el lunes de la semana seleccionada
            DateTime lunesDeEstaSemana = GetMondayOfWeek(fechaSeleccionada);

            // Actualizar encabezados con las fechas
            ActualizarEncabezadosSemana(lunesDeEstaSemana);

            // Limpiar eventos anteriores
            LimpiarEventosCalendario();

            // Mostrar eventos en el calendario
            MostrarEventosEnCalendario(lunesDeEstaSemana);
        }

        private DateTime GetMondayOfWeek(DateTime fecha)
        {
            int diasHastaLunes = (int)fecha.DayOfWeek - (int)DayOfWeek.Monday;
            if (diasHastaLunes < 0) diasHastaLunes += 7;
            return fecha.AddDays(-diasHastaLunes);
        }

        private void ActualizarEncabezadosSemana(DateTime lunes)
        {
            string[] diasSemana = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" };
            TextBlock[] headers = { LunesHeader, MartesHeader, MiercolesHeader, JuevesHeader, ViernesHeader, SabadoHeader, DomingoHeader };

            for (int i = 0; i < 7; i++)
            {
                DateTime fechaDia = lunes.AddDays(i);
                headers[i].Text = $"{diasSemana[i]}\n{fechaDia:dd/MM}";
            }
        }

        private void LimpiarEventosCalendario()
        {
            StackPanel[] panels = { LunesPanel, MartesPanel, MiercolesPanel, JuevesPanel, ViernesPanel, SabadoPanel, DomingoPanel };
            foreach (var panel in panels)
            {
                panel.Children.Clear();
            }
        }

        private void MostrarEventosEnCalendario(DateTime lunes)
        {
            StackPanel[] panels = { LunesPanel, MartesPanel, MiercolesPanel, JuevesPanel, ViernesPanel, SabadoPanel, DomingoPanel };

            foreach (var evento in _currentEvents)
            {
                if (DateTime.TryParse(evento.InitDate.ToString(), out DateTime fechaInicio))
                {
                    // Calcular en qué día de la semana cae el evento
                    int diasDesdeLunes = (fechaInicio.Date - lunes.Date).Days;

                    if (diasDesdeLunes >= 0 && diasDesdeLunes < 7)
                    {
                        var eventoControl = CrearControlEvento(evento);
                        panels[diasDesdeLunes].Children.Add(eventoControl);
                    }
                }
            }
        }

        private Border CrearControlEvento(CalendarEventDto evento)
        {
            bool esEventoTodoDia = EsEventoTodoDia(evento);

            var border = new Border
            {
                Background = esEventoTodoDia ? new SolidColorBrush(Colors.LightBlue) : new SolidColorBrush(Colors.LightGreen),
                BorderBrush = new SolidColorBrush(Colors.Gray),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(2),
                Padding = new Thickness(5),
                CornerRadius = new CornerRadius(3)
            };

            var stackPanel = new StackPanel();

            // Título del evento
            var tituloTextBlock = new TextBlock
            {
                Text = evento.Title,
                FontWeight = FontWeights.Bold,
                FontSize = 12,
                Foreground = new SolidColorBrush(Colors.Black),
                TextWrapping = TextWrapping.Wrap
            };
            stackPanel.Children.Add(tituloTextBlock);

            // Información de tiempo
            if (!esEventoTodoDia)
            {
                string tiempoTexto = ObtenerTextoTiempo(evento);
                var tiempoTextBlock = new TextBlock
                {
                    Text = tiempoTexto,
                    FontSize = 10,
                    Foreground = new SolidColorBrush(Colors.DarkBlue),
                    Margin = new Thickness(0, 2, 0, 0)
                };
                stackPanel.Children.Add(tiempoTextBlock);
            }
            else
            {
                var todoDiaTextBlock = new TextBlock
                {
                    Text = "Todo el día",
                    FontSize = 10,
                    FontStyle = FontStyles.Italic,
                    Foreground = new SolidColorBrush(Colors.DarkBlue),
                    Margin = new Thickness(0, 2, 0, 0)
                };
                stackPanel.Children.Add(todoDiaTextBlock);
            }

            border.Child = stackPanel;
            return border;
        }

        private bool EsEventoTodoDia(CalendarEventDto evento)
        {
            // Si no puede parsear las fechas con hora, asume que es todo el día
            bool tieneHoraInicio = DateTime.TryParse(evento.InitDate.ToString(), out DateTime inicio) && inicio.TimeOfDay != TimeSpan.Zero;
            bool tieneHoraFin = DateTime.TryParse(evento.EndDate.ToString(), out DateTime fin) && fin.TimeOfDay != TimeSpan.Zero;

            return !tieneHoraInicio && !tieneHoraFin;
        }

        private string ObtenerTextoTiempo(CalendarEventDto evento)
        {
            if (DateTime.TryParse(evento.InitDate.ToString(), out DateTime inicio) && DateTime.TryParse(evento.InitDate.ToString(), out DateTime fin))
            {
                return $"{inicio:HH:mm} - {fin:HH:mm}";
            }
            return "Hora no especificada";
        }

        private void VehiculoTextBox_TextChanged(object sender, TextChangedEventArgs e)
{
    VehiculoPlaceholder.Visibility = string.IsNullOrWhiteSpace(VehiculoTextBox.Text) ? Visibility.Visible : Visibility.Collapsed;
}

private void TrabajadorTextBox_TextChanged(object sender, TextChangedEventArgs e)
{
    TrabajadorPlaceholder.Visibility = string.IsNullOrWhiteSpace(TrabajadorTextBox.Text) ? Visibility.Visible : Visibility.Collapsed;
}

private void ObraTextBox_TextChanged(object sender, TextChangedEventArgs e)
{
    ObraPlaceholder.Visibility = string.IsNullOrWhiteSpace(ObraTextBox.Text) ? Visibility.Visible : Visibility.Collapsed;
}
    }
}