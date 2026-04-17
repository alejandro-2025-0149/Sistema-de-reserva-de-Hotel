using System;
using System.Collections.Generic;

// 🔹 ENCAPSULAMIENTO
public class Cliente
{
    private string nombre;
    private string documento;

    public string Nombre
    {
        get { return nombre; }
        set { nombre = value; }
    }

    public string Documento
    {
        get { return documento; }
        set { documento = value; }
    }

    public void MostrarCliente()
    {
        Console.WriteLine($"Cliente: {nombre} | Documento: {documento}");
    }
}

// 🔹 ABSTRACCIÓN
public abstract class Reserva
{
    public int NumeroReserva { get; set; }
    public int Dias { get; set; }
    public Cliente Cliente { get; set; }

    public abstract double CalcularCosto();

    public virtual void MostrarResumen()
    {
        Console.WriteLine($"Reserva #{NumeroReserva}");
        Cliente.MostrarCliente();
        Console.WriteLine($"Días: {Dias}");
        Console.WriteLine($"Costo: {CalcularCosto()}");
    }
}

// 🔹 HERENCIA
public class ReservaEstandar : Reserva
{
    public double PrecioPorDia { get; set; }

    public override double CalcularCosto()
    {
        return Dias * PrecioPorDia;
    }
}

// 🔹 POLIMORFISMO
public class ReservaVIP : Reserva
{
    public double PrecioPorDia { get; set; }

    public override double CalcularCosto()
    {
        return Dias * PrecioPorDia * 1.2; // recargo 20%
    }
}

// 🔹 CLASE HOTEL
public class Hotel
{
    public string Nombre { get; set; }
    public List<Reserva> Reservas { get; set; } = new List<Reserva>();

    public void AgregarReserva(Reserva reserva)
    {
        Reservas.Add(reserva);
    }

    public void MostrarReservas()
    {
        if (Reservas.Count == 0)
        {
            Console.WriteLine("No hay reservas registradas.");
            return;
        }

        foreach (var r in Reservas)
        {
            Console.WriteLine("------------------------");
            r.MostrarResumen(); // POLIMORFISMO
        }
    }
}

// 🔹 PROGRAMA PRINCIPAL CON MENÚ
class Program
{
    static void Main(string[] args)
    {
        Hotel hotel = new Hotel() { Nombre = "Hotel Paraíso" };
        int opcion;

        do
        {
            Console.WriteLine("\n===== SISTEMA DE RESERVAS =====");
            Console.WriteLine("1. Crear reserva estándar");
            Console.WriteLine("2. Crear reserva VIP");
            Console.WriteLine("3. Ver reservas");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");

            int.TryParse(Console.ReadLine(), out opcion);

            switch (opcion)
            {
                case 1:
                    CrearReserva(hotel, false);
                    break;

                case 2:
                    CrearReserva(hotel, true);
                    break;

                case 3:
                    hotel.MostrarReservas();
                    break;

                case 4:
                    Console.WriteLine("Saliendo del sistema...");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

        } while (opcion != 4);
    }

    static void CrearReserva(Hotel hotel, bool esVIP)
    {
        Console.Write("Nombre del cliente: ");
        string nombre = Console.ReadLine();

        Console.Write("Documento: ");
        string doc = Console.ReadLine();

        Console.Write("Cantidad de días: ");
        int dias = int.Parse(Console.ReadLine());

        Console.Write("Precio por día: ");
        double precio = double.Parse(Console.ReadLine());

        Cliente cliente = new Cliente()
        {
            Nombre = nombre,
            Documento = doc
        };

        Reserva reserva;

        if (esVIP)
        {
            reserva = new ReservaVIP()
            {
                PrecioPorDia = precio
            };
        }
        else
        {
            reserva = new ReservaEstandar()
            {
                PrecioPorDia = precio
            };
        }

        reserva.Cliente = cliente;
        reserva.Dias = dias;
        reserva.NumeroReserva = hotel.Reservas.Count + 1;

        hotel.AgregarReserva(reserva);

        Console.WriteLine("✅ Reserva creada exitosamente!");
    }
}