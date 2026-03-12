public abstract class Vehiculo
{
    public string Patente { get; set; }
    public string Marca { get; set; }
    public string Modelo { get; set; }

    public Vehiculo(string patente, string marca, string modelo)
    {
        Patente = patente;
        Marca = marca;
        Modelo = modelo;
    }

    public override string ToString()
    {
        return $"{Marca} {Modelo} - {Patente}";
    }
}