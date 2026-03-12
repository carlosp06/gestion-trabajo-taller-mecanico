class Program
{
    static void Main(string[] args)
    {
        Taller taller = new Taller();

        Cliente cliente = new Cliente(1, "Carlos Perez", "5555-1234");
        Auto auto = new Auto("P123ABC", "Toyota", "Corolla", 4);

        taller.Clientes.Add(cliente);
        taller.Vehiculos.Add(auto);

        OrdenTrabajo ot = new OrdenTrabajo(1, cliente, auto);

        ot.AgregarServicio(new CambioAceite(50, 30));
        ot.AgregarServicio(new AlineacionBalanceo(40, 4, 10));
        ot.AgregarServicio(new RevisionFrenos(60, true, 80));

        ot.AtenderServicio();
        ot.AtenderServicio();

        ot.DeshacerServicio();

        ot.AtenderServicio();
        ot.AtenderServicio();

        ot.CerrarOrden();

        Console.WriteLine(ot.GenerarDetalle());
    }
}