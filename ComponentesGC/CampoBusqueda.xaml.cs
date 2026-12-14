using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ComponentesGC
{
    /// <summary>
    /// Lógica de interacción para CampoBusqueda.xaml
    /// </summary>
    public partial class CampoBusqueda : UserControl
    {
        public CampoBusqueda()
        {
            InitializeComponent();
        }



        [Category("Búsqueda")]
        [Description("Comando que se ejecuta al pulsar Intro o al borrar el texto. Recibe el texto como parámetro.")]
        public ICommand BuscarCommand
        {
            get { return (ICommand)GetValue(BuscarCommandProperty); }
            set { SetValue(BuscarCommandProperty, value); }
        }

        // Using a DependencyProperty as the backing store for BuscarCommand.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty BuscarCommandProperty =
            DependencyProperty.Register(
                nameof(BuscarCommand),
                typeof(ICommand),
                typeof(CampoBusqueda),
                new PropertyMetadata(null));



        private void Buscar()
        {
            if (BuscarCommand != null && BuscarCommand.CanExecute(CajaTexto.Text))
            {
                BuscarCommand.Execute(CajaTexto.Text);
            }
        }

        private void CajaTexto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Buscar();
            }
        }

        private void ClickLimpiar(object sender, RoutedEventArgs e)
        {
            CajaTexto.Clear();
            Buscar();
        }

    }
}
