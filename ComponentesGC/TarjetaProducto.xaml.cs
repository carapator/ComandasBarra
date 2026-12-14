using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ComponentesGC
{
    /// <summary>
    /// Lógica de interacción para TarjetaProducto.xaml
    /// </summary>
    public partial class TarjetaProducto : UserControl
    {
        public TarjetaProducto()
        {
            InitializeComponent();
            ActualizarAspecto();
        }



        [Category("Producto")]
        [Description("Nombre del producto que se muestra.")]
        public string Nombre
        {
            get { return (string)GetValue(NombreProperty); }
            set { SetValue(NombreProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Nombre.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty NombreProperty =
            DependencyProperty.Register(
                nameof(Nombre),
                typeof(string),
                typeof(TarjetaProducto),
                new PropertyMetadata("Producto"));



        [Category("Producto")]
        [Description("Precio del producto en euros. No puede ser negativo.")]
        public decimal Precio
        {
            get { return (decimal)GetValue(PrecioProperty); }
            set { SetValue(PrecioProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Precio.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty PrecioProperty =
            DependencyProperty.Register(
                nameof(Precio),
                typeof(decimal),
                typeof(TarjetaProducto),
                new PropertyMetadata(0m, AlCambiarPrecio),
                ValidarPrecio);



        [Category("Producto")]
        [Description("Color de la categoría del producto.")]
        public Brush ColorCategoria
        {
            get { return (Brush)GetValue(ColorCategoriaProperty); }
            set { SetValue(ColorCategoriaProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ColorCategoria.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ColorCategoriaProperty =
            DependencyProperty.Register(
                nameof(ColorCategoria),
                typeof(Brush),
                typeof(TarjetaProducto),
                new PropertyMetadata(Brushes.Gray, AlCambiarColor));



        [Category("Producto")]
        [Description("Cantidad pedida. Es la cantidad del selector interno.")]
        public int Cantidad
        {
            get { return (int)GetValue(CantidadProperty); }
            set { SetValue(CantidadProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Cantidad.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty CantidadProperty =
            DependencyProperty.Register(
                nameof(Cantidad),
                typeof(int),
                typeof(TarjetaProducto),
                new FrameworkPropertyMetadata(0,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    AlCambiarCantidad));



        private static readonly DependencyPropertyKey SubtotalPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(Subtotal),
                typeof(decimal),
                typeof(TarjetaProducto),
                new PropertyMetadata(0m));

        [Category("Producto")]
        [Description("Precio multiplicado por la cantidad. Es de solo lectura.")]
        public decimal Subtotal
        {
            get { return (decimal)GetValue(SubtotalProperty); }
        }

        // Using a DependencyProperty as the backing store for Subtotal.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SubtotalProperty = SubtotalPropertyKey.DependencyProperty;



        private static bool ValidarPrecio(object valor)
        {
            return (decimal)valor >= 0;
        }

        private static void AlCambiarPrecio(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var t = (TarjetaProducto)d;
            t.ActualizarSubtotal();
        }

        private static void AlCambiarColor(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var t = (TarjetaProducto)d;
            t.ActualizarAspecto();
        }

        private static void AlCambiarCantidad(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var t = (TarjetaProducto)d;
            t.ActualizarSubtotal();
            t.ActualizarAspecto();
        }

        private void ActualizarSubtotal()
        {
            SetValue(SubtotalPropertyKey, Precio * Cantidad);
        }

        private void ActualizarAspecto()
        {
            bool pedida = Cantidad > 0;
            Borde.BorderBrush = pedida ? ColorCategoria : Brushes.Transparent;
            TextoSubtotal.Visibility = pedida ? Visibility.Visible : Visibility.Hidden;
        }

    }
}
