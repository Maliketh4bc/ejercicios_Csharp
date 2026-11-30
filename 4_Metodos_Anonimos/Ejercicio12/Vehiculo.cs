class Vehiculo
{
    public string Marca { get; }
    public string Modelo { get; }
    public int AnioFabricacion { get; }

    public Vehiculo(string marca, string modelo, int anioFabricacion)
    {
        Marca = marca;
        Modelo = modelo;
        AnioFabricacion = anioFabricacion;
    }
}
