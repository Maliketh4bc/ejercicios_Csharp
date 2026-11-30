using System.IO;

class Program
{
    static void Main()
    {
        GestorBackups gestor = new GestorBackups();
        ServicioNotificacion notificacion = new ServicioNotificacion();
        ServicioLog log = new ServicioLog();

        gestor.BackupCompletado += notificacion.NotificarBackup;
        gestor.BackupCompletado += log.RegistrarBackup;

        const string archivo = "documento-de-prueba.txt";
        if (!File.Exists(archivo))
            File.WriteAllText(archivo, "Documento de prueba para la copia de seguridad.");

        gestor.CrearBackup(archivo, "copias");
    }
}
