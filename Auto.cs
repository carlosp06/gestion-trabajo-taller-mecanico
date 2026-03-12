public class Auto : Vehiculo
{
    public int CantidadPuertas { get; set; }

    public Auto(string patente, string marca, string modelo, int puertas)
        : base(patente, marca, modelo)
    {
        CantidadPuertas = puertas;
    }
}