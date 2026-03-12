public abstract class Servicio : ICosteo, IImprimible
{
    public string Nombre { get; set; }
    public decimal ManoDeObra { get; set; }

    public Servicio(string nombre, decimal manoDeObra)
    {
        Nombre = nombre;
        ManoDeObra = manoDeObra;
    }

    public abstract decimal CalcularCosto();

    public virtual string GenerarDetalle()
    {
        return $"{Nombre} - Costo: {CalcularCosto()}";
    }
}