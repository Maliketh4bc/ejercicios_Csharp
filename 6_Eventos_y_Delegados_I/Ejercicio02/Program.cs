class Program
{
    static void Main()
    {
        ControlTemperatura control = new ControlTemperatura(30);
        ServicioAlerta alerta = new ServicioAlerta();
        ServicioRegistroTemperatura registro = new ServicioRegistroTemperatura();

        control.TemperaturaAlta += alerta.AvisarTemperaturaAlta;
        control.TemperaturaAlta += registro.RegistrarTemperatura;

        control.MedirTemperatura(27);
        control.MedirTemperatura(30);
        control.MedirTemperatura(34);
    }
}
