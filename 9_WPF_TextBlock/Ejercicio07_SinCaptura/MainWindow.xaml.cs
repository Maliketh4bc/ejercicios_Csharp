using System.Windows;

namespace WpfTextBlock.Ejercicio07_SinCaptura;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void ProvocarExcepcion(object sender, RoutedEventArgs e)
    {
        int[] numeros = new int[3];
        numeros[3] = 10;
    }
}
