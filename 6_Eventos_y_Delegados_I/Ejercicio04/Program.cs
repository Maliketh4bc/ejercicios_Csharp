using System;

class Program
{
    static void Main()
    {
        SensorMonitoreo sensor = new SensorMonitoreo();
        ServicioAlarma alarma = new ServicioAlarma();
        ServicioRegistroIncidencias registro = new ServicioRegistroIncidencias();

        sensor.AlertaIntruso += alarma.ActivarAlarma;
        sensor.AlertaIntruso += registro.RegistrarIncidencia;

        DateTime dia = DateTime.Today;
        sensor.ComprobarSensor("Puerta principal", true, dia.AddHours(8));
        sensor.ComprobarSensor("Ventana del salón", false, dia.AddHours(22));
        sensor.ComprobarSensor("Ventana del salón", true, dia.AddHours(22));
    }
}
