public class OrdenTrabajo : IImprimible
{
    public int Numero { get; set; }
    public Cliente Cliente { get; set; }
    public Vehiculo Vehiculo { get; set; }
    public bool Cerrada { get; private set; }

    private ColaNodos<Servicio> pendientes = new ColaNodos<Servicio>();
    private PilaNodos<Servicio> realizados = new PilaNodos<Servicio>();

    public OrdenTrabajo(int numero, Cliente cliente, Vehiculo vehiculo)
    {
        Numero = numero;
        Cliente = cliente;
        Vehiculo = vehiculo;
        Cerrada = false;
    }

    public void AgregarServicio(Servicio servicio)
    {
        pendientes.Encolar(servicio);
    }

    public void AtenderServicio()
    {
        if (pendientes.EstaVacia())
            throw new Exception("No hay servicios pendientes");

        Servicio s = pendientes.Desencolar();
        realizados.Apilar(s);
    }

    public void DeshacerServicio()
    {
        if (realizados.EstaVacia())
            throw new Exception("No hay servicios realizados");

        Servicio s = realizados.Desapilar();
        pendientes.Encolar(s);
    }

    public decimal CalcularTotal()
    {
        decimal total = 0;

        foreach (var s in realizados.ObtenerElementos())
            total += s.CalcularCosto();

        return total;
    }

    public void CerrarOrden()
    {
        if (realizados.EstaVacia())
            throw new Exception("No hay servicios realizados");

        if (!pendientes.EstaVacia())
            throw new Exception("Aún hay servicios pendientes");

        Cerrada = true;
    }

    public string GenerarDetalle()
    {
        string detalle = "";

        detalle += $"Orden #{Numero}\n";
        detalle += $"Cliente: {Cliente.Nombre}\n";
        detalle += $"Vehículo: {Vehiculo}\n";

        detalle += "\nServicios Pendientes:\n";

        foreach (var s in pendientes.ObtenerElementos())
            detalle += s.GenerarDetalle() + "\n";

        detalle += "\nServicios Realizados:\n";

        foreach (var s in realizados.ObtenerElementos())
            detalle += s.GenerarDetalle() + "\n";

        detalle += $"\nTOTAL: {CalcularTotal()}";

        return detalle;
    }
}