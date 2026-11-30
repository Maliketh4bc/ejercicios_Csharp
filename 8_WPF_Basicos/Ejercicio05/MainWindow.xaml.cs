using System.Windows;
using System.Windows.Input;

namespace WpfBasicos.Ejercicio05;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void BotonClic(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(this, "Evento Button.Click - Un evento de acción directa");
    }

    private void BotonEntradaRaton(object sender, MouseEventArgs e)
    {
        MensajeRaton.Text = "Evento MouseEnter - Detecta cuando el ratón entra en el botón";
    }

    private void BotonClicDerecho(object sender, MouseButtonEventArgs e)
    {
        MessageBox.Show(this, "Evento Button_MouseRightButtonDow - Un evento de clic específico con el botón derecho");
    }
}
