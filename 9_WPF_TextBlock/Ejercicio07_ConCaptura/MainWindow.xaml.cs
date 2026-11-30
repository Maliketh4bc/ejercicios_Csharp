using System.Windows;
using System;

namespace WpfTextBlock.Ejercicio07_ConCaptura;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void ProvocarExcepcion(object sender, RoutedEventArgs e)
    {
        try
        {
            int[] numeros = new int[3];
            numeros[3] = 10;
        }
        catch (IndexOutOfRangeException)
        {
            MessageBox.Show(this, "La posición está fuera de los límites del array.",
                            "Excepción capturada", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
