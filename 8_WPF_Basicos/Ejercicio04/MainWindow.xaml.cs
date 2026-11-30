using System.Windows;

namespace WpfBasicos.Ejercicio04;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void MostrarMensaje(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(this, "Has hecho clic en el botón.");
    }
}
