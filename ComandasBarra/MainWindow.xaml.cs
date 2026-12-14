using ComponentesGC;
using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace ComandasBarra
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly MainViewModel vm = new MainViewModel();
        private bool registrando = false;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = vm;
            ListaCarta.AddHandler(SelectorCantidad.CantidadCambiadaEvent,
                new RoutedPropertyChangedEventHandler<int>(Carta_CantidadCambiada));
        }

        public record Estado(int Comensales, Dictionary<string, int> Cantidades);


        private static readonly string Ruta = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ComandasBarra", "estado.json");


        private void Ventana_Closing(object? s, CancelEventArgs e)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Ruta)!);
            var cantidades = vm.Carta.Where(p => p.Cantidad > 0).ToDictionary(p => p.Nombre, p => p.Cantidad);
            var estado = new Estado(SelectorComensales.Valor, cantidades);
            File.WriteAllText(Ruta, JsonSerializer.Serialize(estado));
        }


        private void Ventana_Loaded(object s, RoutedEventArgs e)
        {
            registrando = false;
            CargarEstado();
            registrando = true;
        }

        private void CargarEstado()
        {
            if (!File.Exists(Ruta)) return;

            try
            {
                var estado = JsonSerializer.Deserialize<Estado>(File.ReadAllText(Ruta));
                foreach (var producto in vm.Carta)
                {
                    if (estado!.Cantidades.TryGetValue(producto.Nombre, out int cantidad))
                    {
                        producto.Cantidad = Math.Clamp(cantidad, 0, 20);
                    }
                }
                SelectorComensales.Valor = estado!.Comensales;
            }
            catch (Exception)
            {
            }
        }


        private void Carta_CantidadCambiada(object sender, RoutedPropertyChangedEventArgs<int> e)
        {
            if (!registrando) return;

            var elemento = (FrameworkElement)e.OriginalSource;
            if (elemento.DataContext is not Producto producto) return;

            vm.Registro.Insert(0, $"{DateTime.Now:HH:mm} · {producto.Nombre}: {e.OldValue} → {e.NewValue}");
        }

        private void NuevaComanda_Click(object sender, RoutedEventArgs e)
        {
            registrando = false;
            vm.NuevaComanda();
            SelectorComensales.Reiniciar();
            registrando = true;
        }

    }
}
