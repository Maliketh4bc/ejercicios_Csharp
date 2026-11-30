using System.Windows;

namespace WpfTextBlock.Ejercicio09;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void MostrarContacto(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(this, "Puedes escribir a contacto@example.com.", "Información de contacto");
    }
}
