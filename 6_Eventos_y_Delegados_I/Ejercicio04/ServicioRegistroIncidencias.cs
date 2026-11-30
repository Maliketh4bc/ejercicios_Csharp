using System;
using System.Runtime.InteropServices;

class ServicioRegistroIncidencias
{
    public void RegistrarIncidencia(object? remitente, IntrusoEventArgs datos)
    {
        // SQLite viene incluido en las versiones de Windows compatibles con el proyecto.
        int resultado = sqlite3_open("incidencias.db", out IntPtr baseDatos);

        try
        {
            if (resultado != 0)
                throw new InvalidOperationException("No se pudo abrir la base de datos de incidencias.");

            Ejecutar(baseDatos, "CREATE TABLE IF NOT EXISTS Incidencias (Id INTEGER PRIMARY KEY, Sensor TEXT NOT NULL, Hora TEXT NOT NULL);");

            string sensor = datos.NombreSensor.Replace("'", "''");
            Ejecutar(baseDatos, $"INSERT INTO Incidencias (Sensor, Hora) VALUES ('{sensor}', '{datos.HoraDeteccion:O}');");
            Console.WriteLine("Incidencia guardada en incidencias.db.");
        }
        finally
        {
            if (baseDatos != IntPtr.Zero)
                sqlite3_close(baseDatos);
        }
    }

    private static void Ejecutar(IntPtr baseDatos, string sql)
    {
        int resultado = sqlite3_exec(baseDatos, sql, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
        if (resultado != 0)
            throw new InvalidOperationException($"Error de SQLite al registrar la incidencia ({resultado}).");
    }

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_open([MarshalAs(UnmanagedType.LPUTF8Str)] string archivo, out IntPtr baseDatos);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_exec(IntPtr baseDatos, [MarshalAs(UnmanagedType.LPUTF8Str)] string sql,
        IntPtr callback, IntPtr contexto, IntPtr error);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_close(IntPtr baseDatos);
}
