using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfTextBlock.Ejercicio02;

class Program
{
    [STAThread]
    static void Main()
    {
        Application aplicacion = new Application();
        Window ventana = new Window
        {
            Title = "Botón con TextBlock",
            Width = 350,
            Height = 250
        };

        Grid grid = new Grid();
        Button boton = new Button
        {
            FontWeight = FontWeights.Bold,
            Padding = new Thickness(12, 8, 12, 8),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };

        WrapPanel panel = new WrapPanel();
        panel.Children.Add(new TextBlock { Text = "Verde", Foreground = Brushes.Green, Margin = new Thickness(0, 0, 6, 0) });
        panel.Children.Add(new TextBlock { Text = "Azul", Foreground = Brushes.Blue, Margin = new Thickness(0, 0, 6, 0) });
        panel.Children.Add(new TextBlock { Text = "Sin formato" });

        boton.Content = panel;
        grid.Children.Add(boton);
        ventana.Content = grid;
        aplicacion.Run(ventana);
    }
}
