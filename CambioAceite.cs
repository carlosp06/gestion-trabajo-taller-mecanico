public class CambioAceite : Servicio
{
    public decimal CostoRepuestos { get; set; }

    public CambioAceite(decimal manoObra, decimal repuestos)
        : base("Cambio de Aceite", manoObra)
    {
        CostoRepuestos = repuestos;
    }

    public override decimal CalcularCosto()
    {
        return ManoDeObra + CostoRepuestos;
    }
}