using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using System.Windows.Media;

namespace ComandasBarra
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Producto> Carta { get; } = new ObservableCollection<Producto>();
        public ObservableCollection<Producto> Lineas { get; } = new ObservableCollection<Producto>();
        public ObservableCollection<string> Registro { get; } = new ObservableCollection<string>();
        public ICommand BuscarCommand { get; }

        public decimal Total
        {
            get { return Carta.Sum(p => p.Subtotal); }
        }

        public int TotalUnidades
        {
            get { return Carta.Sum(p => p.Cantidad); }
        }

        private string textoResultados = string.Empty;
        public string TextoResultados
        {
            get { return textoResultados; }
            set
            {
                textoResultados = value;
                OnPropertyChanged(nameof(TextoResultados));
            }
        }

        public MainViewModel()
        {
            var azul = new SolidColorBrush(Color.FromRgb(0x25, 0x63, 0xEB));
            var naranja = new SolidColorBrush(Color.FromRgb(0xD9, 0x77, 0x06));
            var rosa = new SolidColorBrush(Color.FromRgb(0xDB, 0x27, 0x77));
            var verde = new SolidColorBrush(Color.FromRgb(0x16, 0xA3, 0x4A));

            Carta.Add(new Producto("Café solo", "Bebidas", 1.10m, azul));
            Carta.Add(new Producto("Café con leche", "Bebidas", 1.30m, azul));
            Carta.Add(new Producto("Cola Cao", "Bebidas", 1.40m, azul));
            Carta.Add(new Producto("Zumo de naranja", "Bebidas", 2.00m, azul));
            Carta.Add(new Producto("Agua mineral", "Bebidas", 0.80m, azul));
            Carta.Add(new Producto("Tostada con aceite", "Tostadas", 1.50m, naranja));
            Carta.Add(new Producto("Tostada de tomate", "Tostadas", 1.80m, naranja));
            Carta.Add(new Producto("Tostada de jamón", "Tostadas", 2.80m, naranja));
            Carta.Add(new Producto("Mollete con manteca", "Tostadas", 2.20m, naranja));
            Carta.Add(new Producto("Croissant", "Bollería", 1.50m, rosa));
            Carta.Add(new Producto("Napolitana", "Bollería", 1.60m, rosa));
            Carta.Add(new Producto("Bizcocho casero", "Bollería", 1.40m, rosa));
            Carta.Add(new Producto("Salmorejo", "Platos", 3.50m, verde));
            Carta.Add(new Producto("Flamenquín", "Platos", 4.50m, verde));

            foreach (var producto in Carta)
            {
                producto.PropertyChanged += Producto_PropertyChanged;
            }

            BuscarCommand = new ComandoBuscar(Buscar);
        }

        private class ComandoBuscar : ICommand
        {
            private readonly Action<string?> accion;

            public ComandoBuscar(Action<string?> accion)
            {
                this.accion = accion;
            }

            public event EventHandler? CanExecuteChanged
            {
                add { }
                remove { }
            }

            public bool CanExecute(object? parameter)
            {
                return true;
            }

            public void Execute(object? parameter)
            {
                accion(parameter as string);
            }
        }

        private void Producto_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(Producto.Cantidad)) return;

            var producto = (Producto)sender!;
            if (producto.Cantidad > 0 && !Lineas.Contains(producto))
            {
                Lineas.Add(producto);
            }
            else if (producto.Cantidad == 0)
            {
                Lineas.Remove(producto);
            }

            OnPropertyChanged(nameof(Total));
            OnPropertyChanged(nameof(TotalUnidades));
        }

        private void Buscar(string? texto)
        {
            texto = (texto ?? string.Empty).Trim();
            int encontrados = 0;

            foreach (var producto in Carta)
            {
                producto.Visible = texto.Length == 0
                    || producto.Nombre.Contains(texto, StringComparison.CurrentCultureIgnoreCase)
                    || producto.Categoria.Contains(texto, StringComparison.CurrentCultureIgnoreCase);

                if (producto.Visible)
                {
                    encontrados++;
                }
            }

            TextoResultados = texto.Length == 0 ? string.Empty : $"{encontrados} resultado(s) para «{texto}»";
        }

        public void NuevaComanda()
        {
            foreach (var producto in Carta)
            {
                producto.Cantidad = 0;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propiedad)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propiedad));
        }
    }
}
