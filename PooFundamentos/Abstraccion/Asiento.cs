namespace PooFundamentos.Abstraccion;

public class Asiento
{
    public string Codigo { get; }
    public bool EstaReservado { get; private set; }

    public Asiento(string codigo)
    {
        Codigo = codigo;
        EstaReservado = false;
    }

    public void Reservar()
    {
        EstaReservado = true;
    }

    public string ObtenerEstado()
    {
        return EstaReservado ? "Reservado" : "Disponible";
    }
}