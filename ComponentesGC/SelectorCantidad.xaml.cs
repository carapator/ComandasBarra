using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace ComponentesGC
{
    /// <summary>
    /// Lógica de interacción para SelectorCantidad.xaml
    /// </summary>
    public partial class SelectorCantidad : UserControl
    {
        public SelectorCantidad()
        {
            InitializeComponent();
            ActualizarBotones();
        }



        [Category("Cantidad")]
        [Description("Valor actual del selector. Siempre queda entre Minimo y Maximo.")]
        public int Valor
        {
            get { return (int)GetValue(ValorProperty); }
            set { SetValue(ValorProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Valor.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ValorProperty =
            DependencyProperty.Register(
                nameof(Valor),
                typeof(int),
                typeof(SelectorCantidad),
                new FrameworkPropertyMetadata(0,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    AlCambiarValor,
                    CorregirValor));



        [Category("Cantidad")]
        [Description("Valor mínimo permitido. No puede ser negativo.")]
        public int Minimo
        {
            get { return (int)GetValue(MinimoProperty); }
            set { SetValue(MinimoProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Minimo.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MinimoProperty =
            DependencyProperty.Register(
                nameof(Minimo),
                typeof(int),
                typeof(SelectorCantidad),
                new PropertyMetadata(0, AlCambiarLimite),
                ValidarMinimo);



        [Category("Cantidad")]
        [Description("Valor máximo permitido. Debe ser mayor que 0.")]
        public int Maximo
        {
            get { return (int)GetValue(MaximoProperty); }
            set { SetValue(MaximoProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Maximo.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MaximoProperty =
            DependencyProperty.Register(
                nameof(Maximo),
                typeof(int),
                typeof(SelectorCantidad),
                new PropertyMetadata(10, AlCambiarLimite),
                ValidarMaximo);



        private static bool ValidarMinimo(object valor)
        {
            return (int)valor >= 0;
        }

        private static bool ValidarMaximo(object valor)
        {
            return (int)valor > 0;
        }

        private static void AlCambiarLimite(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var s = (SelectorCantidad)d;
            s.CoerceValue(ValorProperty);
            s.ActualizarBotones();
        }

        private static object CorregirValor(DependencyObject d, object valor)
        {
            var s = (SelectorCantidad)d;
            return Math.Min(Math.Max((int)valor, s.Minimo), s.Maximo);
        }

        private static void AlCambiarValor(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var s = (SelectorCantidad)d;
            s.ActualizarBotones();

            s.RaiseEvent(new RoutedPropertyChangedEventArgs<int>(
                (int)e.OldValue, (int)e.NewValue, CantidadCambiadaEvent));
        }

        private void ActualizarBotones()
        {
            BotonMenos.IsEnabled = Valor > Minimo;
            BotonMas.IsEnabled = Valor < Maximo;
        }

        private void ClickMas(object sender, RoutedEventArgs e)
        {
            Valor++;
        }

        private void ClickMenos(object sender, RoutedEventArgs e)
        {
            Valor--;
        }

        public void Reiniciar()
        {
            Valor = Minimo;
        }

        public static readonly RoutedEvent CantidadCambiadaEvent = EventManager.RegisterRoutedEvent(
            name: nameof(CantidadCambiada),
            routingStrategy: RoutingStrategy.Bubble,
            handlerType: typeof(RoutedPropertyChangedEventHandler<int>),
            ownerType: typeof(SelectorCantidad));

        [Category("Cantidad")]
        [Description("Se produce cuando cambia Valor, con el valor anterior y el nuevo.")]
        public event RoutedPropertyChangedEventHandler<int> CantidadCambiada
        {
            add { AddHandler(CantidadCambiadaEvent, value); }
            remove { RemoveHandler(CantidadCambiadaEvent, value); }
        }

    }
}
