using System;

class ServicioNotificacion
{
    public void NotificarBackup(object? remitente, BackupEventArgs datos)
    {
        Console.WriteLine($"Copia de {datos.NombreArchivo} completada el {datos.Fecha:g}.");
    }
}
