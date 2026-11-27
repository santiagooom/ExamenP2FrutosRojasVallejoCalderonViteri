namespace ExamenP2FrutosRojasVallejoCalderonViteri;

// El modelo permanece aquí para respetar la estructura solicitada en el examen.
public class Producto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public partial class MainPage : ContentPage
{
    private readonly List<Producto> _catalogo = new();
    private bool _alertaAbierta;

    public MainPage()
    {
        InitializeComponent();
        CargarCatalogo();
    }

    private void CargarCatalogo()
    {
        // La lista es estática y no necesita ObservableCollection.
        _catalogo.AddRange(new[]
        {
            new Producto { Name = "Harry Potter", Description = "El niño que vivió" },
            new Producto { Name = "Hermione Granger", Description = "La bruja más brillante de su generación" },
            new Producto { Name = "Albus Dumbledore", Description = "Director de Hogwarts y maestro de la magia" },
            new Producto { Name = "Varita de Saúco", Description = "La varita más poderosa del mundo" },
            new Producto { Name = "Sombrero Seleccionador", Description = "Determina la casa de cada estudiante" },
            new Producto { Name = "Snitch Dorada", Description = "Pelota alada que decide el partido de Quidditch" },
            new Producto { Name = "Capa de Invisibilidad", Description = "Oculta por completo a quien la viste" },
            new Producto { Name = "Mapa del Merodeador", Description = "Revela dónde está cada persona en el castillo" }
        });
        lvCatalogo.ItemsSource = _catalogo;
        lblCantidad.Text = $"{_catalogo.Count} elementos";
    }

    private async void lvCatalogo_ItemTapped(object? sender, ItemTappedEventArgs e)
    {
        // Evita abrir varios diálogos si se toca rápidamente la lista.
        if (e.Item is not Producto elegido || _alertaAbierta)
            return;

        _alertaAbierta = true;
        try
        {
            // DisplayAlertAsync es la API de alertas de .NET MAUI 10.
            await DisplayAlertAsync("Catálogo Mágico",
                $"💬 ¡Has seleccionado a {elegido.Name}! 💬", "Cerrar");
        }
        finally
        {
            // Permite seleccionar nuevamente el mismo personaje o reliquia.
            lvCatalogo.SelectedItem = null;
            _alertaAbierta = false;
        }
    }
}
