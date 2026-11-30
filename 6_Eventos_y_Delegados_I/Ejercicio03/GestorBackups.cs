using System;
using System.IO;

class GestorBackups
{
    public event EventHandler<BackupEventArgs>? BackupCompletado;

    public void CrearBackup(string origen, string carpetaDestino)
    {
        Directory.CreateDirectory(carpetaDestino);
        string nombreArchivo = Path.GetFileName(origen);
        File.Copy(origen, Path.Combine(carpetaDestino, nombreArchivo), overwrite: true);
        BackupCompletado?.Invoke(this, new BackupEventArgs(nombreArchivo, DateTime.Now));
    }
}
