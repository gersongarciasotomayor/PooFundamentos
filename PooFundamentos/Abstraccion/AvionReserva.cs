namespace PooFundamentos.Abstraccion;

public class AvionReserva
{
    public string Modelo { get; }

    private readonly List<Asiento> asientos;

    public AvionReserva(string modelo, int cantidadAsientos)
    {
        Modelo = modelo;
        asientos = new List<Asiento>();

        for (int i = 1; i <= cantidadAsientos; i++)
        {
            asientos.Add(new Asiento($"A{i}"));
        }
    }

    public void ReservarAsiento(string codigo)
    {
        Asiento? asiento = asientos.FirstOrDefault(a => a.Codigo == codigo);

        if (asiento is null)
        {
            Console.WriteLine($"El asiento {codigo} no existe.");
            return;
        }

        if (asiento.EstaReservado)
        {
            Console.WriteLine($"El asiento {codigo} ya está reservado.");
            return;
        }

        asiento.Reservar();
        Console.WriteLine($"El asiento {codigo} fue reservado correctamente.");
    }

    public int ObtenerCantidadAsientosDisponibles()
    {
        return asientos.Count(a => !a.EstaReservado);
    }

    public void MostrarAsientos()
    {
        Console.WriteLine($"Avión: {Modelo}");
        Console.WriteLine("Estado de asientos:");

        foreach (Asiento asiento in asientos)
        {
            Console.WriteLine($"- {asiento.Codigo}: {asiento.ObtenerEstado()}");
        }
    }
}