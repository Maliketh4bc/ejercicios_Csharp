using System;
using System.IO;

class ServicioLog
{
    public void RegistrarBackup(object? remitente, BackupEventArgs datos)
    {
        File.AppendAllText("backups.log", $"{datos.Fecha:O} - {datos.NombreArchivo}{Environment.NewLine}");
    }
}
