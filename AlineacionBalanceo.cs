public class AlineacionBalanceo : Servicio
{
    public int CantidadRuedas { get; set; }
    public decimal CostoPorRueda { get; set; }

    public AlineacionBalanceo(decimal manoObra, int ruedas, decimal costoRueda)
        : base("Alineación y Balanceo", manoObra)
    {
        CantidadRuedas = ruedas;
        CostoPorRueda = costoRueda;
    }

    public override decimal CalcularCosto()
    {
        return ManoDeObra + (CantidadRuedas * CostoPorRueda);
    }
}