//using PooFundamentos.Abstraccion;

//Console.WriteLine("=====================================");
//Console.WriteLine(" PROBANDO LA CLASE ASIENTO");
//Console.WriteLine("=====================================");
//Console.WriteLine();

//Asiento asiento = new Asiento("A1");

//Console.WriteLine("Asiento creado:");
//Console.WriteLine($"Código: {asiento.Codigo}");
//Console.WriteLine($"¿Está reservado?: {asiento.EstaReservado}");
//Console.WriteLine($"Estado: {asiento.ObtenerEstado()}");

//Console.WriteLine();
//Console.WriteLine("Reservando el asiento...");
//asiento.Reservar();

//Console.WriteLine();
//Console.WriteLine("Asiento después de reservar:");
//Console.WriteLine($"Código: {asiento.Codigo}");
//Console.WriteLine($"¿Está reservado?: {asiento.EstaReservado}");
//Console.WriteLine($"Estado: {asiento.ObtenerEstado()}");


using PooFundamentos.Abstraccion;

Console.WriteLine("=====================================");
Console.WriteLine(" ABSTRACCIÓN EN POO");
Console.WriteLine("=====================================");
Console.WriteLine();

Console.WriteLine("Ejemplo: avión en una app de reservas");
Console.WriteLine();

Console.WriteLine("En este sistema no necesitamos representar todo un avión real.");
Console.WriteLine("Solo necesitamos el modelo, los asientos y la reserva de asientos.");
Console.WriteLine();

AvionReserva avion = new AvionReserva("Airbus A320", 5);

Console.WriteLine("Estado inicial:");
avion.MostrarAsientos();

Console.WriteLine();
Console.WriteLine($"Asientos disponibles: {avion.ObtenerCantidadAsientosDisponibles()}");

Console.WriteLine();
Console.WriteLine("Reservando asiento A1...");
avion.ReservarAsiento("A1");

Console.WriteLine();
Console.WriteLine("Reservando asiento A3...");
avion.ReservarAsiento("A3");

Console.WriteLine();
Console.WriteLine("Estado final:");
avion.MostrarAsientos();

Console.WriteLine();
Console.WriteLine($"Asientos disponibles: {avion.ObtenerCantidadAsientosDisponibles()}");

Console.WriteLine();
Console.WriteLine("Conclusión:");
Console.WriteLine("Esto es abstracción porque AvionReserva no representa todo un avión real.");
Console.WriteLine("Solo representa lo necesario para el contexto de una app de reservas.");