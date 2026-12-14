using System.ComponentModel;
using System.Windows.Media;

namespace ComandasBarra
{
    public class Producto : INotifyPropertyChanged
    {
        public string Nombre { get; }
        public string Categoria { get; }
        public decimal Precio { get; }
        public Brush ColorCategoria { get; }

        public Producto(string nombre, string categoria, decimal precio, Brush colorCategoria)
        {
            Nombre = nombre;
            Categoria = categoria;
            Precio = precio;
            ColorCategoria = colorCategoria;
        }

        private int cantidad;
        public int Cantidad
        {
            get { return cantidad; }
            set
            {
                if (cantidad == value) return;
                cantidad = value;
                OnPropertyChanged(nameof(Cantidad));
                OnPropertyChanged(nameof(Subtotal));
            }
        }

        public decimal Subtotal
        {
            get { return Precio * Cantidad; }
        }

        private bool visible = true;
        public bool Visible
        {
            get { return visible; }
            set
            {
                if (visible == value) return;
                visible = value;
                OnPropertyChanged(nameof(Visible));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propiedad)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propiedad));
        }
    }
}
