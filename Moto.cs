public class Moto : Vehiculo
{
    public int Cilindrada { get; set; }

    public Moto(string patente, string marca, string modelo, int cilindrada)
        : base(patente, marca, modelo)
    {
        Cilindrada = cilindrada;
    }
}