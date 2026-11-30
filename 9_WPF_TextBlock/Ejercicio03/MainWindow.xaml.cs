using System.Windows;

namespace WpfTextBlock.Ejercicio03;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void BotonClic(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(this, "El botón ha recibido el clic.", "Button");
    }

    private void PanelClic(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(this, $"El evento {e.RoutedEvent.Name} se propaga desde el botón hasta el StackPanel.",
                        "StackPanel");
    }
}
