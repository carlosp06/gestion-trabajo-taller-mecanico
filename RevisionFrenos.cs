public class RevisionFrenos : Servicio
{
    public bool CambiarPastillas { get; set; }
    public decimal CostoPastillas { get; set; }

    public RevisionFrenos(decimal manoObra, bool cambiarPastillas, decimal costoPastillas)
        : base("Revisión de Frenos", manoObra)
    {
        CambiarPastillas = cambiarPastillas;
        CostoPastillas = costoPastillas;
    }

    public override decimal CalcularCosto()
    {
        if (CambiarPastillas)
            return ManoDeObra + CostoPastillas;

        return ManoDeObra;
    }
}