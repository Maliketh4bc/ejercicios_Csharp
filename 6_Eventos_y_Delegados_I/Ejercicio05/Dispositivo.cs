class Dispositivo
{
    public string Nombre { get; }
    public double Consumo { get; private set; }

    public Dispositivo(string nombre, double consumo)
    {
        Nombre = nombre;
        Consumo = consumo;
    }

    public void AjustarConsumo(double consumo)
    {
        Consumo = consumo;
    }
}
